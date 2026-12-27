# EKM — Histórico de mudanças

## EKM-CHG-0015 — Consulta de Device Settings

A primeira revisão de SHD-DEVICE-SETTINGS-QUERY-001 consolida a seleção de padrões por Scope, a precedência integral da
personalização e a projeção explícita no GET dedicado. A view permanece
em uso na consulta geral. A atualização de índice foi informada pelo
Arquiteto e está registrada na
[análise de impacto](../reports/DEVICE-SETTINGS-QUERY/investigation/2026-12-27-impacto-com-decisoes-complementares.md).

O [parecer da revisão 0.1](../reports/DEVICE-SETTINGS-QUERY/analysis/2026-12-27T025808Z-0.1-d5ed05ac-a28f-4234-9c35-8237e3c831ce-implementability-analysis.md)
registrou Ready. Após o Challenge, o Arquiteto identificou um cenário
incompatível com `DeviceSettings.Value NOT NULL`.

A [revisão 0.2](../specs/DEVICE-SETTINGS-QUERY.md) corrige o AC-03 e
explicita a diferença entre o parâmetro HTTP e a chave persistida de
prefixos. A [reavaliação](../reports/DEVICE-SETTINGS-QUERY/analysis/2026-12-27T030813Z-0.2-3bdc75f5-aff0-4554-bda5-3998470a0168-implementability-analysis.md)
classificou a 0.2 como Ready. O Arquiteto aceitou o parecer, aprovou a
revisão no commit `7c2aded27eba0bc7e772b1b9398e5a7188ad548a` e autorizou
a implementação, registrada como Em andamento [`In Progress`]. O
[relatório de implementação](../reports/DEVICE-SETTINGS-QUERY/implementation/2026-12-27T031412Z-0.2-0af0dcaf-e491-4714-832f-e4bce634a955-implementation.md)
registra o build e as evidências operacionais pendentes.

### Aprovação da implementação e integração

O Arquiteto aprovou a implementação de `SHD-DEVICE-SETTINGS-QUERY-001@0.2`
no commit avaliado `f44946756a17f7ccea8126ee90f1507cfef38085` e autorizou
sua integração à `main`, considerando o relatório de implementação e a
[revisão independente](../reports/DEVICE-SETTINGS-QUERY/review/2026-12-27T031514Z-0.2-dd0cb573-3369-4863-8c98-71b0e19e3f42-independent-engineering-review.md).
A autorização inclui acompanhar a publicação da imagem e o CD centralizado.
O aceite operacional dos critérios HTTP/MySQL da consulta permanece pendente.

## EKM-CHG-0014 — Adoção da EKOM 6.0

Por ordem do Arquiteto, a SmartHome-DeviceApi adota a EKOM 6.0 na
[revisão indicada em AGENTS.md](../../AGENTS.md). O
[registro anterior](REPOSITORY-READINESS.md) e as disposições de Repository
Readiness nas transações abaixo preservam as decisões da época. Com a nova
versão, avaliações, habilitações, revogações e exceções ao mecanismo deixam
de produzir efeitos na Device API. As demais disposições de cada decisão
seguem aplicáveis em seus respectivos alcances, inclusive as autorizações
específicas de escopo e as condições de homologação.

Permanecem aplicáveis o contrato de engenharia, o método, a análise de
implementabilidade e a revisão. A ordem é documental e preserva os limites
das autorizações experimentais anteriores.
[Relatório de adoção](../reports/EKOM-6-ADOPTION/implementation/2026-12-27T021321Z-6.0-adocao.md).

## EKM-CHG-0013 — Separação CI/CD da Device API

**Estado:** Aberta [`Open`]. **Workflow:** Em andamento [`In Progress`] 0.7.

### Comparação do flag de CD na revisão 0.7

O Arquiteto aprovou a semântica nativa do GitHub Actions para
`CENTRAL_CD_ENABLED`. Variações de capitalização de `true` habilitam o
dispatch quando as demais condições são satisfeitas. A ausência, o valor
vazio e valores sem correspondência mantêm o dispatch desabilitado.
A decisão usa diretamente a comparação da plataforma e evita duplicar
a regra de habilitação. Seu alcance é o emissor da Device API.

O achado R1 do parecer de `768e983` foi resolvido por adequação da
[especificação](../specs/DEVICE-API-CI-CD.md), com preservação do workflow
e do relatório original. R2 e R3 permanecem para a homologação operacional,
que inclui a integração à `main`. [Disposição dos achados](../reports/DEVICE-API-CI-CD/review/2026-12-26T000458Z-0.7-06cc1dc4-01e4-487a-afcf-b77a680b32c2-review-disposition.md).

**Consolidação 0.6.** O Arquiteto encerrou o webhook do Portainer como via
automatizada e manteve `CENTRAL_CD_ENABLED` como controle do dispatch exclusivo
ao Infra-IoT. O job emissor usa `production`. A integração à `main` e a
homologação operacional permanecem pendentes.

A DA-15 aceita o risco residual das refs do destino. A análise 0.5 conclui Ready.

A DA-13 substitui o mecanismo anterior por `workflow_dispatch`. A
[especificação 0.3](../specs/DEVICE-API-CI-CD.md) incorpora a confirmação do
Arquiteto de que o Compose legado não é utilizado. A [reanálise](../reports/DEVICE-API-CI-CD/analysis/2026-12-24T022353Z-0.3-1e6fe05d-63f6-42f9-b21e-6d3c68434738-implementability-analysis.md)
registra a conferência das referências e a dependência do aceite do CD.

**DA-01 · Exceção experimental aprovada.** O Arquiteto autorizou, exclusivamente
para esta evolução, a exceção à restrição de escopo de `SHD-ENGINEERING-001@0.1`
e dispensou Repository Readiness. Autorizou a especificação simplificada e sua
análise de implementabilidade. O contrato e a qualificação permanecem em seus
escopos vigentes. As demais regras do EKOM continuam aplicáveis.

**Ordem complementar · CD centralizado.** O Arquiteto estendeu expressamente
a dispensa de Repository Readiness e a autorização para atuar além das
restrições de escopo dos contratos a Infra-IoT e SmartHome-DeviceApi,
exclusivamente nesta evolução. Os contratos e os registros de Repository
Readiness permanecem preservados. Especificação, análise, revisão e
autorizações operacionais continuam aplicáveis.

As decisões da ordem de consolidação (ADR-0013 no Infra-IoT) atribuem à
Device API a publicação da imagem e a solicitação autenticada de deploy por
digest, e reservam a execução do CD ao Infra-IoT. A DA-12 reserva o runner ao repositório
privado do Infra-IoT. A revisão histórica 0.2 redefine
a integração e [A análise](../reports/DEVICE-API-CI-CD/analysis/2026-12-24T021453Z-0.2-853f4e67-8f74-49a9-b7e1-a04460b2ade5-implementability-analysis.md) registra as evidências pendentes para
a transição e a remoção do Compose.

O Arquiteto declarou obsoleto e fora de uso o Compose local. A
especificação histórica 0.1 registra a fonte externa
identificada, a proposta de remoção condicionada e os dados operacionais
a confirmar. [Análise de implementabilidade](../reports/DEVICE-API-CI-CD/analysis/2026-12-23T185521Z-0.1-9383f248-674b-47bb-9163-bbde70d951b3-implementability-analysis.md)
classificou a versão como `Not Ready — Evidence Required` devido à falta de
evidência sobre o acesso e o isolamento do runner existente.

## EKM-CHG-0012 — Estilo do Gauge e ordenação dos widgets

**Estado:** Aberta [`Open`]. **Workflow:** Aprovada [`Approved`], em andamento [`In Progress`] 0.2.

O Arquiteto aprovou as decisões DA-01 a DA-11 do incremento e ordenou a
consolidação documental de [SHD-DASHBOARD-STYLE-ORDER-001@0.2](../specs/DASHBOARD-WIDGET-STYLE-AND-ORDER.md).

O Arquiteto aprovou o snapshot `6722700` e autorizou a implementação integral após a reanálise `Ready` publicada em `fe29534`.

