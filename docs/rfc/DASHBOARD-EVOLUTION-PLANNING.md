# Planejamento da evolução do Dashboard

**Classe da fonte:** Planejamento

Origem: SHD-DASHBOARD-API-EVOLUTION-001@0.1, `fab2495`. Os itens abaixo
preservam a visão de produto. Contrato e aceite da entrega atual em
[0.2](../specs/DASHBOARD-API-EVOLUTION.md). Cada evolução depende de decisão
e especificação próprias.

| Origem | Destino neste plano |
| --- | --- |
| API-04 / AC-API-06 | Reconciliação de snapshots e MQTT incremental, identidade e ordem dos eventos, reconciliação periódica e medição de rajadas. |
| API-05 / AC-API-07 / P-03 | Cor e estilos avançados, defaults, leitura e escrita legada, reset e compatibilidade. |
| API-06 / AC-API-08 / P-04 | Editor espacial e layout transacional, composição, colisões, concorrência e confirmação incerta. |
| API-07 / AC-API-09 / P-05 | Histórico composto no servidor, janelas, agregação, lacunas, qualidade independente, custo e compatibilidade. |

Detalhamento exploratório preservado abaixo. P-03, P-04 e P-05 seguem
pendentes. Exemplos representam hipóteses para evolução futura.

## 4. Incremento 02 · Contrato de reconciliação

**API-04** · DA-10 e DA-11. O snapshot de /data é a referência de configuração e qualidade. Usar capabilityId para relacionar vários widgets à mesma fonte e widgetId para identidade visual. generatedAt é comum à resposta e lastUpdatedAt é o instante da leitura. refreshIntervalSeconds é sugestão. Não converter publicações MQTT em leituras HTTP individuais.

O incremento depende da verificação dos eventos existentes pelo app. Confirmar identificador, base temporal, ordem e conversão. Um evento não comprova por si só reativação de fonte removida ou desabilitada. Onde faltarem evidências, conservar informação confiável e reconciliar conforme IOS-08. Nenhuma nova rota foi identificada como necessária aqui.

## 5. Incremento 03 · Configuração visual

**API-05** · DA-06, DA-07, DA-08 e DA-09. Persistir apresentação compartilhada por widget. Manter ID, capability e demais opções compatíveis ao mudar o estilo. O cliente adapta a renderização nativa à tela.

**Proposta P-03 — pendente de aprovação**. Ampliar config com color nos quatro tipos ativos e style em gauge. Cor null usa tema. Aceitar #RRGGBB e normalizar para maiúsculas. Gauge sem estilo explícito usa semicircular. Outros estilos candidatos são circular, horizontal e vertical. Rejeitar chave desconhecida, estilo incompatível ou cor inválida com 400 INVALID_WIDGET_CONFIG. Preservar escala finita, min menor que max, thresholds ordenados dentro da escala e decimals de 0 a 6.

Entrada proposta · PUT /api/v1/dashboards/7/widgets/31

```json
{"config":{"unit":null,"min":0,"max":16,"warningFrom":null,"dangerFrom":null,"decimals":1,"style":"circular","color":"#34c759"}}
```

Saída proposta · 200, trecho do widget

```json
{"id":31,"dashboardId":7,"widgetType":"gauge","config":{"unit":null,"min":0,"max":16,"warningFrom":null,"dangerFrom":null,"decimals":1,"style":"circular","color":"#34C759"}}
```

Compatibilidade em aberto. Ler registros anteriores com defaults efetivos sem regravá-los. A v1 estrita rejeita campos novos. Um cliente antigo pode apagar cor e estilo ao enviar config parcial, pois o objeto parte dos defaults. Verificar leitura e regravação por clientes antigos. Decidir como preservar extensões quando uma escrita legada mantém o tipo e como solicitar reset explícito. Avaliar revisão negociada somente se essa diferença exigir mudança contratual. Não habilitar campos novos no fluxo da v1 atual.

## 6. Incremento 04 · Gravação conjunta do layout

**API-06** · DA-05, DA-06, DA-12 e DA-13. Uma confirmação grava coordenadas, dimensões e ordem atomicamente. Preservar vínculo, título e configuração. Não criar nem excluir widgets. Uma fonte removida não deve impedir que o cartão seja reposicionado.

**Proposta P-04 — pendente de aprovação** · PUT /api/v1/dashboards/7/layout com a composição completa de um dashboard de dois widgets.

```json
{"widgets":[
  {"widgetId":31,"displayOrder":0,"position":{"x":0,"y":0,"width":2,"height":1}},
  {"widgetId":32,"displayOrder":1,"position":{"x":0,"y":1,"width":1,"height":1}}
]}
```

