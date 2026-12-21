# Especificação — Evolução da Dashboard API

**ID:** `SHD-DASHBOARD-API-EVOLUTION-001`

**Classe da fonte:** Normativa (proposta em rascunho)

**Versão:** 0.2

**Estado do workflow:** Rascunho [`Draft`]

**Relação normativa:** Substitui a revisão documental 0.1 desta especificação.
Emenda [SHD-DASHBOARD-API-V1-001@0.3](DASHBOARD-API-V1.md) para sinalizar
configuração ilegível (DASH-005/007), alterar o formato de erros do Dashboard
(DASH-008, §§8–9) e antecipar a preparação da resposta das três escritas
identificadas (DASH-005/008, §§6.4, 7–9). Preserva as demais regras da v1 e
seus critérios, ajustando AC-07/AC-10 quanto à representação de erro.
O prefixo HTTP continua `/api/v1`. A entrada em vigor do formato novo
depende da decisão de transição.

## 1. Entrega, autoridade e limites

Entregar suporte confiável à manutenção básica de dashboards e widgets.
A DA-15, ajustada pelo Arquiteto, aplica Vertical Slicing à revisão integral.
SOL-01 é um cenário da homologação, junto aos demais critérios desta revisão.
O aceite integrado reúne Device API e iOS. As extensões foram transferidas
para o [planejamento](../rfc/DASHBOARD-EVOLUTION-PLANNING.md).

DA-01 a DA-15 permanecem como direção de produto, conforme a autoria 0.1
(`fab2495`). Sua disposição nesta entrega, com as DC-01 a DC-07, consta no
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
O parecer sobre a API existente precede DC-05 e DC-06. A revisão atual
requer análise integral e eventual qualificação em atuações próprias.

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

Preservar a precedência da v1 §11.2 em descoberta e projeção.
`capability_missing`, `error`, `offline`, `no_data`, `invalid_value`,
`stale` e `ok` são avaliados nessa ordem. Nos cinco primeiros, leitura e
label/icon são nulos, preservados somente metadados e instantes confiáveis
conforme a v1. Leitura válida torna-se stale acima de 300 s, retendo valor e
apresentação. Zero é valor. Instantes UTC com Z. Fuso IANA ausente ou inválido
quando necessário gera error. Hora local ambígua ou inexistente e instante
futuro seguem as regras de invalid_value da v1. Falha isolada mantém HTTP 200
com os demais widgets. Falha global produz 500/503, sem simular lista vazia.

### API-DC04 · Configuração ilegível

Hoje o repositório substitui configuração ilegível por objeto vazio no
modelo e mantém um marcador interno. O detalhe não expõe o marcador.
`/data` pode retornar error, também usado por outras causas, ou
capability_missing pela precedência da fonte ausente. Nenhuma dessas
respostas isoladamente prova corrupção. Uma falha global ou transitória
também não é evidência sobre o JSON armazenado.

A API deve expor evidência explícita e independente de status quando a
leitura do registro comprovar que a configuração persistida não pode ser
interpretada. **Proposta de forma pública, pendente de decisão:** acrescentar
`configurationInvalid: true` ao widget do detalhe e de `/data` somente
nesse caso. Exemplo de recorte de `/data`:
`{"widgetId":31,"config":{},"configurationInvalid":true,"status":"capability_missing"}`.
A ausência do marcador em resposta antiga ou inconclusiva não comprova
integridade. O iOS deve preservar o cartão, posição e rascunho, permitir
nova leitura e oferecer restauração confirmada ou exclusão quando a causa
for comprovada. Causa indeterminada é indisponibilidade. Leituras e prévia
preservam o registro, inclusive o JSON original.

Após confirmação, PUT `{"config":null}` aplica os defaults efetivos do
tipo sem mudar identidade, vínculo, título, posição ou ordem. O código v1
já substitui a config em memória e limpa o marcador quando config está
presente, mas valida integralmente referência, tipo, modo, posição e
configuração. Fonte removida gera 404 CAPABILITY_NOT_FOUND, preserva o
registro e impede reset isolado. Exclusão explícita continua disponível.
Uma configuração ilegível substituída deve ser de fato persistida, ainda
que a projeção substituta se compare igual aos defaults. Após êxito, o
GET de detalhe mostra os defaults e deixa de sinalizar a causa. Rejeição
preserva o registro. Resposta incerta exige releitura, conforme DC-01.
A restauração independente de fonte ausente seria exceção à validação v1
e depende do Arquiteto.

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

