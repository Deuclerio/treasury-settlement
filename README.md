# Liquidação de Tesouraria

Serviço de **liquidação interbancária** em C# / .NET 11. Abre lotes por data, inclui instruções com ISPB de débito e crédito, fecha o lote e publica o evento `SettlementBatchClosed`.

O fluxo cobre o tipo de processamento de tesouraria comum em bancos: agrupamento diário, rastreabilidade e publicação confiável via **caixa de saída**.

## Arquitetura

```
src/
  TreasurySettlement.Domain          lote, instrução e invariantes
  TreasurySettlement.Application     casos de uso e despacho da caixa de saída
  TreasurySettlement.Infrastructure  EF Core, Kafka e alternativa em log
  TreasurySettlement.Api             HTTP, OpenAPI, Scalar e OpenTelemetry
tests/
  TreasurySettlement.UnitTests       regras do lote e fechamento
```

Os endpoints HTTP ficam em `src/TreasurySettlement.Api/Program.cs`. A regra de negócio fica nos serviços da camada de aplicação.

### Princípios SOLID

- **S**: o lote controla o próprio ciclo de vida; a instrução valida ISPB e valor.
- **O**: o publicador de eventos pode ser log ou Kafka.
- **L**: `IEventPublisher` troca a implementação sem mudar o despachante.
- **I**: portas separadas para lote, caixa de saída e publicação.
- **D**: aplicação depende de abstrações, não de Kafka ou PostgreSQL.

### Padrões de projeto

| Padrão | Onde aparece |
| --- | --- |
| Agregado | `SettlementBatch` protege as instruções |
| Repositório | persistência do lote |
| Caixa de saída | evento gravado junto com o fechamento |
| Adaptador | `KafkaEventPublisher` e `LoggingEventPublisher` |

## Como rodar

```powershell
dotnet restore TreasurySettlement.slnx
dotnet test TreasurySettlement.slnx
dotnet run --project src/TreasurySettlement.Api
```

A API sobe em `http://localhost:5108`. Documentação: `http://localhost:5108/scalar`.

Sem Kafka, o despacho da caixa de saída registra o evento no log. A API já nasce instrumentada com OpenTelemetry (rastreamentos e métricas do ASP.NET Core), pronta para um exportador OTLP.

### PostgreSQL e Kafka (opcional)

```powershell
docker compose up -d
$env:ConnectionStrings__TreasurySettlement = "Host=localhost;Port=5434;Database=treasury;Username=treasury;Password=treasury"
$env:Kafka__BootstrapServers = "localhost:9092"
dotnet run --project src/TreasurySettlement.Api
```

## Exemplos com curl

Os comandos abaixo assumem a API em `http://localhost:5108`. Troque `LOTE_ID` pelo identificador devolvido na abertura do lote.

Verificar disponibilidade:

```bash
curl -s http://localhost:5108/health
```

Abrir lote do dia:

```bash
curl -s -X POST http://localhost:5108/settlement/batches ^
  -H "Content-Type: application/json" ^
  -d "{\"settlementDate\":\"2026-12-31\"}"
```

Incluir instrução interbancária:

```bash
curl -s -X POST http://localhost:5108/settlement/batches/LOTE_ID/instructions ^
  -H "Content-Type: application/json" ^
  -d "{\"externalId\":\"pix-transfer-1\",\"debtorIspb\":\"60701190\",\"creditorIspb\":\"00000000\",\"amount\":1500.10}"
```

Consultar o lote:

```bash
curl -s http://localhost:5108/settlement/batches/LOTE_ID
```

Fechar o lote, publicar a caixa de saída e liquidar:

```bash
curl -s -X POST http://localhost:5108/settlement/batches/LOTE_ID/close
curl -s -X POST http://localhost:5108/settlement/outbox/dispatch
curl -s -X POST http://localhost:5108/settlement/batches/LOTE_ID/settle
```

No PowerShell, o `^` pode ser trocado por crase `` ` ``. No Git Bash ou WSL, use `\` no fim da linha.

## Testes

```powershell
dotnet test TreasurySettlement.slnx
```

Cenários cobertos:

- lote vazio não fecha
- ISPB iguais são rejeitados
- fechamento soma o lote e impede novas instruções
- liquidação exige lote fechado
- fechamento grava evento na caixa de saída

Os cenários detalhados estão em [docs/cenarios-de-teste.md](docs/cenarios-de-teste.md).