**Implementação.** Código e build entregues para revisão independente. A homologação manual permanece pendente. [Relatório de implementação](../reports/DASHBOARD-API-V1/implementation/2026-12-23T040010Z-0.2-34ffc5d1-dbe9-4fb8-9d77-83529a173258-implementation.md).

**Revisão documental 0.2.** A ordem documental incorpora DA-13 a DA-15
em resposta aos pareceres `17fa98f` e `e43e4de`. A última sequência
confirmada passa a reger a edição. A recuperação do teto usa normalização
confirmada e a incerteza bloqueia novas escritas de ordem no Dashboard
afetado até releitura bem-sucedida. O contrato HTTP de ordenação e a
decisão experimental DA-11 permanecem vigentes nos respectivos alcances.

**DA-12 · Limite da ordenação automática.** Em revisão exclusivamente
documental, o Arquiteto aprovou HTTP 409 `DISPLAY_ORDER_LIMIT_REACHED`
quando o POST omite `displayOrder` e o maior valor já está no teto de Int32.
O iOS preserva o rascunho e orienta a reorganização. Na revisão 0.1, foi preservada
a regra de concluir sem alteração e sem requisição.

**DA-11 · Extensão experimental de Repository Readiness.** O Arquiteto
estendeu a revogação experimental de EKM-CHG-0010 a este incremento na Device API e
no iOS até sua conclusão, cancelamento ou nova decisão. A revogação abrange as
condições derivadas de entrada, inclusive nova qualificação ou extensão de
contrato de engenharia. Permanecem aplicáveis os contratos vigentes em seus
respectivos escopos, a análise de implementabilidade, a revisão e a
homologação pelo Arquiteto. A decisão limita-se a este incremento e preserva
as avaliações históricas e as normas EKOM.

## EKM-CHG-0011 — Persistência da aparência dos widgets do Dashboard

**Estado:** Aberta [`Open`]. **Workflow:** Aprovada [`Approved`], em andamento [`In Progress`] 0.1.

O Arquiteto ordenou a formalização de [SHD-DASHBOARD-APPEARANCE-001@0.1](../specs/DASHBOARD-WIDGET-APPEARANCE.md)
e aprovou as decisões DA-01 a DA-13 deste incremento. A ordem cobre autoria documental.

**DA-13 · Extensão experimental de Repository Readiness.** O Arquiteto estendeu
a revogação experimental de EKM-CHG-0010 a este incremento, na Device API e
no iOS, até seu encerramento, cancelamento ou nova decisão arquitetural. A
dispensa alcança Repository Readiness e suas condições derivadas de entrada,
incluindo nova qualificação ou extensão de contrato de engenharia como condição
da implementação. Permanecem aplicáveis os contratos de engenharia nos seus
alcances respectivos, as demais regras e etapas EKOM, a análise de
implementabilidade, a revisão de engenharia e a homologação manual pelo
Arquiteto. A decisão preserva os registros históricos das avaliações anteriores
e tem validade experimental, limitada a este incremento.

O Arquiteto ampliou a especificação 0.1 para incluir os limiares inferiores
de atenção e perigo do Gauge, a ordem estrita entre limiares e a homologação
manual correspondente, sob o mesmo regime experimental. A análise Ready em `cc506e6` permanece histórica, vinculada ao snapshot
`629eb39` anterior à ampliação. A versão nominal 0.1 permanece em Draft.

**DA-17 · Ordenação não decrescente dos limiares do Gauge.** O Arquiteto
aprovou a alternativa C. A igualdade é válida em configurações novas e
existentes, preservando a edição visual e a recuperação com configuração
legível. A decisão resolve normativamente o conflito registrado no
[parecer de implementabilidade](../reports/DASHBOARD-API-APPEARANCE/analysis/2026-12-22T230228Z-0.1-5f186b4a-7a15-498c-bd26-b9aef86949bf-implementability-analysis.md).
O parecer permanece histórico para o snapshot analisado. A especificação
permanece em Draft 0.1 e a revisão documental está disponível para avaliação.


Em 22/12/2026, o Arquiteto aprovou a versão 0.1 no snapshot `bc94f17` e
autorizou a implementação integral, com parecer Ready em `099e11c` e contrato
complementar iOS em `bc0f267`. A DA-13 continua aplicável. A homologação
manual permanece sob responsabilidade do Arquiteto.

A implementação da Device API e o build canônico foram entregues para revisão.
A especificação permanece em `In Progress`. [Relatório de implementação](../reports/DASHBOARD-API-APPEARANCE/implementation/2026-12-22T231840Z-0.1-8b786208-9f99-4b5f-8da4-cc91a1696513-implementation.md).

## EKM-CHG-0010 — Evolução da Dashboard API

**Estado:** Open. **Workflow:** Correções 0.3 submetidas à revisão técnica.

O Arquiteto autorizou a autoria de
SHD-DASHBOARD-API-EVOLUTION-001@0.1 (histórico em `fab2495`)
e aprovou a estratégia experimental de entregas funcionais progressivas,
com SOL-01 como primeiro percurso do incremento 01. A revisão preserva a
autoridade e o histórico da v1 em EKM-CHG-0005. P-01, P-03, P-04 e P-05
aguardam decisão por incremento. A análise formal e a qualificação do
recorte dependem de ordens posteriores.

[Relatório de autoria](../reports/DASHBOARD-API-EVOLUTION/2026-12-21T150744Z-0.1-autoria.md).

A revisão 0.2, registrada em `966c4a6`, contratou manutenção básica integral conforme DC-01 a DC-07.
SOL-01 integra a [homologação manual](DASHBOARD-0.2-HOMOLOGACAO.md).
Config ilegível, Problem Details e preparação anterior ao commit passam a
integrar o contrato proposto. As extensões migram para o
[planejamento](DASHBOARD-EVOLUTION-PLANNING.md). A análise 0.1 permanece
histórica. [Relatório de autoria 0.2](../reports/DASHBOARD-API-EVOLUTION/2026-12-21T185534Z-0.2-autoria.md).

Complemento do Draft 0.2 sobre `201cfad`: incorporadas DC-04.1/04.2,
DC-05.1/05.2/05.3 e DC-06.1. O contrato define `configUnreadable`, troca
atômica com restauração, mapa de Problem Details e homologação por
depurador isolado. [Relatório complementar](../reports/DASHBOARD-API-EVOLUTION/2026-12-21T200154Z-0.2-autoria-complementar.md).

A [revisão 0.3](../specs/DASHBOARD-API-EVOLUTION.md) incorpora DC-01.1
após o Ready da 0.2. A mudança normativa se limita ao comportamento
esperado do consumidor e ao aceite integrado de POST incerto. S7 e
MAN-07 verificam aviso, rascunho e nova confirmação explícita sem
releitura obrigatória. O Ready da revisão 0.2 permanece vinculado a 966c4a6.
A [análise integral da Device API 0.3](../reports/DASHBOARD-API-EVOLUTION/analysis/2026-12-21T224112Z-0.3-7050e9d2-0db0-4e28-abef-9023659f4aa1-implementability-analysis.md)
classificou o snapshot 2388d1d como Ready. Homologação manual e
qualificação do recorte permanecem pendentes.
[Relatório de autoria](../reports/DASHBOARD-API-EVOLUTION/2026-12-21T222957Z-0.3-autoria-dc-01.1.md).

### Decisão experimental do Arquiteto — Dashboard Device API

Em 21/12/2026, o Arquiteto revogou experimentalmente a exigência de
Repository Readiness para a construção integral da manutenção básica do
Dashboard nos dois projetos, incluindo dependências compartilhadas estritamente
necessárias e revisões desta entrega. A exceção vale durante implementação,
revisão, correções, integração, homologação manual e encerramento, até o
encerramento/cancelamento ou nova decisão explícita. Não alcança outras
funcionalidades, incrementos futuros ou EKOM em geral.

