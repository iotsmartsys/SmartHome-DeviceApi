# Especificação — Evolução da Dashboard API

**ID:** `SHD-DASHBOARD-API-EVOLUTION-001`

**Classe da fonte:** Normativa (proposta em rascunho)

**Versão:** 0.1

**Estado do workflow:** Rascunho [`Draft`]

**Relação normativa:** Nova [`New`]. Preserva
[SHD-DASHBOARD-API-V1-001@0.3](DASHBOARD-API-V1.md) como autoridade para o
contrato atual, inclusive DASH-001 a DASH-010 e AC-01 a AC-11. Rotas, campos
e modos apresentados nas propostas pertencem a uma evolução em discussão.
A relação normativa das extensões com os contratos de leitura e escrita v1
será decidida com a estratégia de compatibilidade.


## 1. Objetivo, escopo e autoridade

A Device API entrega a configuração e a qualidade das leituras dos widgets
por dashboard global. A evolução inclui reconciliação de leituras, configuração
visual compartilhada, gravação atômica do layout e séries históricas preparadas
no servidor. A primeira demonstração consome a HTTP v1 de valores atuais.

A direção funcional segue as decisões DA-01 a DA-15 do Arquiteto, de 21/12/2026.
A ordem de autoria aprovou experimentalmente entregas funcionais progressivas
(*Vertical Slicing*). SOL-01 é o primeiro percurso, dentro do incremento 01.
Cada incremento pode ser analisado, implementado e avaliado no seu escopo,
mediante as ordens e condições aplicáveis. Uma pendência posterior só impede o
avanço de um incremento anterior quando houver dependência demonstrada.
Os critérios AC-API preservam a visão integral e serão avaliados no recorte
da entrega correspondente. SOL-01 tem seu próprio roteiro S1–S7.

A baseline preserva o fluxo controller/modelo HTTP → Core → repositórios
Dapper → MySQL e a fronteira de acesso do ingresso existente. Identidade por
usuário, mudanças transversais de acesso e comandos de dispositivos ficam
fora do escopo desta revisão.

A revisão v1 0.3 permanece `In Progress`. O
[reconhecimento da retomada](../reports/DASHBOARD-API-V1/investigation/2026-12-21T021154Z-0.3-dashboard-retomada.md)
e o [contrato público observado](../reports/DASHBOARD-API-V1/investigation/dashboard-contrato-observado.md)
registram inspeção estática sobre `main@b95169d` e foram registrados em
`3729053`. A integração Git da v1 ocorreu no merge `1f946dd`. Há build
histórico da corretiva. O aceite operacional segue pendente.

A coordenação iOS usa `IOS-DASHBOARD-001` e os identificadores IOS/AC-IOS. A
investigação do aplicativo `0e1eced` é referência externa do rascunho de
origem. A localização e a revisão da especificação iOS devem ser confirmadas.

O [contrato SHD-ENGINEERING-001@0.1](../rfc/REPOSITORY-ENGINEERING-CONTRACT.md) e a
[Repository Readiness](../rfc/REPOSITORY-READINESS.md) delimitam a habilitação
vigente. Dashboard está fora do escopo habilitado. O Ready histórico da v1
0.3 aplica-se somente àquela revisão. Esta ordem registra autoria documental.
Análise formal, qualificação, implementação e validação operacional dependem
de ordens posteriores.

Nenhum artefato de teste integra o recorte desta revisão. A
[suíte HTTP Dashboard](DASHBOARD-API-INTEGRATION-TESTS.md) tem contrato próprio.
Os critérios abaixo descrevem evidência futura sujeita a autorização própria.
Os exemplos são sintéticos. Os itens P-01, P-03, P-04 e P-05 aguardam
aprovação do Arquiteto.


## 2. Incremento 01 · Percurso solar

**API-01** · DA-02, DA-03, DA-04, DA-12 e DA-15. Usar o ingresso e o mecanismo de acesso existentes da Device API. O conjunto de dashboards é global por instalação. Zero ou um padrão global. Não incluir proprietário, filtro de usuário ou credenciais específicas de Dashboard. A seleção local é do cliente.

Preparação da demonstração. Identificar instalação de homologação com lista vazia e capability numérica acessível. Se já houver dados, preservar os dashboards existentes e registrar a diferença no cenário. Conferir aplicação do DDL manual, catálogo efetivo, permissões, collation e Dashboard:SourceTimeZone compatível com a origem dos DATETIME. Confirmar o acesso efetivo pelo mesmo caminho que o app usa. Não pressupor migração automática.

### Roteiro compartilhado SOL-01

