# Cenários de teste

| Cenário | Resultado esperado |
| --- | --- |
| Fechar lote sem instruções | `DomainException` |
| Instrução com mesmo ISPB de débito e crédito | `DomainException` |
| Duas instruções e fechamento | status fechado e total correto |
| Incluir instrução após fechamento | `DomainException` |
| Liquidar lote ainda aberto | `DomainException` |
| Fechar lote com instrução válida | evento `SettlementBatchClosed` na caixa de saída |