Os diagnósticos anteriores, inclusive Not Ready, permanecem históricos e
inalterados. A decisão retira seu efeito impeditivo somente neste escopo, sem
qualificar o repositório ou ampliar SHD-ENGINEERING-001@0.1. Ficam dispensadas
extensão focal, nova avaliação, classificação Ready e habilitação motivadas
exclusivamente por Repository Readiness. Regras independentes, especificação,
revisão de código, aceite e homologação manual pelo Arquiteto permanecem
aplicáveis. A regra comum permite ao Arquiteto ordenar explicitamente a
implementação da revisão sem promoção documental separada; esta decisão de
revogação não é essa ordem.

Esta decisão aplica-se a EKM-CHG-0010, SHD-DASHBOARD-API-EVOLUTION-001@0.3,
análise Ready no snapshot 2388d1d, com base no diagnóstico 8405924. Evidências
de dificuldades reais de orientação ou preparo serão registradas brevemente
nos registros normais da entrega, com impacto, resolução e referências
disponíveis. A retrospectiva ao encerramento não condiciona o aceite funcional.

O Arquiteto ordenou expressamente a implementação integral de
SHD-DASHBOARD-API-EVOLUTION-001@0.3 (2388d1d), conforme Ready em f28d80f.
Implementação iniciada sobre 1623468 sob a exceção acima. Build canônico
autorizado. Homologação manual reservada ao Arquiteto.

Código e build canônico concluídos. [Relatório de implementação](../reports/DASHBOARD-API-EVOLUTION/implementation/2026-12-22T012100Z-0.3-ca993a2e-e775-4872-ac76-3eb4253e1423-implementation.md)
rastreia critérios, inspeção e procedimentos MAN-06/07. Revisão e
homologação manual pendentes.

O Arquiteto determinou a correção de R1 e R2 na 0.3 e manteve R3 para
avaliação funcional na homologação. R4 e R5 foram postergados. A refatoração
de R5 aguarda a definição do modelo de engenharia compartilhado.
[Submissão das correções à revisão técnica](../reports/DASHBOARD-API-EVOLUTION/implementation/2026-12-22T021128Z-0.3-f8e33a16-a0fd-4436-9e85-32f2b6a04c65-implementation-corrections.md).

**Revisão 0.4 · Leitura de widgets offline.** O Arquiteto aprovou API-DC03.1 e ordenou a implementação. `/data` preserva leituras válidas com status offline. Código e build canônico entregues. Revisão e homologação pendentes. [Análise Ready](../reports/DASHBOARD-API-EVOLUTION/analysis/2026-12-23T163557Z-0.4-9aa7a474-3322-4163-a111-cb5e128f9285-implementability-analysis.md) e [relatório de implementação](../reports/DASHBOARD-API-EVOLUTION/implementation/2026-12-23T163641Z-0.4-4e842fd9-7608-4ed4-872b-e4ac52e39990-implementation.md).

## EKM-CHG-0009 — Configuração por arquivo da Devices API

**Estado:** Closed por decisão do Arquiteto em 30/11/2026. **Workflow:** Approved / Done 0.1; promoção para `main` autorizada.

[Especificação](../specs/DOCKER-SWARM-SECRETS.md) revisada para separar o
contrato de configuração da API do provisionamento externo do arquivo. Mantém
`Development` local sem arquivo e exige fonte de ambiente confiável e arquivo
válido em `Production`; arquivo presente inválido falha sem fallback. [Nova
análise](../reports/DOCKER-SWARM-SECRETS/analysis/2026-11-28T030354Z-0.1-973053ab-82a4-4e28-b530-7510794e5cb7-implementability-analysis.md)
concluiu Ready técnico. O Arquiteto aprovou explicitamente a versão e estendeu
Repository Readiness ao escopo limitado de bootstrap/KeyPerFile; decisão e
evidência constam em [Repository Readiness](REPOSITORY-READINESS.md) e na
[avaliação](../reports/repository-readiness/2026-11-28T031617Z-0.1-8a136f88-2e3f-4f92-9d27-4681448629a1.md).
O build canônico da API, o build do projeto de testes e a execução direcionada
dos 23 casos passaram; os testes da suíte `Retired` não foram executados.
Nenhum HTTP, banco ou operação externa foi executado. Em 30/11/2026, o Arquiteto decidiu encerrar a especificação e autorizou commit, push e promoção para `main`. A guarda documental EKOM global continua falhando somente por diagnósticos históricos independentes, conforme a classificação de achados no relatório final de validação.

## EKM-CHG-0008 — Preparação da qualificação EKOM

**Aprovação registrada:** contrato SHD-ENGINEERING-001@0.1 e adoção/habilitação
EKOM 5.0 no recorte foram aprovados pelo Arquiteto em 23/09/2026, “Aprovo!”.
[Nova avaliação Ready](../reports/repository-readiness/2026-09-24T013135Z-0.1-approved-b4cb6af9-d2d1-4717-94a6-a4f09a50b632.md) resolve Q-01/Q-02;
AGENTS.md reconciliado. Demais domínios não habilitados. Registro sem código,
build/testes/HTTP/banco/deploy. Contrato não recebeu alteração de regras;
relatórios e especificação funcional anteriores preservados.

### Histórico da preparação

**Estado:** Open. **Alcance:** capabilities e dependências da funcionalidade de ar 0.2.

Ordem humana: preparar contrato e qualificação antes da implementação.
[Contrato 0.1](REPOSITORY-ENGINEERING-CONTRACT.md) em Proposed; [avaliação](../reports/repository-readiness/2026-09-24T010845Z-0.1-5a49a376-9cb5-41f6-8230-2ef148769689.md) e [estado operacional](REPOSITORY-READINESS.md) Not Ready por aprovação do contrato e adoção/habilitação pendentes. Conteúdo mínimo confrontado com precedentes; sem insuficiência técnica material identificada no alcance proposto. AGENTS.md 4.6 preservado até decisão de adoção 5.0; nenhuma aprovação inferida. Nenhum código, build, teste, banco ou configuração alterado. Especificação funcional 0.2 e relatórios anteriores preservados. Qualificação não abrange todo o legado nem encerra lacunas/debitos.


## EKM-CHG-0007 — Estado composto de ar-condicionado

**Estado:** Open. **Workflow:** In Progress — código e build 0.2 entregues para revisão; validação HTTP/MySQL pendente.

[Relatório de implementação](../reports/AIR-CONDITIONER-STATE/implementation/2026-09-24T021132Z-0.2-c8ed4cde-b583-477a-86d4-5f8cda26cb1e-implementation.md): normalização e combinação no Core, leitura sem escrita, inclusão direta/embutida e PATCH protegidos; persistência transacional. Build final exit 0, zero erros; avisos preexistentes documentados. Nenhum teste/HTTP/banco/deploy executado. Especificação e análises anteriores preservadas. Conclusão operacional não declarada.

Decisões humanas de 23/09/2026: defaults off/cool/22; seleção de modo liga;
JSON parcial combina; null restaura padrão; power explícito prevalece sobre
mode. Registro e reanálise autorizados. [Especificação 0.2](../specs/AIR-CONDITIONER-STATE.md)
e [nova análise](../reports/AIR-CONDITIONER-STATE/analysis/2026-09-24T005515Z-0.2-b36f13f3-3d18-43a2-a437-176e65d33011-implementability-analysis.md) reconciliam B-01/B-02/B-03.
Qualificação de engenharia/readiness do repositório não localizada; Ready da
funcionalidade não habilita implementação. Nenhum código/build/teste/HTTP/banco
ou deploy executado. Hash e referências verificados; guarda documental ausente.

### Histórico 0.1 preservado

**Estado:** Open. **Workflow:** Draft; análise `Not Ready — Specification Defect`.

O Arquiteto aceitou o rascunho e ordenou seu registro e análise em 22/09/2026.
[Especificação 0.1](../specs/AIR-CONDITIONER-STATE.md), com JSON textual em
Capabilities.Value varchar(1000), comandos simples e preservação atômica.
[Análise](../reports/AIR-CONDITIONER-STATE/analysis/2026-09-23T024531Z-0.1-23ac1bde-af17-40e6-8bbf-eabd429251ff-implementability-analysis.md) vinculada ao hash
exato registra B-01 (legado/inicialização), B-02 (modo/energia) e B-03
(entrada de estado completo). Pendências não foram resolvidas por inferência.
Qualificação de engenharia/readiness do repositório não localizada; análise
não habilita implementação. Nenhum código, teste, banco, schema ou deploy
alterado/executado; guarda documental ausente. Nenhum débito ou encerramento
normativo declarado. Registro e análise documentais, sem implementação.


