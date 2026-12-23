# Especificação — Evolução da Dashboard API

**ID:** `SHD-DASHBOARD-API-EVOLUTION-001`

**Classe da fonte:** Normativa

**Versão:** 0.4

**Estado do workflow:** Em andamento [`In Progress`]

**Aprovação da revisão 0.4:** Aprovada [`Approved`]. O Arquiteto aprovou e ordenou a implementação da preservação da leitura válida dos widgets offline.

**Relação normativa:** A revisão 0.4 sucede a 0.3 e emenda a projeção de widgets offline da v1 §11.2. A revisão 0.3 sucedeu a 0.2. A DC-01.1 substitui a parte da DC-01 e da DA-12 sobre criação sem confirmação.
Emenda [SHD-DASHBOARD-API-V1-001@0.3](DASHBOARD-API-V1.md) para sinalizar
configuração ilegível (DASH-005/007), alterar o formato de erros do Dashboard
(DASH-008, §§8–9) e antecipar a preparação da resposta das três escritas
identificadas (DASH-005/008, §§6.4, 7–9). Preserva as demais regras da v1 e
seus critérios, ajustando AC-07/AC-10 quanto à representação de erro.
O prefixo HTTP continua `/api/v1`. A substituição do formato é direta.

## 1. Entrega, autoridade e limites

Entregar suporte confiável à manutenção básica de dashboards e widgets.
A DA-15, ajustada pelo Arquiteto, aplica Vertical Slicing à revisão integral.
SOL-01 é um cenário da homologação, junto aos demais critérios desta revisão.
O aceite integrado reúne Device API e iOS. As extensões foram transferidas
para o [planejamento](../rfc/DASHBOARD-EVOLUTION-PLANNING.md).

DA-01 a DA-15 permanecem como direção de produto, conforme a autoria 0.1
(`fab2495`). Sua disposição nesta entrega, com as DC-01 a DC-07 e a DC-01.1, consta no
[roteiro e matriz](../rfc/DASHBOARD-0.2-HOMOLOGACAO.md). Usar o ingresso e o
acesso vigentes, o conjunto global por instalação e zero ou um padrão global.
Navegação e última seleção são locais. O cliente usa largura, altura e ordem
persistidas, acomoda colisões e preserva coordenadas ao adaptar a grade.
Ownership por usuário, segregação, migração de autenticação, filas offline,
idempotência, layout em lote e infraestrutura nova ficam fora do escopo.

