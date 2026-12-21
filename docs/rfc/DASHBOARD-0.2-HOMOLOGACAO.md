# Dashboard 0.2 — Rastreabilidade e homologação manual

**Classe da fonte:** Roteiro operacional

Vinculado à [especificação 0.2](../specs/DASHBOARD-API-EVOLUTION.md).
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
| API-03, DA-11/12, DC-01 | Preservadas qualidade, precedência e reconciliação. | AC-API-04/05, S7, MAN-03/07 |
| DASH-007, config ilegível, DC-04 | Alterada a sinalização pública, preservada validação v1 no reset. | AC-API-10, MAN-04 |
| DASH-008, details limitado, DC-05 | Envelope emendado. Campo de diagnóstico propõe mudar para o topo. | AC-API-11, MAN-05 |
| API-03/P-01, DASH-008, DC-06 | Preparação anterior ao commit incorporada para três escritas. | AC-API-12, MAN-06/07 |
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
| S7 API-03/DC01 | Diferenciar zero, offline e criação incerta | Fornecer zero válido, depois simular offline em ensaio separado. Conferir 0 versus null/offline. Separadamente observar resposta perdida conforme MAN-07 e as três ações de reconciliação. Sem reenvio automático. | — | — | Pendente |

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
| MAN-04 API-DC04 | Fixture MySQL JSON válido mas incompatível com o leitor, fonte válida. Repetir com fonte removida. Preparar outro registro íntegro com erro de fuso ou condição indeterminada. | Comparar detalhe, /data e JSON persistido antes de agir. Confirmar sinal independente só no ilegível. Após confirmar reset, PUT config:null e releitura exibem defaults e mesmas identidade/posição. Com fonte removida, 404 e registro intacto. No caso indeterminado, nenhuma restauração automática. | — | — | Pendente |
| MAN-05 API-DC05 | Rotas de todas as famílias, corpo inválido e snapshots de endpoints não Dashboard | Exercitar 400 forma/validação, 404 pai/widget alheio e fontes, 405/Allow, 415 e 422. Capturar 500/503 quando condição controlável. Conferir mídia, tipo, status, campos, sanitização e 200 parcial. Comparar respostas de sucesso e erro em outro domínio, incluindo Groups. | — | — | Pendente |
| MAN-06 API-DC06 | Snapshot de dois dashboards com padrão e widgets. Três ensaios distintos, PUT dashboard alternando padrão, POST widget e PUT widget modificando config. | Se houver meio autorizado e observável para falhar durante a preparação antes do commit, comparar snapshots após cada operação. Padrão, composição, config e timestamps anteriores intactos, nenhuma inserção persistida. Rejeição de entrada serve como controle, sem provar a fronteira de preparação. Falta meio manual confirmado nos três caminhos. Evidência necessária inclui fase da falha, ausência de commit e snapshots. | — | — | Pendente |
| MAN-07 DC01/DC06 | Criação com possível perda da resposta; incluir item semelhante e ensaio de releitura falha | Se ambiente permitir perda controlada após gravação, confrontar ausência de confirmação no cliente com registro por ID no banco. Sem mecanismo comprovado, registrar fase e efeito como evidência faltante. Releitura mostra candidatos sem atribuir autoria; falha mantém incerteza. Verificar novamente só lê. Nova criação depende de verificação, aviso e ação explícita. | — | — | Pendente |