## EKM-CHG-0006 — Suíte integrada HTTP Dashboard

**Atalhos solicitados pelo Arquiteto:** Makefile da raiz agora fornece
run-test e clear-test independentes, com manifesto configurável compartilhado.
[Registro da adaptação](../reports/DASHBOARD-API-INTEGRATION-TESTS/implementation/2026-09-06T032207Z-0.1-841c66d8-fcd0-4938-8289-5e884a12137b-makefile-shortcuts.md).
Somente dry-run/sintaxe verificados; nenhuma execução de testes ou limpeza.

**Estado:** Open. **Workflow:** In Progress.

**Ordem humana:** criar suíte automatizada de criação, consulta e alteração;
exclusão somente por comando de limpeza independente via API. Não executar
nenhum cenário nesta atuação. Contrato complementar
[0.1](../specs/DASHBOARD-API-INTEGRATION-TESTS.md), com
[análise Ready](../reports/DASHBOARD-API-INTEGRATION-TESTS/analysis/2026-09-06T021335Z-0.1-d6c4ac27-5714-422a-9bdf-82ea02a5c880-implementability-analysis.md).
Implementação e build do projeto novo autorizados; API e suíte Retired intactas.

**Entrega:** `tests/Api.IntegrationTests`, comandos run e cleanup separados,
manifesto persistente e conferência de propriedade pela API.
[Relatório](../reports/DASHBOARD-API-INTEGRATION-TESTS/implementation/2026-09-06T023221Z-0.1-580c8d1e-f5fc-4ff1-b50e-7aef3801c25c-implementation.md)
registra build final exit 0, zero erros/avisos. Nenhum teste, HTTP ou limpeza
executado; evidência operacional Not Executed, entrega para Revisão.


## EKM-CHG-0005 — Dashboard API v1

**Estado:** Open. **Workflow:** In Progress, reimplementação entregue para Revisão.

**Especificação:** [SHD-DASHBOARD-API-V1-001@0.3](../specs/DASHBOARD-API-V1.md).

**Decisão humana de 05/09/2026:** o Arquiteto rejeitou a entrega de
`a1f292d`/`90d5061` por não seguir os precedentes do repositório e ordenou
reimplementação integral conforme nomenclatura, estilo, modelos/contratos,
controllers, rotas/endpoints e queries, exceto precedentes imprecisos ou
defeituosos. A rejeição foi registrada antes da alteração do código. A ordem
original da 0.3 cobre esta correção; nenhum novo aceite foi presumido.

**Correção atual:** modelos HTTP e entidades explícitos, serviços por interface,
resultados MVC e persistência/queries conforme os precedentes. Sem mudança de
contrato funcional 0.3, pacotes ou APIs anteriores.
[Relatório corretivo](../reports/DASHBOARD-API-V1/implementation/2026-09-05T233757Z-0.3-c7fc139b-4018-4bea-b6d3-6b35860a446a-reimplementation.md)
registra precedentes, exceções, rastreabilidade e limitações. Build final exit 0,
zero erros e dois avisos preexistentes; nenhuma execução de testes/HTTP/banco.
SQL não aplicado, SourceTimeZone não configurado. P-07/EKM-GAP-0002 aberta;
DDL corrigido não migra eventual schema da implementação rejeitada.

**Histórico preservado:** [análise 0.1](../reports/DASHBOARD-API-V1/analysis/2026-09-05T015215Z-0.1-9cf22d3a-0934-4360-8a4d-a9330c4c74f4-implementability-analysis.md)
identificou seis bloqueadores; [análise 0.2](../reports/DASHBOARD-API-V1/analysis/2026-09-05T022820Z-0.2-7df58234-3f0d-48e0-a1e4-896030148778-implementability-analysis.md)
manteve B-04. A decisão humana pela precedência de 11.2 foi incorporada na 0.3;
a [reanálise Ready](../reports/DASHBOARD-API-V1/analysis/2026-09-05T023452Z-0.3-c825daa4-0797-4357-8a48-82de0ed12147-implementability-analysis.md)
se aplica ao snapshot `3a8c4ca27c3812a8a20452c456504f5512aadb87fdc7c17444646591f3af7139`.
O [relatório da entrega rejeitada](../reports/DASHBOARD-API-V1/implementation/2026-09-05T025714Z-0.3-50c7654c-c78e-4d19-aa77-10fc5f53b503-implementation.md)
e seus logs são históricos e não constituem aceite.

Sem aprovação operacional, integração em main ou conclusão Done. Api.Tests
continua Retired. A guarda documental continua ausente. Nenhum débito aceito
ou lacuna encerrada; inspeção documental não substitui evidência operacional.

## EKM-CHG-0004 — CapabilityType por id

**Estado:** Closed

**Especificação:** `SHD-CAPABILITY-TYPE-ID-001@0.2`.

**Implementação:** Validada e testada pelo Arquiteto. Workflow `Done`.

**Decisão e autorização:** após a entrega 0.1, o Arquiteto ordenou substituir
GET por nome por GET individual somente em `/api/v1/capabilities-types/:id`.
A revisão 0.2 incorpora a correção e o Location do POST por id; listagem e
filtro name permanecem. A ordem de correção autoriza esta implementação após
nova análise; promoção registrada antes da alteração de código.

**Branch:** `spec/capability-type-id`, baseline `b310b01`, árvore inicialmente limpa.

**Análise atual:** `Ready`, `docs/reports/CAPABILITY-TYPE-ID/analysis/2026-09-05T011011Z-0567d22b-92cb7a87-7715-44ab-b007-9a3acecb5b82-implementability-analysis.md`.
SHA-256 `0567d22b2b1a3b0a376893a6b52cf67e1d071309472bba89b70ec12b5042066d`.

**Histórico:** versão 0.1 implementada em `b310b01`; relatórios anteriores
preservados em `docs/reports/CAPABILITY-TYPE-ID/`. A revisão atual emenda seu
contrato de GET individual e Location, sem encerrar lacunas ou aceitar débitos.

**Validações:** build canônico aprovado, saída 0, zero erros e um aviso fora
do delta; inspeção dos cinco critérios e integridade textual aprovadas.
HTTP/banco e testes pelo agente: `Not Executed`, preservados historicamente.
Guarda documental ausente. Validação e testes declarados pelo Arquiteto e
aceitos para encerramento; comandos, cenários e logs não foram informados.

**Relatório de implementação:** `docs/reports/CAPABILITY-TYPE-ID/implementation/2026-09-05T011121Z-0567d22b-3af01aa2-0190-4147-9641-18a4b5044986-implementation.md`.

**Encerramento humano (04/09/2026):** “Implementação validada e testada. Encerre
a especificação e promova para a main”. Versão 0.2 encerrada por decisão humana.

**Entrega:** integração em `main` autorizada; o histórico Git registra sua
execução. Relatórios de análise e implementação permanecem imutáveis.

## EKM-CHG-0003 — Suporte à manutenção administrativa de Groups

**Estado:** Closed

**Data de abertura:** 02/09/2026

**Especificação:** `SHD-GROUPS-MAINTENANCE-SUPPORT-001@0.1` em
`docs/specs/GROUPS-MAINTENANCE-SUPPORT.md`

### Objetivo

Adequar leitura, criação, patch e exclusão de Groups para habilitar a nova
superfície de manutenção do aplicativo AIoTSmartHome.

### Decisões

- coleção vazia será representada por `200 []`;
- POST aceitará ausência de `id` e `capabilities`, persistirá o ícone opcional
  e manterá compatibilidade com capabilities opcionais de consumidores
  anteriores;
- PATCH aceitará somente `replace` de `name`, `active` e `icon`, preservando
  associações;
- DELETE distinguirá Group inexistente e removerá relações atomicamente sem
  excluir capabilities;
- contratos HTTP de leitura, criação e patch serão separados localmente;
- nenhum artefato de teste integra a versão; validação integrada depende de
  autorização e MySQL descartável.