### DC-01 e DA-12 · Resultado incerto

201 válido com representação confirma a criação mesmo se a recarga falhar.
Rejeição comprovada preserva o rascunho. Timeout após envio, commit de
resultado desconhecido, perda de resposta após gravação e erro inconclusivo
exigem reler lista ou detalhe, sem reenvio automático. Apresentar presença
ou ausência de possíveis correspondências. Mesmo uma coincidência única
sem ID confiável não comprova autoria. Para outras mutações a comparação
verifica o estado observado. Falha de releitura mantém incerteza.

“Visualizar Dashboard” encerra a edição local com resultado desconhecido.
“Verificar novamente” repete só a leitura. “Voltar à edição” mantém o
rascunho. Nova criação exige verificação do estado persistido, aviso de
possível duplicação e ação explícita do usuário.

## 4. API-DC05 · Problem Details do Dashboard

Aplicar [RFC 9457](https://www.rfc-editor.org/rfc/rfc9457.html) aos erros HTTP
produzidos pela aplicação nas rotas da §2, inclusive catálogo, capabilities
e compatibilidade. Manter respostas de sucesso e a projeção parcial 200.
TLS, proxy, ingresso, rejeições do servidor antes do pipeline e falhas após
o início da resposta podem entregar outro formato ou nenhuma resposta.
Preservar o cabeçalho Allow quando a aplicação gera 405. Rotas desconhecidas
fora das famílias contratadas seguem o tratamento geral.

A resposta tem mídia `application/problem+json`. Proposta contratual para os
membros e identificadores abaixo, sujeita à decisão de transição e confirmação
dos campos adicionais. `type` é obrigatório e identifica a condição por URI
absoluta estável. `status` obrigatório repete o status HTTP. `title` obrigatório
resume o tipo, estável salvo localização. `detail` é opcional, descreve a
ocorrência com mensagem sanitizada e não é interpretado pelo cliente.
`field` opcional, no topo, substitui `details.field` quando há caminho de
campo público conhecido. Nunca ecoar chave arbitrária de query ou JSON.
Proposta inicial omite `code`, `instance` e `traceId`. Adoção de qualquer um
desses exige decisão explícita sobre necessidade, estabilidade e privacidade.
Não expor credenciais, valores enviados, SQL, pilhas ou informações de outros
recursos. `error`, `message` e `details` deixam de compor o envelope anterior.
O cliente usa `type`, status HTTP e extensões documentadas. Tipos
desconhecidos, corpo ausente ou formato de ingresso permitem tratamento
genérico pelo status e manutenção da incerteza quando aplicável.

Mapa proposto. Cada código atual da tabela gera um tipo distinto com sufixo
igual ao código em minúsculas e hífens (por exemplo, `invalid-widget-config`).
A URI dos exemplos usa domínio reservado. A base HTTPS definitiva, de
autoridade controlada, aguarda decisão e deve ser comum aos dois projetos.

| HTTP | Códigos atuais e condição | Campos adicionais |
| --- | --- | --- |
| 400 | INVALID_REQUEST para JSON ilegível, forma, tipo, campo, ID ou query inválidos. INVALID_DASHBOARD_NAME, INVALID_DASHBOARD_DESCRIPTION, INVALID_LAYOUT_TYPE, INVALID_DISPLAY_ORDER, INVALID_WIDGET_TITLE, INVALID_WIDGET_POSITION, INVALID_WIDGET_CONFIG, INVALID_DATA_MODE, INVALID_REFRESH_INTERVAL para validação semântica correspondente. | field se conhecido e seguro |
| 404 | DASHBOARD_NOT_FOUND, WIDGET_NOT_FOUND, CAPABILITY_NOT_FOUND, DEVICE_NOT_FOUND, WIDGET_TYPE_NOT_FOUND. Widget alheio recebe o mesmo tipo de widget ausente, sem revelar o pai real. | Nenhum exigido |
| 405 | METHOD_NOT_ALLOWED, método não aceito em rota contratada. | Nenhum |
| 415 | UNSUPPORTED_MEDIA_TYPE, escrita sem mídia admitida. | Nenhum |
| 422 | WIDGET_TYPE_DISABLED, INVALID_WIDGET_FOR_CAPABILITY, UNSUPPORTED_CAPABILITY_DATA_TYPE, DEVICE_CAPABILITY_MISMATCH. | field se conhecido |
| 500 | INTERNAL_ERROR, falha inesperada que impede a resposta. | Nenhum |
| 503 | DATA_SOURCE_UNAVAILABLE, persistência indisponível ou timeout classificado. | Nenhum |

Exemplos independentes, cada linha um corpo JSON. A mídia é a mesma em todos.

```jsonl
{"type":"https://api.example.com/problems/dashboard/invalid-widget-config","title":"Configuração de widget inválida","status":400,"field":"config"}
{"type":"https://api.example.com/problems/dashboard/invalid-request","title":"Requisição inválida","status":400,"detail":"O corpo deve ser um objeto JSON válido."}
{"type":"https://api.example.com/problems/dashboard/widget-not-found","title":"Widget não encontrado","status":404}
{"type":"https://api.example.com/problems/dashboard/invalid-widget-for-capability","title":"Visualização incompatível","status":422,"field":"widgetType"}
{"type":"https://api.example.com/problems/dashboard/method-not-allowed","title":"Método não permitido","status":405}
{"type":"https://api.example.com/problems/dashboard/unsupported-media-type","title":"Mídia não suportada","status":415}
{"type":"https://api.example.com/problems/dashboard/internal-error","title":"Falha interna","status":500}
{"type":"https://api.example.com/problems/dashboard/data-source-unavailable","title":"Fonte de dados indisponível","status":503}
```

O checkout usa ASP.NET Core MVC em net9.0 e Newtonsoft. MVC oferece
`ProblemDetails` e `ProblemDetailsFactory`. A infraestrutura HTTP oferece
`IProblemDetailsService` e `AddProblemDetails`. A escolha do componente é
local, desde que binding/filtro, validação e respostas dos controllers,
405/415 do roteamento e exceções converjam no mesmo contrato restrito ao
Dashboard. Configurar tratamento global para resolver apenas essa família
pode afetar outros domínios. Preservar o pipeline geral e demonstrar
isolamento. [Referência ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/error-handling?view=aspnetcore-9.0).

A mudança é incompatível com consumidores do envelope `error.code`.
A suíte HTTP Dashboard tem contrato próprio. Identificar consumidores
ativos antes da publicação e confirmar o parser iOS. Proposta de transição:
publicação coordenada após confirmar que consumidores ativos suportam o
novo formato. Se precisar coexistir, decidir separadamente negociação ou
versão. Esta revisão não presume migração concluída, dupla emissão ou nova
versão HTTP.

## 5. Critérios de aceite

Todos pendentes. Aplicam-se à revisão integral. O
[roteiro manual e matriz](../rfc/DASHBOARD-0.2-HOMOLOGACAO.md) especificam
verificação de API e aceite integrado. Aprovação de opções contratuais
pendentes é condição para homologar os critérios que dependem delas.

| Critério | Resultado verificável | Cenários |
| --- | --- | --- |
| AC-API-01 | Criar dashboard e widget com 201 e IDs; cancelamento não envia escrita; reabrir recupera mesma configuração e leitura corrente. | SOL-01 S1–S6 |
| AC-API-02 | Verificar as 12 operações, padrão global, ordenação, tipos, vínculos, cascata, pai incorreto e fonte ausente. | MAN-01 |
| AC-API-03 | Omissão, null, objeto parcial, troca de tipo e no-op preservam ou alteram exatamente o estado previsto; rejeição é atômica. | MAN-02 |
| AC-API-04 | Sete estados, zero, false, fronteira 300/301 s e fuso; HTTP 200 parcial distinto de falha global. | SOL-01 S7, MAN-03 |
| AC-API-05 | Rejeição comprovada e resultado incerto distinguíveis; releitura sem POST automático e sem atribuir autoria por coincidência. | SOL-01 S7, MAN-07 |
| AC-API-10 | Causa comprovada é distinguível; reset confirmado persiste defaults e preserva o cartão; falha preserva o registro. | MAN-04 |
| AC-API-11 | Erros do Dashboard seguem Problem Details com contrato por tipo; respostas 2xx e demais domínios preservados. | MAN-05 |
| AC-API-12 | Falha de preparação nos três caminhos deixa o banco íntegro; sucesso só depois de confirmação; perda pós-commit permanece reconciliável. | MAN-06, MAN-07 |