Preservar controller/modelo HTTP → Core → repositório Dapper → MySQL.
[Contrato de engenharia 0.1](../rfc/REPOSITORY-ENGINEERING-CONTRACT.md) e
[Repository Readiness](../rfc/REPOSITORY-READINESS.md) delimitam a habilitação
vigente, que exclui Dashboard. A análise 0.1 (`148a29d`) é histórica.
A revisão 0.4 pertence à manutenção da projeção API-03 e segue o [regime experimental de EKM-CHG-0010](../rfc/EKM-CHANGELOG.md#decisão-experimental-do-arquiteto--dashboard-device-api) aplicável às revisões dessa entrega.
O [parecer Ready da revisão 0.2](../reports/DASHBOARD-API-EVOLUTION/analysis/2026-12-21T210050Z-0.2-0a643464-bedb-4961-a048-69f649f23d89-implementability-analysis.md)
aplica-se ao snapshot `966c4a6b5ce2eda5fdf38ec113ae014933c5d762`. A revisão
0.3 recebeu [análise própria](../rfc/EKM-CHANGELOG.md#decisão-experimental-do-arquiteto--dashboard-device-api).

DC-07 prevê homologação estritamente manual pelo Arquiteto. Nenhum artefato
de teste automatizado integra o recorte. Evidências operacionais permanecem
pendentes.

## 2. API-01 e API-02 · Manutenção básica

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

O corpo 201 inclui representação e ID retornado. O widget usa `id` no
detalhe e nas escritas e `widgetId` em `/data`. Location do widget aponta
ao pai. Reutilizar os IDs retornados. PUT responde 200 com representação e
DELETE, 204 sem corpo. Validar pai antes do widget após validação sintática.

Exemplos de PUT de widget. Partindo de config com max 50 e decimals 2,
`{"config":{"max":60}}` aplica max 60 e restaura decimals 1 se esse for o
default efetivo. `{"config":null}` restaura toda a configuração do tipo.
Omitir config conserva o valor persistido. Para posição
`{"x":2,"y":3,"width":2,"height":2}`, enviar
`{"position":{"width":3,"height":null}}` resulta em x 2, y 3, width 3,
height 1. Omitir position conserva todos os membros.

## 3. API-03 · Projeção, recuperação e confirmação

### Qualidade da leitura

Preservar a precedência da v1 §11.2 na descoberta e na projeção.
`capability_missing`, `error`, `offline`, `no_data`, `invalid_value`,
`stale` e `ok` continuam sendo os estados HTTP existentes.

**API-DC03.1 · Leitura de widget offline (0.4).** Em `/data`, a condição
`offline` determina o status do widget, enquanto a leitura é resolvida
pelas regras vigentes de presença, instante, compatibilidade, conversão e
formatação. Se válida, apresentar `value`, `unit`, `label` e `icon` conforme o
tipo e a configuração, mesmo acima de 300 segundos. Se ausente ou inválida,
manter `value`, `label` e `icon` nulos. Em ambos os casos preservar o instante
original como `lastUpdatedAt` quando normalizável e manter a unidade conhecida
conforme a v1. Fonte inexistente e falha isolada, inclusive configuração
ilegível, conservam precedência sobre `offline`. Fonte disponível continua
sujeita aos estados `no_data`, `invalid_value`, `stale` e `ok`. Zero e false
são valores válidos quando compatíveis com o tipo da fonte.

A descoberta de capabilities mantém a projeção anterior. A decisão é local a
`/data` e mantém o formato HTTP, a persistência e os mecanismos de determinação
e atualização da conectividade. Instantes continuam em UTC com Z. Fuso IANA
necessário ausente ou inválido gera `error`. Hora local ambígua ou inexistente e
instante futuro invalidam a leitura. A classificação `stale` para fonte
disponível continua acima de 300 segundos e preserva valor e apresentação.
Falha isolada mantém HTTP 200 com os demais widgets. Falha global produz
500/503 conforme a causa.

### API-DC04 · Configuração ilegível

DC-04.1 (A). Cada widget no detalhe do dashboard e em `/data` expõe
`configUnreadable`, booleano obrigatório somente de leitura, calculado
ao ler a configuração armazenada, sem persistir o marcador. `true`
confirma impossibilidade de interpretar o registro e `false` confirma
leitura bem-sucedida. Ausência em resposta anterior significa diagnóstico
desconhecido. O sinal independe dos sete estados e de sua precedência.
`{}`, status error, erro de fuso e falha transitória não provam corrupção.

Exemplo de projeção com duas condições simultâneas:
`{"widgetId":31,"config":{},"configUnreadable":true,"status":"capability_missing"}`.

DC-04.2 (C). Leituras, prévia e cancelamento preservam o registro original.
A recuperação usa PUT do widget, após confirmação explícita.

| Condição observada | Ação e resultado |
| --- | --- |
| Fonte presente, config ilegível | Reler, excluir explicitamente ou restaurar com `{"config":null}`. |
| Fonte removida, config legível | Selecionar fonte compatível e enviar `{"capabilityId":95}`. A omissão de config conserva a configuração existente. |
| Fonte removida, config ilegível | Explicar a perda e confirmar `{"capabilityId":95,"config":null}` em uma operação atômica. Exclusão explícita continua disponível. Reset isolado retorna 404 CAPABILITY_NOT_FOUND. |
| Diagnóstico indeterminado | Informar indisponibilidade e permitir reler. Restauração por corrupção exige evidência. |

Omitir config preserva a configuração anterior. Null restaura defaults
efetivos. Um objeto substitui a configuração a partir dos defaults e
aplica os membros enviados. Um objeto vazio também parte dos defaults
e não serve para conservar configuração. Validar a fonte substituta,
o tipo e os defaults, sem exigir a existência da fonte antiga quando
o corpo informa a substituta. Rejeições preservam inclusive o JSON
original. Manter widget, dashboard, tipo, título, ordem, posição,
dimensões e demais campos não afetados.

Exemplo de recorte do 200 após troca e restauração de gauge com os
defaults dos seeds v1:
`{"id":31,"dashboardId":7,"capabilityId":95,"config":{"unit":null,"min":0,"max":100,"warningFrom":null,"dangerFrom":null,"decimals":1}}`.
Na releitura do detalhe, conferir os mesmos IDs, vínculo, defaults,
posição preservada e `configUnreadable:false`. Em `/data`, o mesmo
widget usa `widgetId:31`, com o sinal false mesmo se o valor estiver
indisponível. Persistir a correção mesmo se a projeção substituta se
comparar igual aos defaults. Confirmação perdida segue DC-01 e DA-12.

Na baseline, MapWidget retém `ConfigurationInvalid` internamente e os
DTOs ainda não o expõem. PrepareWidgetAsync seleciona a capability
informada quando presente e DashboardWidget.Update repõe defaults e
limpa o marcador com config:null. A recuperação e a persistência
efetivas aguardam homologação.

### API-DC06 · Representação antes do commit

Preparar toda a representação de sucesso com os dados da unidade
transacional antes de confirmar. Entregar sucesso somente após commit
confirmado. Falha de leitura, validação, mapeamento ou outra preparação
antes do commit deixa o estado anterior íntegro. Remover dependência de
enriquecimento pós-commit nos três caminhos:

| Operação | Dados para preparar a representação |
| --- | --- |
| PUT dashboard | Reutilizar o detalhe e os widgets lidos sob a unidade de escrita. Acrescentar metadados apenas das capabilities referenciadas. Fonte ausente continua representável com derivados nulos. Falha nessa consulta impede confirmar, inclusive ao trocar o padrão global. |
| POST widget | Reutilizar pai, tipo e capability já lidos pela validação. Capturar ID gerado no INSERT antes do commit e preparar corpo e referência ao pai com configuração e timestamp efetivos. |
| PUT widget | Reutilizar a linha do widget e os metadados da capability efetiva verificada na mesma unidade. Preparar o resultado validado com ID, defaults, config e timestamps, preservando createdAt e updatedAt sem mudança efetiva. |

Preservar atomicidade, ordenação e shape de sucesso, incluindo defaults e
timestamps da escrita. A consulta focada no PUT de dashboard e a preparação
antes do commit podem prolongar a trava e disputar com escritas concorrentes.
Evitar consulta ampla e reutilizar dados materializados. A fronteira entre
preparação no domínio e projeção HTTP deve preservar a separação das camadas
e cobrir toda preparação falível necessária à representação. Nenhum
impedimento específico foi demonstrado por inspeção. Exceção requer evidência
e decisão do Arquiteto. Transmissão após confirmação ainda pode falhar.

DC-06.1 (B). O Implementador identifica e documenta procedimento
reproduzível de indução manual pelo depurador em ambiente isolado para
cada caminho. O Arquiteto executa a homologação. Sem meio seguro, manter
o caso pendente, registrar a evidência ausente e devolver a questão
ao Arquiteto. O recorte exclui mecanismos de injeção de falhas. O app
não precisa identificar a fase interna da transação.

### DC-01, DC-01.1 e DA-12 · Resultado incerto

**Criação de dashboard ou widget (DC-01.1).** Um 201 válido com representação
e ID confirma a criação. Se a atualização seguinte falhar, o app permite
repetir a leitura sem repetir o POST. Rejeição comprovada preserva o
rascunho. Quando a resposta se perde ou é inconclusiva, o app preserva o
rascunho e informa a incerteza e o risco de duplicação. Texto sugerido:
“Não foi possível confirmar a criação. Tentar novamente poderá gerar um
item duplicado.”

Cada nova confirmação explícita do usuário dispara um novo POST, que pode
criar outro registro. Não há reenvio automático, busca ou contagem de
candidatos, ações especiais de reconciliação, releitura obrigatória ou
confirmação adicional. A atualização normal da tela segue disponível.
O app desconhece o estado da transação. O POST mantém o contrato existente,
sem deduplicação, chave de idempotência ou rota adicional.

**PUT e DELETE (DC-01 e DA-12).** Em resultado incerto, reler o detalhe ou a
lista aplicável, inclusive após perda da confirmação do PUT combinado.
Comparar os campos pretendidos ou a ausência do recurso com o estado
observado, sem inferir autoria nem reenviar automaticamente. Falha de
releitura mantém a incerteza. Um 500 ou 503 isolado não demonstra rollback
em nenhuma escrita.

## 4. API-DC05 · Problem Details do Dashboard

Aplicar [RFC 9457](https://www.rfc-editor.org/rfc/rfc9457.html) aos erros HTTP
produzidos pela aplicação nas rotas da §2, inclusive catálogo, capabilities
e compatibilidade. Manter respostas de sucesso e a projeção parcial 200.
TLS, proxy, ingresso, rejeições do servidor antes do pipeline e falhas após
o início da resposta podem entregar outro formato ou nenhuma resposta.
Preservar o cabeçalho Allow quando a aplicação gera 405. Rotas desconhecidas
fora das famílias contratadas seguem o tratamento geral.

DC-05.1 (B), DC-05.2 (C) e DC-05.3 (A). A aplicação substitui diretamente
o envelope legado por `application/problem+json`. O Arquiteto confirmou
ausência de consumidores operacionais do Dashboard. A substituição usa a
rota existente, sem negociação de migração ou coexistência. Sucessos
preservam as adições explícitas da DC-04.1 e falhas parciais mantêm 200.

São obrigatórios `type` (identidade primária), `title` (título estável),
`status` (igual ao HTTP emitido) e `code` (código de domínio no topo, em
correspondência unívoca com type). `detail` é opcional e sanitizado.
`field` fica no topo quando aplicável e identifica um campo público,
como `config.max`. `traceId` fica no topo quando houver correlação
existente e segura para exposição. Omitir `instance`. Preservar
diagnóstico sem expor exceções internas, SQL, pilhas, segredos ou dados
sensíveis. Não há nova infraestrutura de rastreamento nem tela exigida.

O cliente usa a URI completa, status HTTP e extensões documentadas.
Title e detail são textos humanos. A URI é absoluta, em inglês e
kebab-case, com barra final, sem identificadores de recurso ou ocorrência.
Manter a mesma URI em todos os ambientes e entre versões de mesma
semântica. O iOS não consulta o portal para interpretar o erro.
A publicação das páginas é independente desta autoria.

Mapa autoritativo da API. Cada linha identifica um tipo distinto.
`field` é omitido quando não aplicável; `detail` e `traceId` seguem
as condições acima.

| Condição e caminho | HTTP | type | code | field |
| --- | --- | --- | --- | --- |
| Roteamento/filtro/binding, forma ou JSON inválidos | 400 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/invalid-request/` | `INVALID_REQUEST` | campo público seguro, se conhecido |
| Validação de dashboard | 400 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/invalid-dashboard-name/` | `INVALID_DASHBOARD_NAME` | campo validado |
| Validação de dashboard | 400 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/invalid-dashboard-description/` | `INVALID_DASHBOARD_DESCRIPTION` | campo validado |
| Validação de dashboard | 400 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/invalid-layout-type/` | `INVALID_LAYOUT_TYPE` | campo validado |
| Validação de dashboard | 400 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/invalid-display-order/` | `INVALID_DISPLAY_ORDER` | campo validado |
| Validação de widget | 400 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/invalid-widget-title/` | `INVALID_WIDGET_TITLE` | campo validado |
| Validação de widget | 400 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/invalid-widget-position/` | `INVALID_WIDGET_POSITION` | campo validado |
| Validação de widget | 400 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/invalid-widget-config/` | `INVALID_WIDGET_CONFIG` | campo validado |
| Validação de widget | 400 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/invalid-data-mode/` | `INVALID_DATA_MODE` | campo validado |
| Validação de widget | 400 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/invalid-refresh-interval/` | `INVALID_REFRESH_INTERVAL` | campo validado |
| Aplicação, dashboard pai/detalhe ausente | 404 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/dashboard-not-found/` | `DASHBOARD_NOT_FOUND` | — |
| Aplicação, widget ausente ou de outro pai | 404 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/widget-not-found/` | `WIDGET_NOT_FOUND` | — |
| Descoberta ou vínculo, referência ausente | 404 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/capability-not-found/` | `CAPABILITY_NOT_FOUND` | — |
| Descoberta ou vínculo, referência ausente | 404 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/device-not-found/` | `DEVICE_NOT_FOUND` | — |
| Descoberta ou vínculo, referência ausente | 404 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/widget-type-not-found/` | `WIDGET_TYPE_NOT_FOUND` | — |
| Roteamento, método não admitido em rota contratada, com Allow | 405 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/method-not-allowed/` | `METHOD_NOT_ALLOWED` | — |
| Filtro/binding, mídia não admitida | 415 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/unsupported-media-type/` | `UNSUPPORTED_MEDIA_TYPE` | — |
| Aplicação, tipo desabilitado ou incompatibilidade | 422 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/widget-type-disabled/` | `WIDGET_TYPE_DISABLED` | campo público seguro, se conhecido |
| Aplicação, tipo desabilitado ou incompatibilidade | 422 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/invalid-widget-for-capability/` | `INVALID_WIDGET_FOR_CAPABILITY` | campo público seguro, se conhecido |
| Aplicação, tipo desabilitado ou incompatibilidade | 422 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/unsupported-capability-data-type/` | `UNSUPPORTED_CAPABILITY_DATA_TYPE` | campo público seguro, se conhecido |
| Aplicação, tipo desabilitado ou incompatibilidade | 422 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/device-capability-mismatch/` | `DEVICE_CAPABILITY_MISMATCH` | campo público seguro, se conhecido |
| Aplicação, falha inesperada | 500 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/internal-error/` | `INTERNAL_ERROR` | — |
| Persistência, indisponibilidade ou timeout classificado | 503 | `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/data-source-unavailable/` | `DATA_SOURCE_UNAVAILABLE` | — |

Exemplos independentes, cada linha um corpo JSON. A mídia é a mesma em todos.

```jsonl
{"type":"https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/invalid-widget-config/","title":"Configuração de widget inválida","status":400,"field":"config.max","code":"INVALID_WIDGET_CONFIG"}
{"type":"https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/invalid-request/","title":"Requisição inválida","status":400,"detail":"O corpo deve ser um objeto JSON válido.","code":"INVALID_REQUEST"}
{"type":"https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/widget-not-found/","title":"Widget não encontrado","status":404,"code":"WIDGET_NOT_FOUND"}
{"type":"https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/invalid-widget-for-capability/","title":"Visualização incompatível","status":422,"field":"widgetType","code":"INVALID_WIDGET_FOR_CAPABILITY"}
{"type":"https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/method-not-allowed/","title":"Método não permitido","status":405,"code":"METHOD_NOT_ALLOWED"}
{"type":"https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/unsupported-media-type/","title":"Mídia não suportada","status":415,"code":"UNSUPPORTED_MEDIA_TYPE"}
{"type":"https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/internal-error/","title":"Falha interna","status":500,"code":"INTERNAL_ERROR"}
{"type":"https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/data-source-unavailable/","title":"Fonte de dados indisponível","status":503,"code":"DATA_SOURCE_UNAVAILABLE"}
```

O checkout usa ASP.NET Core MVC em net9.0 e Newtonsoft. MVC oferece
`ProblemDetails` e `ProblemDetailsFactory`. A infraestrutura HTTP oferece
`IProblemDetailsService` e `AddProblemDetails`. A escolha do componente é
local, desde que binding/filtro, validação e respostas dos controllers,
405/415 do roteamento e exceções converjam no mesmo contrato restrito ao
Dashboard. Configurar tratamento global para resolver apenas essa família
pode afetar outros domínios. Preservar o pipeline geral e demonstrar
isolamento. [Referência ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/error-handling?view=aspnetcore-9.0).

Leitores de `error.code` e `error.details.field` precisam ler
`code` e `field` no topo e usar `type` como identidade primária.
A suíte HTTP Dashboard conserva contrato próprio e suas expectativas
legadas exigem adequação posterior em atuação própria. Quando o ingresso
emitir corpo divergente ou houver falha de transporte, o cliente trata
o status disponível e preserva a incerteza sobre persistência.

## 5. Critérios de aceite

Todos pendentes. Aplicam-se à revisão integral. O
[roteiro manual e matriz](../rfc/DASHBOARD-0.2-HOMOLOGACAO.md) especificam
verificação de API e aceite integrado. A viabilidade do procedimento de depuração continua por demonstrar.

| Critério | Resultado verificável | Cenários |
| --- | --- | --- |
| AC-API-01 | Criar dashboard e widget com 201 e IDs; cancelamento não envia escrita; reabrir recupera mesma configuração e leitura corrente. | SOL-01 S1–S6 |
| AC-API-02 | Verificar as 12 operações, padrão global, ordenação, tipos, vínculos, cascata, pai incorreto e fonte ausente. | MAN-01 |
| AC-API-03 | Omissão, null, objeto parcial, troca de tipo e no-op preservam ou alteram exatamente o estado previsto; rejeição é atômica. | MAN-02 |
| AC-API-04 | Sete estados, zero, false, fronteira 300/301 s e fuso; HTTP 200 parcial distinto de falha global. | SOL-01 S7, MAN-03 |
| AC-API-04A | Os quatro tipos de widget preservam a leitura válida e o instante em offline, inclusive com zero, false ou idade acima de 300 s. Leitura ausente ou inválida fica nula com status offline. Fonte inexistente e configuração ilegível mantêm precedência. | MAN-03A, MAN-03B |
| AC-API-05 | Distinguir rejeição comprovada, 201 confirmado e criação incerta. Na incerteza, preservar rascunho, avisar do risco de duplicação e permitir novo POST somente por confirmação explícita, sem verificação prévia obrigatória. Repetir só a leitura após falha de atualização de um 201 confirmado. Para PUT/DELETE incertos, reler sem reenvio automático nem inferência de autoria. | SOL-01 S7, MAN-07 |
| AC-API-10 | Sinal booleano distingue causa comprovada. Troca e restauração respeitam todas as combinações da DC-04, preservando registro em rejeição ou falha pré-commit. | MAN-04 |
| AC-API-11 | Erros do Dashboard seguem Problem Details com contrato por tipo; respostas 2xx e demais domínios preservados. | MAN-05 |
| AC-API-12 | Falha de preparação nos três caminhos deixa o banco íntegro; sucesso só depois de confirmação; perda pós-commit é verificada com evidência independente e tratamento no cliente conforme a operação. | MAN-06, MAN-07 |