### Estado

A versão 0.1 está Concluída [`Done`] por decisão do Arquiteto em 02/09/2026.
DTOs de criação e patch foram separados, guards e `ProblemDetails` foram
aplicados, INSERT passou a persistir `IconName`, PATCH atualiza somente os
campos solicitados e DELETE remove relações em transação explícita. O build
`dotnet build src/Api/Api.csproj --configuration Release` terminou com código
zero. O Arquiteto informou a conclusão da validação, julgou as evidências
suficientes e autorizou a promoção para `main`; detalhes técnicos adicionais da
validação não foram registrados neste repositório. Testes automatizados,
publicação, deploy e alteração do aplicativo consumidor não integraram esta
execução. A integração é comprovada pelo histórico Git.

## EKM-CHG-0002 — Especificação de reset de settings específicos de device

**Estado:** Open

**Data de abertura:** 2026-07-24

**Especificação:** `SHD-SETTINGS-RESET-001@0.1` em
`docs/specs/DEVICE-SETTINGS-RESET.md`

## 1. Objetivo e escopo

**Objetivo:** especificar o reset dos settings específicos de um device com
contrato explícito de rota, persistência, respostas HTTP e idempotência, e
conduzir a mudança pelos gates da EKM.

**Incluído:** especificação, transação, mapa, dossiê e bootstrap dos agentes;
registro da decisão global sobre `tests/Api.Tests`; ciclos de autoria e
Technical Readiness Review.

**Fora de escopo:** implementação, solução, testes, banco, build, automações,
deploy e definição de payload de erro além do status `404`.

## 2. Baseline e branch

- Repositório:
  `/Users/marcelocostamiranda/source/IoT/SmartHome/Services/SmartHome-DeviceApi`.
- Referência de origem: `main`.
- Commit de origem: `3fde52003d23b76d4a76be33e6b416beca0f1a7c`.
- Worktree de origem: limpo.
- Branch da mudança: `spec/device-settings-reset`.
- Fontes normativas: `SHD-SETTINGS-RESET-001@0.1`, `AGENTS.md`, fontes EKM
  externas apontadas dinamicamente e `docs/rfc/KNOWLEDGE-MAP.md`.
- Lacunas preexistentes relevantes: `EKM-GAP-0002` e `EKM-GAP-0003`.

### 2.1 Handoffs e contrato EKM aplicável

| Etapa | Checkpoint de entrada | Estados esperados | Fonte e versão do contrato | Compatibilidade ou normalização | Resultado da admissão |
|---|---|---|---|---|---|
| Autoria inicial | `main@3fde52003d23b76d4a76be33e6b416beca0f1a7c` | `Draft` até entrega em `Proposed / Pending Review / Not Started / Not Ready` | EKM dinâmica vigente em 24/07/2026 | Branch exclusiva criada a partir de `main` | `Accepted` |
| Primeira análise | `spec/device-settings-reset@eb5ed262dfa830f62aa936bb02ce7420780fdd3d` | `Proposed / Pending Review / Not Started / Not Ready` | EKM dinâmica vigente em 24/07/2026, anterior ao gate 0.4 | O contrato da época não separava formalmente admissão e TRR | `Not Applicable` |
| Autoria corretiva | `spec/device-settings-reset@a3cbb556d3388d2987da1e87b46c20c97945ff65` | Retorno `Needs Clarification` | EKM dinâmica vigente em 25/07/2026 | Decisões humanas incorporadas e revisão anterior invalidada | `Accepted` |
| Nova análise | `spec/device-settings-reset@535e376e961574c449e9ed4bcb283db1ae66d5ed` | `Proposed / Pending Review / Not Started / Not Ready` | `/Users/marcelocostamiranda/source/EKM-guidelines/docs/experiments/COORDINATED-ACTOR-MODEL.md`, versão 0.4 | Sem normalização adicional; checkpoint aderente ao gate de admissão | `Accepted` |
| Implementação | Checkpoint de saída desta aprovação humana (`Pending`) | `Approved / Implementable / Not Started / Not Ready` | `/Users/marcelocostamiranda/source/EKM-guidelines/docs/experiments/COORDINATED-ACTOR-MODEL.md`, versão 0.4 | Aprovação humana registrada; desvios documentais conhecidos do Analista aceitos como não bloqueantes e preservados para avaliação posterior | `Pending` |

## 3. Autoria da especificação

- Autor: Autor da Especificação.
- Checkpoint de entrada inicial:
  `main@3fde52003d23b76d4a76be33e6b416beca0f1a7c`.
- Decisões humanas recebidas: rota `PUT
  /api/v1/devices/{device_id}/settings/reset`, sem body; remoção de todas as
  linhas específicas do device em `DeviceSettings`; resolução da identificação
  pública para chave interna; preservação de settings não específicos;
  retornos `204/404`; idempotência.
- Fatos e fontes consultadas: controllers, contratos, repositórios e queries de
  device settings; mapa, dossiê e EKM externa.
- Lacunas indispensáveis no primeiro handoff: nenhuma declarada.
- Opções não solicitadas ou itens fora de escopo: body de `404` e telemetria.
- Estado produzido: `Proposed / Pending Review / Not Started / Not Ready`.
- Checkpoint de saída inicial:
  `eb5ed262dfa830f62aa936bb02ce7420780fdd3d`.
- Checkpoint de entrada da autoria corretiva:
  `a3cbb556d3388d2987da1e87b46c20c97945ff65`.
- Decisões humanas adicionais:
  - `tests/Api.Tests` está `Retired` em todo o repositório desde 25/07/2026 e
    deve ser ignorado em todas as situações;
  - o reset exige build de `src/Api/Api.csproj`, inspeção da
    query/repositório, verificação de alteração exclusiva no device alvo e
    validação funcional ou integrada de sucesso, ausência de linhas, `404` e
    idempotência;
  - body de `404` e telemetria permanecem fora de escopo.
- Checkpoint de saída da autoria corretiva:
  `b7238c557578fcab1d5ff13e524a16e87cc3ff47`.

O Autor não alegou implementabilidade. A seção 13 retornou a `Pending Review`
após a correção normativa.

## 4. Engenheiro Analista

### 4.1 Primeira Technical Readiness Review

- Responsável: Engenheiro Analista.
- Checkpoint de entrada:
  `spec/device-settings-reset@eb5ed262dfa830f62aa936bb02ce7420780fdd3d`,
  worktree limpo.
- Contrato EKM aplicável: fonte dinâmica vigente em 24/07/2026; a versão exata
  não foi preservada no registro histórico.
- Resultado do gate de admissão: `Not Applicable`, pois o contrato anterior
  não separava formalmente o gate da revisão.
- Divergências de admissão: nenhuma registrada.
- Resultado da Technical Readiness Review: `Implementable`.
- Registro integral: seção 13 da especificação no checkpoint
  `a3cbb556d3388d2987da1e87b46c20c97945ff65`.
- Requisitos e dimensões analisados: `DSR-001` a `DSR-010`, compatibilidade,
  dependências, DI e viabilidade das validações.
- Natureza da lacuna: `Tooling` e `Evidence`; na data da revisão,
  `tests/Api.Tests` não compilava e ainda não existia decisão humana de
  descontinuação nem evidência substituta.
- Classificação histórica da decisão: `Blocking`.
- Lacuna necessária à época: sanear a suíte ou declarar evidência alternativa.
- Comandos e verificações executados: inspeção de contratos HTTP,
  repositórios, queries e baseline; execução da suíte. O comando exato não foi
  preservado pelo registro anterior e não é inferido nesta normalização.
- Resultado relevante: falha de compilação da suíte histórica por chamadas de
  `DeviceMetricsController.Save` sem `deviceId`.
- Operações Git e externas: atualização documental e commit do parecer; nenhuma
  alteração de implementação.
- Artefatos temporários: nenhum registrado.
- Reconciliação de saída: `Technical readiness` alterado para
  `Needs Clarification`, seção 13 preenchida e retorno à autoria.
- Checkpoint de saída:
  `a3cbb556d3388d2987da1e87b46c20c97945ff65`.
