# Treasury Settlement

Serviço de **liquidação interbancária** em C# / .NET 11. Abre lotes por data, inclui instruções com ISPB de débito e crédito, fecha o lote e publica o evento `SettlementBatchClosed`.

O fluxo cobre o tipo de processamento de tesouraria comum em bancos: agrupamento diário, rastreabilidade e publicação confiável via **outbox**.

## Arquitetura

```
src/
  TreasurySettlement.Domain          lote, instrução e invariantes
  TreasurySettlement.Application     casos de uso e despacho do outbox
  TreasurySettlement.Infrastructure  EF Core, Kafka e fallback em log
  TreasurySettlement.Api             HTTP, OpenAPI, Scalar e OpenTelemetry
tests/
  TreasurySettlement.UnitTests       regras do lote e fechamento
```

### Princípios SOLID

- **S**: o lote controla o próprio ciclo de vida; a instrução valida ISPB e valor.
- **O**: o publicador de eventos pode ser log ou Kafka.
- **L**: `IEventPublisher` troca a implementação sem mudar o dispatcher.
- **I**: portas separadas para lote, outbox e publicação.
- **D**: aplicação depende de abstrações, não de Kafka ou PostgreSQL.

### Padrões de projeto

| Padrão | Onde aparece |
| --- | --- |
| Aggregate | `SettlementBatch` protege as instruções |
| Repository | persistência do lote |
| Outbox | evento gravado junto com o fechamento |
| Adapter | `KafkaEventPublisher` e `LoggingEventPublisher` |

## Como rodar

```powershell
dotnet restore TreasurySettlement.slnx
dotnet test TreasurySettlement.slnx
dotnet run --project src/TreasurySettlement.Api
```

Documentação: `/scalar`.

Sem Kafka, o despacho do outbox registra o evento no log. A API já nasce instrumentada com OpenTelemetry (traces e métricas ASP.NET Core), pronta para um exporter OTLP.

### PostgreSQL e Kafka (opcional)

```powershell
docker compose up -d
$env:ConnectionStrings__TreasurySettlement = "Host=localhost;Port=5434;Database=treasury;Username=treasury;Password=treasury"
$env:Kafka__BootstrapServers = "localhost:9092"
dotnet run --project src/TreasurySettlement.Api
```

## Fluxo HTTP

1. `POST /settlement/batches` com `{ "settlementDate": "2026-12-31" }`
2. `POST /settlement/batches/{id}/instructions`
3. `POST /settlement/batches/{id}/close`
4. `POST /settlement/outbox/dispatch`
5. `POST /settlement/batches/{id}/settle`

Exemplo de instrução:

```json
{
  "externalId": "pix-transfer-1",
  "debtorIspb": "60701190",
  "creditorIspb": "00000000",
  "amount": 1500.10
}
```

## Testes

```powershell
dotnet test TreasurySettlement.slnx
```

Cenários cobertos:

- lote vazio não fecha
- ISPB iguais são rejeitados
- fechamento soma o lote e impede novas instruções
- liquidação exige lote fechado
- fechamento grava evento no outbox