Prefixo /api/v1. Os IDs 7, 31 e 87 são exemplos. Usar os IDs retornados. A simulação adota tensão de bateria em volts, com escala de 0 a 16 V e uma casa decimal.

| Passo | Operação | Resultado observável | Ligação iOS |
| --- | --- | --- | --- |
| S1 | GET /dashboards | 200 com {"items":[]} em instalação vazia. Falha da fonte global mantém erro HTTP. | IOS-02 |
| S2 | POST /dashboards com {"name":"Sistema solar"} | 201 com representação, id 7, grid, isDefault false e widgets vazios. Location aponta ao detalhe. | IOS-03 |
| S3 | GET /dashboard-capabilities e GET /dashboard-widget-types | Identificar a capability 87, numeric, unidade V. O catálogo v1 inclui line_chart planejado e desabilitado. Conferir o catálogo efetivo. Apenas tipos compatíveis habilitados são elegíveis. | IOS-04 |
| S4 | Prévia e cancelamento | Conferir que nenhuma escrita foi recebida ao cancelar. | IOS-05 |
| S5 | POST /dashboards/7/widgets | 201 com id 31, dashboardId 7 e configuração efetiva. Location aponta ao dashboard pai. | IOS-04 e IOS-06 |
| S6 | Após reabrir, GET /dashboards e GET /dashboards/7/data | O widget 31 referencia a capability 87 com a escala salva e a leitura da fonte no instante de consulta. | IOS-02 e IOS-07 |
| S7 | Observar zero, offline e perda de confirmação em cenários separados | Distinguir qualidade do widget, falha global e escrita incerta. | IOS-06 e IOS-07 |

### S5 · Corpo de criação válido para a referência v1

```json
{
  "capabilityId": 87,
  "widgetType": "gauge",
  "title": "Tensão da bateria",
  "position": {"x": 0, "y": 0, "width": 1, "height": 1},
  "config": {"min": 0, "max": 16, "decimals": 1}
}
```

### S6 · Exemplo de resposta de renderização

```json
{
  "dashboardId": 7,
  "name": "Sistema solar",
  "layoutType": "grid",
  "generatedAt": "2026-12-21T12:00:00Z",
  "widgets": [{
    "widgetId": 31,
    "title": "Tensão da bateria",
    "deviceId": "monitor-solar",
    "capabilityId": 87,
    "capabilityCode": "voltage",
    "widgetType": "gauge",
    "dataType": "numeric",
    "dataMode": "current_value",
    "value": 13.8,
    "unit": "V",
    "label": "13.8 V",
    "icon": null,
    "status": "ok",
    "lastUpdatedAt": "2026-12-21T11:59:55Z",
    "position": {"x": 0, "y": 0, "width": 1, "height": 1},
    "config": {"unit": null, "min": 0, "max": 16, "warningFrom": null, "dangerFrom": null, "decimals": 1},
    "displayOrder": 0,
    "refreshIntervalSeconds": null
  }]
}
```

A unidade efetiva V veio da fonte. config.unit=null preserva essa herança. O editor usa a configuração persistida para evitar gravar a unidade derivada por engano.

## 3. Incremento 01 · Referência de consumo da v1

### API-02 · Descoberta e manutenção

As 12 operações abaixo resumem o contrato observado. Consultar a revisão v1 0.3 e o contrato observado para campos, defaults, mídia e validações completos. As rotas de Dashboard rejeitam parâmetros de consulta. Escritas com corpo usam objeto JSON, camelCase, chaves conhecidas e únicas e tipos exatos. IDs de dashboard e widget são Int64 positivos, capabilityId é Int32 positivo, deviceId é texto. Obter deviceId da fonte. Se enviado como string no corpo, verificar a associação. Omissão ou null deriva o identificador da fonte. capabilityCode pode repetir.

| Caminho relativo | Métodos e sucesso |
| --- | --- |
| /dashboards | GET 200 items de resumos com widgetCount. POST 201 dashboard com widgets e Location. |
| /dashboards/{id} | GET 200 detalhe com widgets. PUT 200 detalhe. DELETE 204 sem corpo. |
| /dashboards/{id}/widgets | POST 201 widget e Location do dashboard. |
| /dashboards/{id}/widgets/{widgetId} | PUT 200 widget. DELETE 204 sem corpo. |
| /dashboard-widget-types | GET 200 items de tipos, defaults, enabled e lifecycle. |
| /dashboard-capabilities | GET 200 items de fontes, status, currentValue e compatibleWidgets como códigos. |
| /dashboard-capabilities/{capabilityId}/compatible-widgets | GET 200 com capabilityId, capabilityCode, dataType e compatibleWidgets como objetos de catálogo. |
| /dashboards/{id}/data | GET 200 projeção de renderização. Inclui widgets problemáticos. |