- Gate seguinte executado: retorno à autoria e decisão humana.

### 4.2 Nova Technical Readiness Review

- Responsável: Engenheiro Analista.
- Checkpoint de entrada:
  `spec/device-settings-reset@535e376e961574c449e9ed4bcb283db1ae66d5ed`,
  worktree limpo.
- Contrato EKM aplicável:
  `/Users/marcelocostamiranda/source/EKM-guidelines/docs/experiments/COORDINATED-ACTOR-MODEL.md`,
  versão 0.4.
- Resultado do gate de admissão: `Accepted`.
- Divergências de admissão: nenhuma.
- Resultado da Technical Readiness Review: `Needs Clarification`.
- Registro integral: seção 13 de `SHD-SETTINGS-RESET-001@0.1`.
- Requisitos e dimensões analisados: `DSR-001` a `DSR-010`, contratos HTTP,
  persistência, dependências/DI, compatibilidade e viabilidade das validações
  obrigatórias.
- Natureza das lacunas: `None` (sem lacuna normativa indispensável).
- Ocorrência operacional observada: `Tooling` (falha de restore no build
  canônico durante a análise).
- Classificação de dúvidas e decisões declaradas:
  `Non-blocking`, `Out of scope` e `Unrequested option`, sem lacuna normativa
  indispensável.
- Lacunas ou decisões necessárias:
  - decisão necessária: `NONE`;
  - repetição de `dotnet build src/Api/Api.csproj` registrada como validação
    obrigatória pendente da etapa do Engenheiro Implementador.
- Comandos e verificações executados:
  - `git branch --show-current`;
  - `git rev-parse HEAD`;
  - `git status --porcelain`;
  - leituras integrais de `AGENTS.md`, fontes EKM externas obrigatórias,
    templates aplicáveis e fontes locais do mapa;
  - inspeções de controllers, contratos, DI, repositórios e queries do domínio
    de device settings;
  - `dotnet build src/Api/Api.csproj`.
- Resultados e saídas relevantes:
  - admissão `Accepted`;
  - matriz DSR completa preenchida na seção 13.2 com requisitos classificados;
  - build canônico executado com ocorrência operacional de restore
    (`exit_code=1`, `Restaurar falhou em 300,9s`), sem erros de compilação de
    código reportados;
  - resultado binário da TRR mantido como `Implementable`, pois não houve
    ambiguidade normativa nem decisão funcional ausente.
- Operações Git e externas: atualização documental e commit de checkpoint desta
  etapa; nenhuma alteração de implementação e nenhuma operação externa.
- Artefatos temporários criados, alterados ou removidos: criação transitória de
  `Library/Application Support/Microsoft/DeveloperTools/deviceid` pelo ambiente
  de build; diretório não rastreado `Library/` removido antes do checkpoint,
  sem persistência no repositório.
- Reconciliação de saída:
  - metadado `Technical readiness` ajustado para `Implementable`;
  - seção 13.2 preenchida integralmente;
  - transação reconciliada com gate `Accepted`, TRR concluída, ocorrência
    operacional de tooling registrada e decisão necessária `NONE`;
  - worktree contendo apenas artefatos documentais autorizados desta etapa.
- Checkpoint de saída: `Pending`.
- Gate seguinte: aprovação humana para implementação.

## 5. Aprovação humana para implementação

- Resultado: `Approved`.
- Responsável: Marcelo Miranda.
- Data: 2026-07-25.
- Especificação e versão: `SHD-SETTINGS-RESET-001@0.1`.
- Technical Readiness Review aprovada: resultado `Implementable` registrado na
  seção 13 de `docs/specs/DEVICE-SETTINGS-RESET.md` no checkpoint
  `8d7b2fdf5e7e00a10cb30b4e6ad4f5ae0dd603e1`.
- Baseline abrangido:
  `spec/device-settings-reset@8d7b2fdf5e7e00a10cb30b4e6ad4f5ae0dd603e1`,
  worktree limpo.
- Limites ou ressalvas:
  - implementar exclusivamente `DSR-001` a `DSR-010`;
  - não executar, reparar, evoluir ou usar `tests/Api.Tests` como evidência ou
    bloqueio;
  - executar o build canônico `dotnet build src/Api/Api.csproj`;
  - produzir as demais evidências obrigatórias da seção 10 da especificação;
  - preservar como desvios aceitos desta execução as inconsistências
    documentais já identificadas no registro do Analista; elas não bloqueiam
    esta promoção e serão avaliadas pelo Validador de Integridade da EKM;
  - o Implementador não está autorizado a reescrever o parecer do Analista.
- Checkpoint aprovado para implementação: `Pending` (o SHA desta aprovação
  integra o próprio checkpoint e será informado no handoff).

Esta seção registra a decisão humana explícita de aprovar a especificação e o
checkpoint acima para implementação.

## 6. Engenheiro Implementador

- Responsável: Engenheiro Implementador.
- Checkpoint de entrada: `spec/device-settings-reset@12bde0a5b48046b763ea6a098e8e630a547b3bfe`, worktree limpo.
- Estados reconfirmados: `Approved / Implementable / Not Started / Not Ready`.
- Transação: `EKM-CHG-0002`, estado `Open`.
- Aprovação humana aplicável: Marcelo Miranda, 25/07/2026, registrada na seção 5 para `SHD-SETTINGS-RESET-001@0.1`.
- Reconfirmação do baseline: concluída. A comparação entre o checkpoint da TRR aprovada `8d7b2fdf5e7e00a10cb30b4e6ad4f5ae0dd603e1` e o checkpoint de entrada confirmou somente a transição documental para `Approved` e o registro da aprovação humana; o contrato DSR-001 a DSR-010 não sofreu mudança material.
- Resultado: `Implemented`.

| Requisitos | Alteração | Evidência |
|---|---|---|
| `DSR-001`, `DSR-002`, `DSR-003` | `DeviceSettingsController` recebeu `ResetDeviceSettingsAsync` com `[HttpPut("reset")]` no controller existente e sem parametro `[FromBody]`. | Rota resultante `PUT /api/v1/devices/{device_id}/settings/reset`; inspecao do diff e diagnosticos sem erros nos arquivos alterados. |
| `DSR-004` | `IDeviceSettingsRepository.ResetAsync` e `DeviceSettingsRepository.ResetAsync` resolvem a chave interna antes da remocao. | Query `GetDeviceKeyByDeviceId`: `SELECT Id FROM Devices WHERE DeviceId = @DeviceId`; ausencia da chave retorna `false`. |
| `DSR-005`, `DSR-006` | A remocao usa a query `DeleteDeviceSettingsByDeviceKey`. | A unica escrita adicionada e `DELETE FROM DeviceSettings WHERE DeviceId = @DeviceKey`; `Devices` e somente lida, e nenhuma tabela de settings globais, herdados ou padrao e escrita. |
| `DSR-007`, `DSR-008` | O repositorio retorna `true` para device resolvido, mesmo com `DELETE` sem linhas afetadas; a action retorna `NoContent()`. | Inspecao do fluxo: nao ha verificacao de quantidade de linhas removidas antes do `204`. |
| `DSR-009` | A action converte `false` do repositorio em `NotFound()`. | Inspecao do fluxo de ausencia da chave interna. |
| `DSR-010` | Repeticoes resolvem o mesmo device e executam o mesmo `DELETE` restrito, que permanece sem efeito apos o primeiro reset. | Inspecao da query e do fluxo `true -> NoContent()` sem dependencia de linhas afetadas. |