Saída proposta · 200

```json
{"dashboardId":7,"widgets":[
  {"widgetId":31,"displayOrder":0,"position":{"x":0,"y":0,"width":2,"height":1}},
  {"widgetId":32,"displayOrder":1,"position":{"x":0,"y":1,"width":1,"height":1}}
]}
```


1. Validar pai e conjunto de IDs sob a proteção transacional usada para persistir. Exigir IDs únicos, campos completos, limites da v1 e ausência de interseção de células. Bordas podem coincidir. Lista vazia somente para dashboard vazio.

2. Propor 404 DASHBOARD_NOT_FOUND para pai ausente, 400 INVALID_REQUEST para duplicidade, 400 INVALID_WIDGET_POSITION para posição inválida ou sobreposta e 409 LAYOUT_MEMBERSHIP_CHANGED para composição divergente. Não revelar origem de IDs alheios. Rejeitar o conjunto inteiro.

3. Falha antes do commit desfaz a operação. Em confirmação perdida, comparar IDs, dimensões, ordens e coordenadas com o detalhe persistido. Igualdade confirma o estado observado, sem provar autoria. Dois editores com os mesmos IDs podem sobrescrever posições. Sem controle de versão, a última gravação aplicada pode prevalecer.

4. Escritas individuais da v1 ainda permitem colisões. Manter a tolerância de leitura de IOS-05. A transação cobre somente o layout. Mudar estilo numa operação e deslocar vizinhos em outra não garante atomicidade conjunta. Ver IOS-09.

## 7. Incremento 05 · Histórico composto pelo servidor

**API-07** · DA-10, DA-11 e DA-14. O servidor resolve fontes, janela, normalização, agregação e séries. Avaliar reutilização interna da consulta de histórico de capabilities. O cliente solicita o dashboard, sem coordenar consultas brutas por gráfico.

**Proposta P-05 — pendente de aprovação**. Habilitar line_chart somente para numeric na revisão compatível. Evoluir catálogo e modo juntos. A v1 atual rejeita aggregated_history e não oferece o gráfico na criação. Definir como clientes anteriores descobrirão e abrirão dashboards com gráficos persistidos sem quebrar leitura ou regravação.

Entrada proposta · POST /api/v1/dashboards/7/widgets

```json
{"capabilityId":87,"title":"Tensão nas últimas 24 h","widgetType":"line_chart","dataMode":"aggregated_history","config":{"period":"24h","aggregation":"avg","decimals":1}}
```

Saída de criação proposta · 201, trecho

```json
{"id":33,"dashboardId":7,"capabilityId":87,"widgetType":"line_chart","dataMode":"aggregated_history","config":{"period":"24h","aggregation":"avg","decimals":1}}
```

Leitura proposta · GET /api/v1/dashboards/7/data, recorte dos três últimos intervalos de um widget

```json
{
  "widgetId":33,"capabilityId":87,"widgetType":"line_chart",
  "value":13.8,"unit":"V","status":"ok",
  "series":{
    "from":"2026-12-20T12:00:00Z","to":"2026-12-21T12:00:00Z",
    "aggregation":"avg","intervalSeconds":300,
    "points":[
      {"timestamp":"2026-12-21T11:45:00Z","value":13.4},
      {"timestamp":"2026-12-21T11:50:00Z","value":null},
      {"timestamp":"2026-12-21T11:55:00Z","value":13.7}
    ]
  },
  "seriesError":null
}
```

- Propor intervalos UTC fechados à esquerda e abertos à direita, timestamp no início e pontos crescentes. Evitar dupla contagem nos limites inclusivos da origem. Média por amostra pode ocultar picos e dar mais peso a rajadas. Avaliar extremos para sensores relevantes. Zero real participa da agregação. Em série com dados, preservar lacunas como null.
- Distinguir janela toda sem amostras (points:[]) de falha isolada (series:null e seriesError:{"code":"HISTORY_UNAVAILABLE"}). Manter qualidade atual separada. Um dispositivo offline pode possuir série válida. Falha global segue API-03.
- Propor 400 INVALID_WIDGET_CONFIG para período ou agregação desconhecidos e 422 INVALID_WIDGET_FOR_CAPABILITY para fonte incompatível. Enquanto desabilitado, o tipo mantém 422 WIDGET_TYPE_DISABLED.
- Medir linhas examinadas, pontos, bytes, duração e consultas repetidas. Conferir retenção, fuso, precisão e índices. Para 24 h com janelas alinhadas de cinco minutos, prever 288 intervalos. Avaliar reúso de séries equivalentes e renovação separada do snapshot se o volume justificar. Período, orçamento de pontos e frequência permanecem abertos.