- Ordenar dashboards e widgets por displayOrder,id. A alteração do padrão é global e atômica. Excluir o padrão permite zero padrões. Excluir dashboard remove seus widgets. Excluir widget preserva a fonte. Excluir fonte preserva o widget.
- Nome aparado de 1 a 120 caracteres, descrição até 255 ou null. Título de widget opcional de 1 a 120 após aparar. Ordem e coordenadas de 0 a 2147483647. Largura e altura de 1 a 4. A v1 admite colisões. Intervalo sugerido de 1 a 86400 segundos ou null.
- Somente grid e current_value no contrato atual. value_card aceita numeric e text. gauge aceita numeric. state_icon aceita logical e state. status_card aceita logical, state, text e event. Tipo de fonte desconhecido mantém a fonte na lista com compatíveis vazios. Não inferir compatibilidade pelo nome.
- PUT parcial distingue omissão, null e objeto. Omissão mantém. Null restaura o default quando possível. Objetos position alteram membros informados e restauram o default dos membros enviados como null. Objetos config substituem a configuração a partir dos defaults do tipo efetivo. Alterar o tipo revalida o conjunto, inclusive a configuração mantida. Corpo vazio {} é operação sem alteração.
- Gauge com max 50 e decimals 2, ao receber {"config":{"max":60}}, resulta em max 60 e decimals 1. Se o cliente pretende manter duas casas, deve incluí-las. Para trocar de tipo e restaurar os defaults, enviar config:null. Rejeitar atomicamente qualquer combinação inválida.

### API-03 · Qualidade da resposta e falhas de persistência

DA-11 e DA-12. Aplicar a precedência da revisão 0.3 tanto na descoberta quanto na renderização. A ordem é capability_missing, error, offline, no_data, invalid_value, stale e ok. Nos cinco primeiros casos, value/currentValue, label e icon ficam nulos quando esses campos se aplicam. Em capability_missing, unit, lastUpdatedAt e metadados derivados também ficam nulos. Preservar metadados e instantes confiáveis conforme o status. stale preserva a leitura válida acima de 300 s. Aos 300 s exatos, a leitura continua válida se as demais condições permitirem. Instantes UTC com Z. Fuso necessário ausente ou inválido gera error. Hora local ambígua ou inexistente gera invalid_value. Nesses casos, lastUpdatedAt fica nulo. Instante futuro gera invalid_value conforme precedência.

Um widget com falha isolada não elimina os demais. Falha global da persistência mantém 500 ou 503 conforme a causa. Não substituir indisponibilidade por lista vazia. A investigação encontrou perda da configuração original na projeção de JSON ilegível. Tratar como divergência para revisão, sem normalizar o registro por uma escrita automática.

| Resposta | Tratamento contratual |
| --- | --- |
| 400, 405, 415, 422 | Rejeições conhecidas de forma, método, mídia ou semântica. 422 para gauge incompatível e line_chart desabilitado. |
| 404 | Resolver pai primeiro. WIDGET_NOT_FOUND também cobre widget de outro dashboard. |
| 500, 503 ou resposta perdida após envio | A resposta isolada não prova rollback. Podem existir efeitos em banco. |
| Rejeição no ingresso | Formato pode divergir. Manter o tratamento vigente do aplicativo. |

Exemplo mínimo de rejeição observável. O cliente usa o código estável, sem depender de textos ou detalhes opcionais.

```json
{"error":{"code":"INVALID_WIDGET_FOR_CAPABILITY","message":"Visualização incompatível.","details":{}}}
```

Achado estático. PUT de dashboard e POST/PUT de widget consultam metadados após o commit. Uma falha nessa consulta pode gerar erro após persistência. A investigação também aponta que details tipado expõe apenas field quando disponível.

**Proposta P-01 — pendente de aprovação**. Avaliar preparar os dados da resposta com informações já lidas durante a operação e validar dependências antes do commit. Medir duração das travas se houver leituras adicionais. Evitar nova consulta ampla depois da confirmação. Mesmo assim, uma conexão pode cair após o commit. A v1 não oferece recibo de criação recuperável. Seguir IOS-06 e não prometer criação exatamente uma vez. O percurso solar não depende de introduzir idempotência.

### Como demonstrar SOL-01 sem alterar a API

