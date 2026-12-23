# Dashboard 0.3 — Rastreabilidade e homologação manual

**Classe da fonte:** Roteiro operacional

Vinculado à [especificação 0.3](../specs/DASHBOARD-API-EVOLUTION.md).
Execução pelo Arquiteto. Usar ambiente isolado, dados sintéticos e registros
sanitizados. Registrar versões de API e app, instalação, IDs, HTTP, tela e
estado persistido conforme o cenário. A verificação própria da API usa HTTP
e banco. A verificação própria iOS usa tela e tráfego observado. O aceite
integrado combina ambas. Tempo, esforço, retrabalho e intervenções são
observações, sem limiares de aceite.

## Matriz

| Origem e decisão | Disposição 0.2 | Aceite e cenário |
| --- | --- | --- |
| API-01/02, DA-01 a DA-04, DA-15, DC-02/03 | Preservados acesso, conjunto global, manutenção, layout/dimensões v1 e seleção local. DA-15 aplica entrega fechada integral. | AC-API-01/02/03, SOL-01, MAN-01/02 |
| API-03, DA-11/12, DC-01, DC-01.1 | Qualidade e precedência preservadas. Criação incerta permite nova tentativa explícita após aviso de risco. PUT/DELETE incertos preservam releitura. | AC-API-04/05, S7, MAN-03/07 |
| DASH-007, config ilegível, DC-04 | DC-04.1 (A) e DC-04.2 (C) fecham o sinal e a recuperação por combinação de fonte e config. | AC-API-10, MAN-04 |
| DASH-008, details limitado, DC-05 | DC-05.1 (B), DC-05.2 (C) e DC-05.3 (A) fecham URI, campos e troca direta. | AC-API-11, MAN-05 |
| API-03/P-01, DASH-008, DC-06 | DC-06.1 (B) define depurador isolado para comprovar rollback nas três escritas. | AC-API-12, MAN-06/07 |
| DA-05 a DA-10, DA-13/14 e desdobramentos de DA-11/12 | API-04–07, AC-API-06–09 e P-03–05 transferidos ao [planejamento](DASHBOARD-EVOLUTION-PLANNING.md). Dimensões e configuração básica ficam na entrega. | Sem aceite nesta revisão |
| DC-07, EKM-GAP-0002 | Homologação manual. Autoridade do schema segue aberta e schema efetivo é dependência operacional. | Pré-condições comuns |

## SOL-01 · Aceite integrado

Pré-condições para todos os passos. Instalação de homologação acessível pelo
ingresso real do app, aplicação manual do DDL confirmada, MySQL/InnoDB,
permissões, collation, catálogo efetivo com gauge habilitado e fuso IANA
coerente com DATETIME. Fonte numérica conhecida, preferencialmente tensão
da bateria em V. Isolar lista vazia sem apagar dashboards existentes.
Se houver dados ou fonte alternativa, registrar desvio. Usar IDs retornados.
S5 depende da repetição da configuração após S4. S6 depende do êxito de S5.
Preparar os ensaios S7 separadamente para preservar evidência.

| ID / vínculo | Objetivo e dados | Passo e esperado | Observado | Evidência | Situação |
| --- | --- | --- | --- | --- | --- |
| S1 API-01 | Confirmar vazio | Abrir app. GET lista 200 com items vazio, tela permite criar. Falha global em ensaio separado mantém erro. | — | — | Pendente |
| S2 API-02 | Criar Sistema solar | Confirmar criação. 201 com ID, grid, isDefault false e widgets vazios; Location do detalhe. | — | — | Pendente |
| S3 API-02 | Descobrir gauge, fonte numérica | Selecionar dispositivo e fonte; catálogo mostra gauge elegível, sem gráfico desabilitado na escolha. | — | — | Pendente |
| S4 API-02 | Prévia 0–16 V, uma casa | Visualizar e cancelar. Tráfego sem POST de widget e pai continua vazio. | — | — | Pendente |
| S5 API-02/DC06 | Persistir escala e posição 0/0/1/1 | Repetir e confirmar uma vez. 201 com ID no corpo, config efetiva e Location do pai. | — | — | Pendente |
| S6 API-02/03 | Recuperar identidade e leitura | Fechar e reabrir. Conferir IDs, fonte, posição, escala, unidade herdada e leitura corrente em /data. | — | — | Pendente |
| S7 API-03/DC-01.1 | Diferenciar zero, offline e criação incerta | Fornecer zero válido com a fonte online e depois offline. Conferir valor 0 nos dois ensaios de /data e status offline quando aplicável. Em outro ensaio, observar offline com valor nulo quando faltar leitura válida. Em ensaio de criação conforme MAN-07, perder a confirmação e observar aviso de incerteza e risco de duplicação, rascunho preservado e ausência de POST automático. Confirmar nova tentativa e observar um novo POST sem releitura obrigatória nem confirmação adicional. | — | — | Pendente |

