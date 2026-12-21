# Contrato público observado do Dashboard

**Fonte** — Inspeção de controllers, DTOs e Core na baseline b95169d. Complemento ao [relatório de reconhecimento](2026-12-21T021154Z-0.3-dashboard-retomada.md). Exemplos sintéticos, sem execução HTTP.

## Rotas

Prefixo comum `/api/v1`. Nenhuma rota aceita query string, filtros ou paginação. POST e PUT exigem objeto JSON com mídia application/json ou application/*+json admitida pelo binding, e os demais métodos não têm payload contratado.

| Método | Caminho | Sucesso |
|---|---|---|
| GET | /dashboards | 200, `{items:[resumo]}` |
| GET | /dashboards/{dashboardId} | 200, dashboard |
| POST | /dashboards | 201, dashboard, Location para detalhe |
| PUT | /dashboards/{dashboardId} | 200, dashboard |
| DELETE | /dashboards/{dashboardId} | 204 |
| POST | /dashboards/{dashboardId}/widgets | 201, widget, Location para detalhe do pai |
| PUT | /dashboards/{dashboardId}/widgets/{widgetId} | 200, widget |
| DELETE | /dashboards/{dashboardId}/widgets/{widgetId} | 204 |
| GET | /dashboard-widget-types | 200, `{items:[tipoWidget]}` |
| GET | /dashboard-capabilities | 200, `{items:[capability]}` |
| GET | /dashboard-capabilities/{capabilityId}/compatible-widgets | 200, capabilityId, capabilityCode, dataType, compatibleWidgets (objetos tipoWidget) |
| GET | /dashboards/{dashboardId}/data | 200, dashboardId, name, layoutType, generatedAt e widgets renderizados |

IDs de dashboard/widget são inteiros positivos Int64 e gerados no banco. CapabilityId é Int32 positivo. IDs de rota usam dígitos ASCII, com zero e overflow rejeitados. DeviceId público é string comparada ordinalmente na verificação da relação. CapabilityCode é metadado textual e pode repetir. Dashboards/widgets ordenam por displayOrder e id, capabilities por capabilityId, tipos e compatíveis por code ordinal.

O conjunto é global por instalação. Quem alcança e é admitido pelo ambiente pode acessar o mesmo conjunto para leitura e escrita. Widget pertence ao dashboard indicado pela rota. Pai ausente retorna DASHBOARD_NOT_FOUND e widget ausente ou de outro pai retorna WIDGET_NOT_FOUND. Não há campos de owner nem Bearer exigido pelo código das rotas. Proteções de ingresso dependem da instalação.

## Escrita

| Campo | Tipo, validação e default |
|---|---|
| name | Dashboard, obrigatório na criação, string aparada de 1–120 |
| description | Dashboard, string até 255 ou null (default) |
| layoutType | Dashboard, string grid (default) |
| isDefault | Dashboard, booleano false (default). true desmarca o anterior atomicamente |
| displayOrder | Ambos, Int32 não negativo, default 0 |
| title | Widget, string aparada de 1–120 ou null (default) |
| capabilityId | Widget, referência existente obrigatória na criação |
| deviceId | Widget, string opcional, apenas verificação de existência e consistência, omitido/null deriva da fonte |
| widgetType | Widget, código string existente, habilitado e compatível, obrigatório na criação |
| dataMode | Widget, string current_value (default) |
| position | Widget, objeto com x/y Int32 não negativos e width/height 1–4. Default 0/0/1/1. Sobreposição permitida |
| refreshIntervalSeconds | Widget, Int32 1–86400 ou null (default). Sugestão ao cliente |
| config | Widget, objeto fechado por tipo, default do catálogo |

O binding distingue números, booleanos e strings, rejeita membros desconhecidos, duplicados e objeto raiz null. PUT tem semântica parcial. Campo omitido mantém, null reseta, e obrigatório sem default rejeita null. Position parcial no PUT mantém membros omitidos e reseta membros null individualmente. Config omitida mantém, inclusive na troca do tipo, e é validada contra o tipo efetivo. Config null restaura os defaults. Objeto config parte dos defaults do tipo e substitui as chaves informadas, com null por chave significando default. Exemplo: gauge com max=50 e decimals=2 atualizado com `{"config":{"max":60}}` fica com decimals=1. Um PUT válido sem mudança efetiva preserva updatedAt. Não há ETag.

## Catálogo e configuração

| Código | Tipos visuais | Config inicial |
|---|---|---|
| value_card | numeric, text | unit=null, decimals=1, showLastUpdated=true |
| gauge | numeric | unit=null, min=0, max=100, warningFrom=null, dangerFrom=null, decimals=1 |
| state_icon | logical, state | Config de estado abaixo |
| status_card | logical, state, text, event | Config de estado abaixo |
| line_chart | numeric | {}, modo history, enabled=false, lifecycle=planned |

Os quatro primeiros seeds são available/enabled/current_value. Compatibilidade é calculada pelo catálogo persistido, exigindo enabled, defaultDataMode=current_value e tipo visual correspondente. Config de estado tem unit=null, invertState=false, onLabel=Ligado, offLabel=Desligado, onIcon=power-on, offIcon=power-off, openLabel=Aberta, closedLabel=Fechada, openIcon=door-open, closedIcon=door-closed, pressedLabel=Pressionado, releasedLabel=Liberado e pressedIcon/releasedIcon=null. Unit tem 1–32 caracteres quando informada, labels e ícones têm 1–120, com trim. Decimals é inteiro 0–6, min/max e thresholds são números finitos, min < max, thresholds no intervalo e warningFrom ≤ dangerFrom quando ambos presentes. Flags são booleanas. Ícones são identificadores textuais sem lookup. Thresholds e showLastUpdated são dados para apresentação no cliente.

## Formas de resposta

Todos os payloads são camelCase. Os modelos Dashboard incluem os nulls definidos. Timestamps são strings UTC com Z e fração opcional. Listas vazias usam arrays.

- **Dashboard** — id, name, description (nullable), layoutType, isDefault, displayOrder, createdAt, updatedAt (nullable), widgets. **Resumo** substitui widgets por widgetCount inteiro.
- **Widget** — id, dashboardId, title (nullable), capabilityId, deviceId/capabilityCode/dataType (strings nullable), widgetType, dataMode, position, config, refreshIntervalSeconds (nullable), displayOrder, createdAt, updatedAt (nullable).
- **TipoWidget** — code, name, description (nullable), compatibleDataTypes (strings), defaultDataMode, defaultConfig, enabled (boolean), lifecycle.
- **Capability** — deviceId, deviceName, capabilityId, capabilityCode, capabilityName, dataType, unit, semanticType, currentValue, lastUpdatedAt, status, compatibleWidgets (códigos string). Somente capabilityId, status e a lista são necessariamente não nulos.
- **Widget renderizado** — widgetId, title, deviceId, capabilityId, capabilityCode, widgetType, dataType, dataMode, value, unit, label, icon, status, lastUpdatedAt, position, config, displayOrder, refreshIntervalSeconds. Title, metadados derivados, value, apresentação, lastUpdatedAt e refresh podem ser null.

| Tipo persistido | dataType / semanticType | value e currentValue quando válidos |
|---|---|---|
| float / integer | numeric / null | JSON number finito / inteiro Int64 |
| boolean | logical / null | Booleano de true/false |
| detection | logical / detection | Booleano de true/false ou detected/undetected |
| open_closed | state / open_closed | closed/open, true→closed, false→open |
| on_off / power | state / on_off | on/off, true→on, false→off |
| press | state / press | pressed/released, true→pressed, false→released |
| text | text / null | String original |
| time | event / time | Instante RFC 3339 com offset na entrada da fonte, normalizado para Z |
| Outro/ausente | null / null | null e nenhum compatível |

Tipo e tokens são comparados após trim e normalização de caixa. Valor textual preserva espaços originais quando há conteúdo. Unit vem de ValueSymbol e pode ser sobrescrita por config na renderização. Label numérico tem casas fixas, ponto decimal, arredondamento do meio para longe de zero e unidade quando disponível. Inversão troca label/ícone de estado sem modificar value.

| Ordem | Status | Condição |
|---|---|---|
| 1 | capability_missing | Fonte ausente na consulta bem-sucedida. CapabilityId salvo permanece, derivados ficam null |
| 2 | error | Falha isolada, config ilegível ou fuso necessário ausente/inválido |
| 3 | offline | Device ausente/inativo, capability inativa ou estado offline após trim e comparação sem caixa |
| 4 | no_data | Valor nulo/vazio/branco ou instante ausente/default |
| 5 | invalid_value | Conversão inválida, incompatibilidade, tipo desabilitado, instante futuro ou hora local ambígua/inexistente |
| 6 | stale | Valor válido com idade maior que 300 s |
| 7 | ok | Valor válido com idade de 0 a 300 s |

A mesma referência UTC vale para os itens da resposta. Status 1–5 deixam value/currentValue e label/icon nulos, com metadados e timestamp confiáveis preservados quando disponíveis. Stale preserva valor e apresentação. A resposta parcial permanece 200. A configuração necessária para DATETIME sem offset é `Dashboard:SourceTimeZone`, com ID IANA. Falhas globais de leitura geram erro HTTP.

## Erros

Envelope `{"error":{"code":"...","message":"...","details":{}}}`. Details pode incluir field, e message pode variar. A tabela descreve os erros produzidos nos caminhos Dashboard, sem pressupor mesmo formato para rejeições do ingresso.

| HTTP | Códigos |
|---|---|
| 400 | INVALID_REQUEST, INVALID_DASHBOARD_NAME, INVALID_DASHBOARD_DESCRIPTION, INVALID_LAYOUT_TYPE, INVALID_DISPLAY_ORDER, INVALID_WIDGET_TITLE, INVALID_WIDGET_POSITION, INVALID_WIDGET_CONFIG, INVALID_DATA_MODE, INVALID_REFRESH_INTERVAL |
| 404 | DASHBOARD_NOT_FOUND, WIDGET_NOT_FOUND, CAPABILITY_NOT_FOUND, DEVICE_NOT_FOUND, WIDGET_TYPE_NOT_FOUND |
| 405 | METHOD_NOT_ALLOWED |
| 415 | UNSUPPORTED_MEDIA_TYPE |
| 422 | WIDGET_TYPE_DISABLED, INVALID_WIDGET_FOR_CAPABILITY, UNSUPPORTED_CAPABILITY_DATA_TYPE, DEVICE_CAPABILITY_MISMATCH |
| 500 | INTERNAL_ERROR |
| 503 | DATA_SOURCE_UNAVAILABLE, timeout ou exceção MySQL classificada como indisponibilidade |

## Exemplos sintéticos

`POST /api/v1/dashboards` com application/json.

```json
{"name":"Sala","isDefault":true}
```

201, Location apontando para `/api/v1/dashboards/7`.

```json
{"id":7,"name":"Sala","description":null,"layoutType":"grid","isDefault":true,"displayOrder":0,"createdAt":"2026-09-05T12:00:00Z","updatedAt":null,"widgets":[]}
```

`POST /api/v1/dashboards/7/widgets` com application/json e capability numérica existente.

```json
{"capabilityId":22,"widgetType":"gauge","title":"Temperatura","config":{"unit":"°C","max":50}}
```

`GET /api/v1/dashboards/7/data` após criação do widget. Exemplo 200 com uma leitura válida e antiga.

```json
{
  "dashboardId":7,"name":"Sala","layoutType":"grid","generatedAt":"2026-09-05T12:10:00Z",
  "widgets":[{
    "widgetId":31,"title":"Temperatura","deviceId":"sensor-sala","capabilityId":22,
    "capabilityCode":"temperature","widgetType":"gauge","dataType":"numeric","dataMode":"current_value",
    "value":23.5,"unit":"°C","label":"23.5 °C","icon":null,"status":"stale",
    "lastUpdatedAt":"2026-09-05T12:04:00Z","position":{"x":0,"y":0,"width":1,"height":1},
    "config":{"unit":"°C","min":0,"max":50,"warningFrom":null,"dangerFrom":null,"decimals":1},
    "displayOrder":0,"refreshIntervalSeconds":null
  }]
}
```

`GET /api/v1/dashboards/0` retorna 400.

```json
{"error":{"code":"INVALID_REQUEST","message":"O id deve ser positivo.","details":{"field":"id"}}}
```