- Arquivos alterados: `src/Api/Controllers/DeviceSettingsController.cs`; `src/Core/Contracts/Repositories/IDeviceSettingsRepository.cs`; `src/Data.Repositories/Repositories/DeviceSettingsRepository.cs`; `src/Data.Repositories/Repositories/Queries/DeviceSettingsQuery.cs`; `docs/specs/DEVICE-SETTINGS-RESET.md`; este registro.
- Decisoes mecanicas: `ResetAsync` retorna `bool` para separar device inexistente de device existente sem settings; a chave interna e lida como `long?`; nao foram adicionados body, payload de erro, telemetria ou refatoracao fora do recorte.
- Inspecao da query e repositorio: `GetDeviceKeyByDeviceId` resolve somente `Devices.Id` pela identificacao publica; `DeleteDeviceSettingsByDeviceKey` altera somente `DeviceSettings` pelo identificador interno; o repositorio fecha a conexao no `finally` como os demais metodos existentes.
- Validacoes executadas:
  - `dotnet build src/Api/Api.csproj`: executado; falhou no restore apos `301,0s`, sem erro de compilacao de codigo reportado.
  - diagnosticos dos quatro arquivos alterados: sem erros.
  - `git diff --check`: executado; em arquivo legado `CRLF`, o Git padrao classificou o `CR` de novas linhas como whitespace final. A verificacao equivalente `git -c core.whitespace=cr-at-eol diff --check` passou, sem whitespace real.
  - inspecao do diff, query e repositorio: confirmou que a unica mutacao e o `DELETE` restrito a `DeviceSettings` do device resolvido.
- Validacoes pendentes: validacao funcional ou integrada de sucesso, device existente sem linhas, `404` e idempotencia. O ambiente nao fornece banco isolado nem fixture autorizada; a configuracao local existente nao autoriza executar `DELETE` contra dados desconhecidos. A tentativa complementar `dotnet build src/Api/Api.csproj --no-restore` foi encerrada sem resultado final pelo controle do terminal e nao e usada como evidencia.
- Suite retirada: `tests/Api.Tests` nao foi executada, alterada, reparada nem usada como evidencia.
- Artefatos temporarios: o build criou `Library/Application Support/Microsoft/DeveloperTools/deviceid`; o diretorio nao rastreado `Library/` foi removido antes da reconciliacao. Nenhum artefato temporario permanece no worktree.
- Operacoes Git e externas: leituras de `git branch --show-current`, `git rev-parse HEAD`, `git status --porcelain`, `git show` e `git diff`; verificacoes de integridade do diff; commit de checkpoint autorizado para formar a saida desta etapa; nenhuma operacao de rede, deploy, push, merge, tag ou alteracao de branch.
- Reconciliacao: o diff esta limitado aos quatro arquivos de implementacao, ao estado da especificacao e a esta secao 6; a secao 13 da especificacao e o parecer do Engenheiro Analista foram preservados sem alteracao. Checkpoint de saida: a ser formado por commit autorizado; proximo gate: Engenheiro Tech Lead.

## 7. Engenheiro Tech Lead

- Responsável: Engenheiro Tech Lead.
- Checkpoint de entrada: `spec/device-settings-reset@f1586fae9b068ca28b39cd5f356b6fcb3a54d96e`, worktree limpo.
- Validações repetidas:
  - checkpoint: `git branch --show-current` = `spec/device-settings-reset`; `git rev-parse HEAD` = `f1586fae9b068ca28b39cd5f356b6fcb3a54d96e`; `git status --porcelain` sem saída antes da atuação;
  - revisão independente do diff completo `12bde0a5b48046b763ea6a098e8e630a547b3bfe..f1586fae9b068ca28b39cd5f356b6fcb3a54d96e`: seis arquivos, sendo quatro de implementação e dois registros autorizados;
  - `dotnet build src/Api/Api.csproj`: falhou no restore após `301,0s`; não houve resultado de compilação utilizável;
  - `git diff --check 12bde0a5b48046b763ea6a098e8e630a547b3bfe f1586fae9b068ca28b39cd5f356b6fcb3a54d96e`: reportou `CRLF` como whitespace final nas linhas novas de `DeviceSettingsController.cs`; essa saída é compatível com o arquivo legado e não demonstra whitespace material por si só;
  - não foi executado `tests/Api.Tests`; não houve operação de banco, pois não existe ambiente isolado autorizado.
- Parecer: `Não verificável`.

| Requisito ou dimensão | Resultado | Evidência | Severidade | Ação necessária |
|---|---|---|---|---|
| `DSR-001` a `DSR-003` | `CONFORME` por inspeção estática | `DeviceSettingsController.ResetDeviceSettingsAsync` está no controller existente, com `[HttpPut("reset")]` e sem parâmetro `[FromBody]`; a rota composta é `PUT /api/v1/devices/{device_id}/settings/reset`. | `BAIXA` | `NENHUMA` |
| `DSR-004` | `CONFORME` por inspeção estática | `GetDeviceKeyByDeviceId` consulta `Devices.Id` por `Devices.DeviceId`; `ResetAsync` só monta o `DELETE` após obter a chave interna. | `BAIXA` | `NENHUMA` |
| `DSR-005` e `DSR-006` | `CONFORME` por inspeção estática | A única mutação nova é `DELETE FROM DeviceSettings WHERE DeviceId = @DeviceKey`; não há escrita em `Devices`, settings globais, herdados ou padrão. | `BAIXA` | `NENHUMA` |
| `DSR-007`, `DSR-008` e `DSR-010` | `CONFORME` por inspeção estática | Após resolução do device, o repositório retorna `true` sem depender do total de linhas removidas; a action retorna `NoContent()`, inclusive em repetição. | `BAIXA` | `NENHUMA` |
| `DSR-009` | `CONFORME` por inspeção estática | Ausência de chave interna produz `false` em `ResetAsync`, convertido em `NotFound()` pela action. | `BAIXA` | `NENHUMA` |
| Cancelamento, DI e falhas de infraestrutura | `CONFORME` por inspeção estática | `CancellationToken` é propagado aos dois `CommandDefinition`; `IDeviceSettingsRepository` já está registrado como scoped; exceções não são suprimidas e seguem o middleware global. | `BAIXA` | `NENHUMA` |
| Compatibilidade e escopo do diff | `CONFORME` | O diff adiciona o endpoint e o fluxo de persistência correspondente, preserva `GET` e `PUT` existentes e não altera schema, migrações, automação, deploy ou suíte retirada. | `BAIXA` | `NENHUMA` |
| Build canônico obrigatório | `NÃO VERIFICÁVEL` | A repetição de `dotnet build src/Api/Api.csproj` falhou no restore após `301,0s`; `--no-restore` não foi usado como substituto. | `ALTA` | Disponibilizar restore funcional e repetir o build canônico no checkpoint aplicável. |
| Validação funcional/integrada de sucesso, device sem linhas, `404`, idempotência e preservação efetiva dos demais settings | `NÃO VERIFICÁVEL` | A especificação exige essa evidência; não há banco isolado, fixture ou autorização para executar `DELETE` contra a configuração disponível. | `ALTA` | Arquiteto/Coordenação devem disponibilizar ambiente isolado e autorização, executar o procedimento da seção 9 e registrar evidências. |
| Integridade textual | `RISCO NÃO BLOQUEANTE` | `git diff --check` marcou `CRLF` nas linhas novas do controller. O relatório do Implementador descreve a mesma característica de arquivo legado; a verificação equivalente com `cr-at-eol` permanece pendente de confirmação nesta atuação. | `MÉDIA` | Confirmar a checagem configurada no checkpoint de saída; não requer alteração funcional. |

- Consistência do relatório do Implementador: `Parcialmente confirmada`. O escopo, o fluxo do repositório, a ausência de execução da suíte retirada e a falha de restore foram confirmados. As evidências funcionais pendentes permanecem realmente ausentes; a alegação de verificação com `cr-at-eol` não foi reproduzida como evidência conclusiva nesta atuação.
- Mudanças não autorizadas: `Nenhuma identificada`. O diff está restrito aos quatro artefatos de implementação necessários, ao estado `Implemented` da especificação e ao relatório do Implementador.
- Recorte corretivo: `Não aplicável ao código`. O retorno exige evidência operacional: restore/build canônico funcional, ambiente isolado autorizado e validação funcional dos cenários obrigatórios. Alteração de implementação somente é cabível se essa evidência revelar desvio.
- Checkpoint de saída: `Pending`; este registro integra o próprio commit de checkpoint.
- Próximo gate: Arquiteto/Coordenação para prover evidências pendentes. Não segue ao Validador de Integridade da EKM enquanto o parecer permanecer `Não verificável`.

## 8. Validador de Integridade da EKM