## Verificação própria da API

Pré-condições comuns do SOL-01, cliente HTTP e leitura autorizada do banco.
Usar IDs de ensaio e snapshots antes/depois. Fixtures especiais e manipulação
de disponibilidade só em ambiente isolado autorizado. Sem meio seguro de
reproduzir uma falha, registrar a condição não executada e a evidência
faltante. Nenhum ponto de injeção está contratado.

| ID / vínculo | Objetivo, preparação e dados | Ação e resultado esperado | Observado | Evidência | Situação |
| --- | --- | --- | --- | --- | --- |
| MAN-01 API-01/02 | Dois dashboards, quatro tipos, fontes compatíveis e uma removível | Exercitar as 12 operações da §2. Conferir status/corpos, ordenação, padrão ou ausência, pai de outro widget, exclusões, cascata, fonte preservada após excluir widget e widget preservado após remover fonte. | — | — | Pendente |
| MAN-02 API-02 | Gauge com max 50, decimals 2 e posição 2/3/2/2 | Aplicar exemplos da §2, omissão, no-op, troca de tipo e config inválida. Comparar GET/SQL e timestamps; rejeição preserva snapshot. | — | — | Pendente |
| MAN-03 API-03 | Fixtures dos sete estados, boolean false, zero, idade controlada, fuso e uma falha isolada | Comparar descoberta e /data com precedência aplicável; medir 300 e 301 s contra generatedAt. Confirmar 200 parcial; em indisponibilidade global, 503 ou 500 conforme causa. | — | — | Pendente |
| MAN-03A API-DC03.1 | Gauge e Value Card numéricos, State Icon e Status Card com fontes de estado ou lógicas compatíveis. Usar valores zero e false e configurações de apresentação observáveis. | Em /data, comparar fonte disponível com leitura válida e fonte offline com a mesma leitura, recente e acima de 300 s. Conferir value, unit, label e icon aplicáveis, mesmo lastUpdatedAt e status offline. Observar a descoberta separadamente, com currentValue nulo para offline. | — | — | Pendente |
| MAN-03B API-DC03.1/DC-04 | Widgets offline com valor ausente, inválido ou com instante futuro. Incluir widget com configuração ilegível e widget com fonte removida. | Observar offline com value/label/icon nulos para leitura ausente ou inválida e lastUpdatedAt conhecido preservado. Configuração ilegível retorna error e fonte removida retorna capability_missing, com os diagnósticos vigentes e HTTP 200 parcial. | — | — | Pendente |
| MAN-04 API-DC04 | Fixtures e casos A–G abaixo | Comparar detalhe, /data e JSON original no banco, observando sinal independente dos sete estados. | — | — | Pendente |
| MAN-05 API-DC05 | Rotas de todas as famílias, corpo inválido e snapshots de endpoints não Dashboard | Conferir cada tipo do mapa em roteamento, binding, aplicação e persistência. Capturar status, mídia, URI completa, code, title, field aplicável, traceId seguro existente e ausência de instance. Conferir Allow no 405, sanitização e distinção de respostas do ingresso. Conferir sucessos e 200 parcial. Comparar sucessos e erros em outros domínios, incluindo Groups. | — | — | Pendente |
| MAN-06 API-DC06 | Três ensaios com depurador conforme tabela abaixo | Comprovar falha tratada durante preparação e rollback por resposta HTTP, fase observada e leitura independente após término. | — | — | Pendente |
| MAN-07 DC-01/DC-01.1/DC-06 | Confirmação de POST, PUT e DELETE em ensaios separados | Executar as variantes abaixo com dados sintéticos. Confrontar o efeito persistido e o que o cliente observou. | — | — | Pendente |

### MAN-04 · Recuperação por condição

Preparar snapshots do widget e dos bytes/representação do JSON original
conforme o tipo da coluna MySQL. Usar JSON aceito pelo banco que o leitor
da aplicação não consiga interpretar. Confirmar a fixture antes do ensaio.
95 indica uma fonte compatível de ensaio; usar o ID real.