| Questão | Evidência disponível | Confirmação necessária |
| --- | --- | --- |
| CRUD, catálogo e valores atuais | Seções 6–13 da revisão 0.3 e caminhos identificados no código pelo reconhecimento | Executar pelo acesso real do app e verificar a projeção. |
| Fuso e configuração da instalação | DDL e seeds versionados, configuração temporal prevista | Confirmar aplicação física, catálogo efetivo e conversão de uma leitura conhecida. |
| Gravação com confirmação perdida | Leitura posterior ao commit descrita em DASH-008 | Confrontar mensagem no app e efeito persistido. |
| Alteração contratual para a primeira demonstração | Nenhuma comprovadamente necessária | Registrar uma divergência reproduzível antes de propor correção. |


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

## 8. Critérios de aceite coordenados

Todos aguardam execução. Critérios associados a propostas dependem do contrato aprovado.

| Critério | Inc. | Verificação | Rastreabilidade |
| --- | --- | --- | --- |
| AC-API-01 | 01 | Executar S1–S6. Conferir IDs, defaults, vínculo e releitura após reabrir sem cadastro externo de widgets. | API-01 e API-02 · AC-IOS-01 |
| AC-API-02 | 01 | Alternar padrão, permitir zero, conferir ordenação, pai incorreto e exclusões. Cobrir quatro tipos e rejeições sem mutação. | API-02 · AC-IOS-02 e AC-IOS-03 |
| AC-API-03 | 01 | Comparar omissão, null, config parcial, position parcial e no-op em HTTP e banco. | API-02 · AC-IOS-03 |
| AC-API-04 | 01 | Cobrir sete estados, 0, false, 300 e 301 s, futuro, fuso ausente e falha global. Conferir 200 parcial versus erro global. | API-03 · AC-IOS-04 |
| AC-API-05 | 01 | Distinguir rejeição pré-commit, erro após persistência e resposta perdida. Conferir efeitos por ID e em banco isolado. | API-03 · AC-IOS-05 |
| AC-API-06 | 02 | Correlacionar snapshots e eventos de uma fonte e medir consultas HTTP durante rajadas. | API-04 · AC-IOS-06 |
| AC-API-07 | 03 | Ler widget antigo, salvar estilo, abrir em outro cliente, testar escrita legada e configuração inválida. | API-05 · AC-IOS-07 |
| AC-API-08 | 04 | Mover vários itens, falhar antes do commit e conferir layout original. Exercitar IDs divergentes e resposta perdida. | API-06 · AC-IOS-08 |
| AC-API-09 | 05 | Conferir médias conhecidas, bordas, lacunas, fonte offline, falha isolada, cliente antigo e custo com gráficos repetidos. | API-07 · AC-IOS-09 |

Para validar SOL-01 faltam instalação, acesso, DDL e catálogo efetivos, fuso, fonte de ensaio e evidências HTTP/banco. Confirmar o schema efetivo da instalação perante a lacuna aberta EKM-GAP-0002. A eventual implementação depende da qualificação do recorte em ordem posterior. As avaliações de MQTT, estilo, lote e histórico pertencem aos incrementos seguintes. A demonstração solar não depende do fechamento dessas extensões.

## 9. Decisões pendentes por incremento

| Incremento | Decisão do Arquiteto |
| --- | --- |
| 01 | Confirmar a instalação e a fronteira de acesso pelo app. Decidir se o tratamento de confirmação incerta pelo app é suficiente para o percurso e se P-01 deve seguir como correção. Deliberar sobre a representação de config ilegível e os campos públicos de details diante dos achados DASH-007 e DASH-008. |
| 02 | Após verificar a semântica dos eventos existentes, decidir o tratamento de qualquer lacuna material de identidade, ordenação ou representação que impeça reconciliar com o snapshot. |
| 03 | Decidir P-03, os estilos e defaults expostos, a preservação de extensões em gravações legadas, o reset explícito e a necessidade de negociação de revisão. |
| 04 | Decidir P-04, a política de colisões em escritas legadas e em lote, a concorrência entre editores e a fronteira de atomicidade entre estilo e layout. |
| 05 | Decidir P-05, a exposição a clientes legados, os períodos, as agregações e o orçamento de pontos e frequência com base nas medições autorizadas. |

A decisão sobre eventual revisão ou aceite da API v1 permanece vinculada à
[transação histórica EKM-CHG-0005](../rfc/EKM-CHANGELOG.md#ekm-chg-0005--dashboard-api-v1).
O registro desta autoria fica em
[EKM-CHG-0010](../rfc/EKM-CHANGELOG.md#ekm-chg-0010--evolução-da-dashboard-api).