- Responsável: `Pending`.
- Checkpoint de entrada: `Pending`.
- Controles, conclusão, não conformidades, evidências ausentes e checkpoint de
  saída: `Pending`.

## 9. Validação funcional e operacional

- Responsável humano: Marcelo Miranda.
- Ambiente e checkpoint: `Pending`.
- Procedimento requerido: sucesso do reset, device existente sem linhas,
  device inexistente com `404`, repetição idempotente e comprovação de que
  somente `DeviceSettings` do device alvo foi alterada.
- Resultado, evidências, desvios e estado recomendado: `Pending`.

## 10. Integração e encerramento

- Referência de produção: `main`.
- Autorização, commit, PR ou merge de integração: `Pending`.
- Especificação integrada: `Pending`.
- Estado normativo: `Approved`.
- Estado da implementação: `Not Started`.
- Estado da entrega: `Not Ready`.
- Mapa e lacunas reconciliados: `Pending`.
- Operações externas e deploy: nenhum autorizado.
- Estado final da transação: `Open`.
- Critério de encerramento: integração comprovada em `main`, estados
  reconciliados e gates concluídos.

## 11. Pendências, desvios e histórico corretivo

- A primeira TRR resultou em `Needs Clarification` no checkpoint
  `a3cbb556d3388d2987da1e87b46c20c97945ff65`.
- A decisão humana de 25/07/2026 classificou `tests/Api.Tests` como `Retired`
  globalmente. A suíte não deve ser executada, reparada, evoluída, usada como
  evidência ou tratada como bloqueio; seus arquivos permanecem históricos.
- A autoria corretiva incorporou as evidências substitutas e produziu
  `b7238c557578fcab1d5ff13e524a16e87cc3ff47`.
- Esta correção documental, iniciada em
  `b7238c557578fcab1d5ff13e524a16e87cc3ff47`, normalizou a transação, restaurou
  o formulário 0.4 e propagou a decisão global para `AGENTS.md`,
  `docs/rfc/KNOWLEDGE-MAP.md` e `docs/specs/SYSTEM-DOSSIER.md`.
- Checkpoint de saída desta correção: `Pending`; será completado pela
  Coordenação no próximo handoff, sem reescrever o próprio commit.
- A referência de `src/SmartHome-Api.sln` à suíte descontinuada é discrepância
  legada em `EKM-GAP-0003`, não reativa a suíte e não bloqueia a nova TRR.
- A autoridade do schema/view MySQL permanece aberta em `EKM-GAP-0002`.
- Nova Technical Readiness Review integral concluída com `Implementable`.
- A falha de restore no build canônico foi registrada como ocorrência
  operacional de `Tooling`, sem lacuna normativa e sem decisão funcional
  pendente.
- Em 25/07/2026, Marcelo Miranda aprovou explicitamente a atuação do Engenheiro
  Analista e a implementação de `SHD-SETTINGS-RESET-001@0.1` sobre
  `spec/device-settings-reset@8d7b2fdf5e7e00a10cb30b4e6ad4f5ae0dd603e1`.
- As inconsistências documentais identificadas no registro do Analista foram
  aceitas como desvios não bloqueantes deste experimento, sem correção neste
  gate. Sua avaliação permanece destinada ao Validador de Integridade da EKM.

## EKM-CHG-0001 — Fundação EKM por referência externa

**Estado:** Open

**Data:** 24/07/2026

### Objetivo

Adotar a fundação EKM no SmartHome-DeviceApi sem alterar comportamento e sem
copiar as definições compartilhadas da EKM para este repositório.

### Baseline

- Repositório:
  `/Users/marcelocostamiranda/source/IoT/SmartHome/Services/SmartHome-DeviceApi`.
- Referência de origem: `main`.
- Commit de origem: `e396b300c48ddd52190c6bba742bde6e6b6cf96d`.
- Worktree de origem: limpo.
- Branch da mudança: `chore/adopt-ekm`, derivada do commit de origem.
- Código, build, testes e automações preexistentes não fazem parte da mudança.

### Escopo

- criar o bootstrap `AGENTS.md`;
- apontar dinamicamente para a EKM em
  `/Users/marcelocostamiranda/source/EKM-guidelines`;
- criar o mapa das fontes de verdade;
- criar este changelog e a transação da fundação;
- criar um dossiê factual inicial;
- registrar lacunas observadas;
- não criar ainda a especificação de reset de settings;
- não alterar código, testes, dependências, build, CI/CD ou deploy.

### Decisões confirmadas

- a EKM compartilhada será lida diretamente da pasta local indicada;
- não haverá cópia local das diretrizes, método, governança ou protocolo;
- nesta fase, não será validado nem fixado o commit da EKM;
- cada ator deve reler a fonte EKM no início de sua atuação;
- `main` é a referência de produção;
- especificações funcionais nascem em branch exclusiva derivada de `main`;
- `qa` e `homolog` são previstas, mas ainda não obrigatórias.

### Fontes externas consultadas

- `docs/EKM-CONCEPT.md`;
- `docs/EKM-METHOD.md`;
- `docs/GOVERNANCE.md`;
- `docs/experiments/COORDINATED-ACTOR-MODEL.md`;
- `templates/EKM-LEGACY-ADOPTION-INSTRUCTIONS.md`;
- `templates/docs/specs/SYSTEM-DOSSIER.md`.

Todas pertencem ao repositório externo informado no baseline. A consulta é
dinâmica e não preserva integridade por commit nesta fase.

### Critério de prontidão da mudança documental

Esta é uma mudança de governança exclusivamente documental; não autoriza nem
altera implementação funcional.

O critério próprio de prontidão exige:

- ativos mínimos localizáveis;
- afirmações relevantes classificadas como fatos, decisões ou lacunas;
- links e caminhos válidos;
- ausência de alteração funcional;
- integridade textual;
- validações executadas ou explicitamente pendentes;
- autorização humana para criar a branch e o commit.

### Aprovação humana

O arquiteto Marcelo Miranda aprovou em 24/07/2026:

- a adoção documental separada;
- o apontamento local e dinâmico para a EKM;
- a ausência inicial de validação da EKM por commit;
- a criação da branch da fundação;
- a criação do commit documental.

### Estado da entrega

- Referência de produção: `main`.
- Estado: `Not Ready`.
- Motivo: a fundação ainda não foi integrada em `main`.
- Relações normativas criadas: `AGENTS.md` e
  `docs/rfc/KNOWLEDGE-MAP.md`.

### Validações

- inspeção da estrutura, manifests, API, persistência, testes e operação;
- verificação de caminhos e links: aprovada;
- integridade textual: aprovada por `git diff --check`;
- build de `src/Api/Api.csproj`: aprovado, sem erros ou avisos;
- build da solução em execução paralela: interrompido após permanecer sem saída;
- repetição serial do build da API: aprovada;
- testes de `tests/Api.Tests/Api.Tests.csproj`: reprovados na compilação por
  duas ocorrências preexistentes de `CS7036` em
  `tests/Api.Tests/DeviceMetricsTests.cs`, que não fornecem o parâmetro
  `deviceId` exigido pela assinatura atual de `DeviceMetricsController.Save`;
- revisão interna da fundação: concluída;
- auditoria independente: pendente para o gate posterior à implementação do
  experimento.

### Pendências e desvios

- `EKM-GAP-0001` a `EKM-GAP-0005`, registrados no mapa;
- o conjunto mínimo do modelo 1.6 prevê uma cópia local de
  `EKM-GUIDELINES.md`; por decisão experimental, esta adoção usa referência
  externa e registra a diferença explicitamente;
- a especificação de reset de settings será criada somente após esta fundação
  alcançar `main`.

### Operações Git e externas

- branch `chore/adopt-ekm` criada a partir de
  `main@e396b300c48ddd52190c6bba742bde6e6b6cf96d`;
- commit documental autorizado; o SHA resultante será registrado no próximo
  checkpoint, pois este arquivo integra o próprio commit;
- nenhum push, pull request, merge, tag, deploy ou publicação autorizado.

### Encerramento

A transação permanece `Open`. Poderá ser fechada após auditoria e integração da
fundação em `main`, sem alteração funcional.