| ID | Objetivo e preparação | Passos e resultado esperado | Observado | Evidência | Situação |
| --- | --- | --- | --- | --- | --- |
| MAN-04A | Fonte presente, config ilegível | Reler detalhe e /data com sinal true. Confirmar PUT config:null. Comparar identidade, posição, defaults persistidos e sinal false após releitura. | — | — | Pendente |
| MAN-04B | Fonte ausente, config legível | Confirmar capabilityId:95, omitindo config. Somente vínculo e metadados afetados mudam, config permanece e diagnóstico false. | — | — | Pendente |
| MAN-04C | Fonte ausente, config ilegível | Confirmar capabilityId:95 e config:null juntos. Conferir vínculo e defaults em uma operação, sinal false e demais campos preservados. Em fixture equivalente, conferir exclusão explícita. | — | — | Pendente |
| MAN-04D | Fonte ausente, config ilegível | Tentar config:null isolado. Esperar 404 CAPABILITY_NOT_FOUND e snapshot intacto. | — | — | Pendente |
| MAN-04E | Destino incompatível, config ilegível | Enviar troca e reset, esperar 422 INVALID_WIDGET_FOR_CAPABILITY e JSON original intacto. | — | — | Pendente |
| MAN-04F | Diagnóstico indeterminado ou cancelamento | Observar aviso e somente releitura para causa indeterminada. Em fixture ilegível, abrir recuperação e cancelar antes do envio. Sem PUT e com snapshot intacto. Conferir separadamente erro de fuso com config legível, sem sinal true. | — | — | Pendente |
| MAN-04G | Falha de preparação após troca e reset | Aplicar MAN-06C como variação da recuperação. Conferir vínculo, JSON original e demais campos após rollback. | — | — | Pendente |

### MAN-06 · Rollback por falha de preparação

Em cada ensaio, capturar snapshot inicial. Enviar requisição válida,
observar mudanças ainda dentro da transação aberta e interromper no
depurador durante a preparação da representação. Induzir falha tratável
pelo fluxo normal e observar tratamento e rollback. Registrar resposta
HTTP, evidência da fase e leitura independente do banco após o término.
Um breakpoint isolado, rejeição antecipada, inspeção de código, término
do processo ou perda da resposta não comprovam rollback nessa fase.

O Implementador deve documentar ferramenta, ponto e passos reproduzíveis
por caminho em ambiente isolado. A viabilidade continua pendente. Sem
meio seguro, registrar qual fase ou evidência faltou e devolver a questão
ao Arquiteto. O cenário de perda após commit é MAN-07.

| ID | Requisição válida e pré-condição | Comparação após a falha | Observado | Evidência | Situação |
| --- | --- | --- | --- | --- | --- |
| MAN-06A | PUT dashboard com isDefault:true em dashboard diferente do padrão atual | Ambos os registros, flags de padrão e timestamps permanecem iguais ao snapshot. | — | — | Pendente |
| MAN-06B | POST widget compatível em pai conhecido | Composição anterior intacta, nenhuma inserção persistida e pai intacto. Continuidade dos IDs não é evidência de rollback. | — | — | Pendente |
| MAN-06C | PUT widget com config diferente. Repetir com troca e reset de MAN-04G. | JSON, vínculo, posição, ordem e timestamps iguais ao snapshot. | — | — | Pendente |


### MAN-07 · Confirmação e resposta perdida

- **Criação incerta.** Ensaiar POST de dashboard e de widget separadamente. Se
  houver meio controlado, perder a resposta após a gravação e registrar
  ausência de confirmação no cliente. O Arquiteto verifica a gravação por
  ID no banco, com snapshot independente antes da nova tentativa. Observar
  aviso de incerteza e de possível duplicação, rascunho preservado e tráfego
  sem reenvio automático. Confirmar novamente sem releitura obrigatória ou
  confirmação adicional. Observar um novo POST. Registrar o efeito da
  tentativa, com ou sem duplicação. A existência de duplicata não é condição
  de aceite. A evidência por ID pertence à homologação.
- **Criação confirmada ou rejeitada.** Receber 201 válido com representação e
  ID, provocar falha na atualização seguinte e observar que uma nova leitura
  não repete o POST. Em rejeição comprovada, conferir rascunho preservado e
  ausência de gravação. Um 500 ou 503 isolado não comprova rollback.
- **PUT e DELETE incertos.** Perder a confirmação em ensaios separados,
  incluindo o PUT combinado de troca de fonte e reset. Reler lista ou
  detalhe, comparar campos ou ausência do recurso e registrar o estado
  observado sem atribuir autoria. Em falha de releitura, observar que a
  incerteza persiste e que não há reenvio automático.

Se faltar meio seguro de produzir ou distinguir a fase da perda, registrar
a evidência faltante e manter o caso pendente.
