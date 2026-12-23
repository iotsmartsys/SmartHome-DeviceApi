# Dashboard — Estilo do Gauge e ordem dos widgets na Device API

**ID:** `SHD-DASHBOARD-STYLE-ORDER-001`

**Versão:** 0.2

**Estado do workflow:** Rascunho [`Draft`]

**Classe da fonte:** Normativa

**Aprovação normativa:** Pendente. As referências DA-01 a DA-11 identificam as decisões da ordem de consolidação. As decisões DA-12 a DA-15 foram aprovadas nas ordens de revisão documental. Esta versão sucede a 0.1 da mesma especificação.

**Investigação:** [Estilo e ordenação em adc8a67](../reports/DASHBOARD-API-V1/investigation/2026-12-23T031650Z-dashboard-estilo-e-ordenacao.md).

**Coordenação:** [IOS-DASHBOARD-STYLE-ORDER-001@0.2](https://github.com/marceloc312/iotsmarthome/blob/docs/ios-dashboard-investigation/docs/specs/IOS-DASHBOARD-STYLE-AND-ORDER.md).

## 1. Autoridade e escopo

| Relação | Contrato | Alcance |
|---|---|---|
| Amends | [SHD-DASHBOARD-APPEARANCE-001@0.1](DASHBOARD-WIDGET-APPEARANCE.md), §§2–3 | Acrescenta o sétimo membro ao modelo fechado de aparência e à representação efetiva. Substituição, restauração, recuperação e limiares continuam regidos por aquele contrato. |
| Amends | [SHD-DASHBOARD-API-V1-001@0.3](DASHBOARD-API-V1.md), §§4–7 | Altera o default de ordem do POST de widget quando a chave é omitida. Mantém a ordenação de leitura por `(displayOrder, id)`, empates e escritas individuais explícitas. |
| New | PUT de ordem da coleção | Acrescenta uma escrita atômica com resposta própria e um tipo ao mapa Problem Details. |
| Preservação | [SHD-DASHBOARD-API-EVOLUTION-001@0.3](DASHBOARD-API-EVOLUTION.md), DC-01, DC-04, DC-05 e DA-12 | Aplicar garantias de escrita, diagnóstico e projeção vigentes também ao novo comportamento, conforme a operação. |

O incremento usa as rotas e condições de acesso do Dashboard v1, o `ConfigJson`, o `DisplayOrder` e a unidade transacional já existentes. Mudanças de schema, ownership, bibliotecas e mecanismos de concorrência ficam fora do recorte.

## 2. Estilo persistido (DA-01 e DA-02)

**API-S01.** Nos corpos JSON de POST e PUT individuais de widget, o objeto comum `config.appearance` dos quatro tipos ativos passa a aceitar o membro opcional `style`, com os literais case-sensitive `"arc"`, `"bar"` ou `null`. A ausência e `null` resolvem para `"arc"` ao aplicar padrões. Qualquer outro valor ou tipo retorna HTTP 400 `INVALID_WIDGET_CONFIG`, com `field: "config.appearance.style"`. Aplicam-se o tipo e a mídia de DC-05. O iOS oferece e aplica a opção somente no Gauge. A configuração completa transporta o estilo na troca de tipo.

**API-S02.** A resposta de POST (201), PUT (200), detalhe e `/data` (200) traz `config.appearance.style` efetivo como string nos widgets legíveis. O catálogo (200) traz `defaultConfig.appearance.style` efetivo para os quatro tipos ativos. Um registro legado sem a chave resolve para arco na leitura, sem regravação por efeito da consulta. Valor inválido em JSON armazenado segue o diagnóstico vigente de configuração ilegível. Preservar a exceção de representação para configuração ilegível, a semântica do catálogo e o contrato de `line_chart`.

**API-S03.** No PUT, omitir `config` conserva a configuração persistida sob as regras vigentes de revalidação. Enviar um objeto substitui a configuração a partir dos padrões. Omitir `appearance` ou enviar `appearance: null` nesse objeto restaura o grupo visual. Omitir `style` ou enviar `style: null` em um objeto de aparência aplica arco. `config: null` restaura integralmente o tipo efetivo. Preservar o fluxo de recuperação de fonte removida com configuração legível e o fluxo explícito de recuperação de configuração ilegível.

Publicar a API antes do iOS em substituição direta. O Arquiteto aceitou a possível sobrescrita de estilo por clientes antigos em substituições e a possível sinalização de configuração ilegível por uma API antiga após rollback. A API é a fonte de verdade. O estado experimental em memória do iOS será descartado, sem migração ou mecanismo temporário de compatibilidade.

## 3. Ordem da coleção (DA-03, DA-04 e DA-06 a DA-08)

**API-O01.** `PUT /api/v1/dashboards/{dashboardId}/widgets/order` recebe `Content-Type: application/json` e rejeita parâmetros de consulta. O ID de rota é inteiro positivo Int64. O corpo obrigatório é um objeto JSON com uma única propriedade `widgetIds`, obrigatória, em camelCase. Seu valor é um array de inteiros JSON positivos Int64 sem repetição. Rejeitar corpo ausente, objeto malformado, chaves desconhecidas ou repetidas, array omitido ou nulo, itens nulos, strings, números fracionários e valores fora do domínio.

```json
{"widgetIds":[5,2,8,1,3]}
```

**API-O02.** Validar a estrutura e os identificadores primeiro. Sob a trava transacional vigente, verificar a existência do Dashboard e então comparar o conjunto enviado com todos os IDs de widgets persistidos sob o pai. O conjunto deve corresponder integralmente. O array vazio corresponde apenas a um Dashboard existente sem widgets. Inclusão de ID desconhecido ou de outro Dashboard, omissão ou alteração concorrente que deixe os conjuntos diferentes recebe o mesmo conflito, sem revelar a pertença de IDs individuais.

**API-O03.** Sob a mesma trava e na mesma transação, gravar as posições consecutivas a partir de zero na sequência enviada. Atualizar `UpdatedAt` somente onde `DisplayOrder` mudar. Preservar todos os demais campos, o timestamp do Dashboard e os timestamps dos widgets com a posição inalterada. Widgets com fonte removida ou configuração ilegível participam normalmente e preservam seus demais dados. Toda rejeição mantém a ordem anterior integralmente. Se a sequência já coincidir mas os ranks tiverem lacunas ou empates, normalizar os ranks. Repetir uma sequência já normalizada mantém todo o estado persistido. Com a mesma composição, prevalece a última ordenação efetivada, sem precondição ou revisão.

**API-O04.** Retornar HTTP 200 `application/json` com `items` na sequência efetivada, contendo apenas `id` (Int64 positivo) e `displayOrder` (Int32 não negativo). Para Dashboard vazio, retornar `{"items":[]}`. Preparar a representação e a resposta antes do commit conforme DC-01 e DA-12 da evolução. Preservar cancelamento, diagnóstico de fase, rollback e resultado incerto conforme esse contrato. Perda de resposta, 500 ou 503 isolado não confirma o efeito da escrita.

```json
{"items":[{"id":5,"displayOrder":0},{"id":2,"displayOrder":1},{"id":8,"displayOrder":2},{"id":1,"displayOrder":3},{"id":3,"displayOrder":4}]}
```

**API-O05.** Erros usam `application/problem+json` e a representação DC-05, com `type`, `title`, `status` e `code`. Aplicam-se as regras vigentes para `detail`, `traceId`, `field` e omissão de `instance`. Os sufixos da tabela integram a URI absoluta com base `https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/`.

| Condição | HTTP | code | Sufixo de type | field |
|---|---|---|---|---|
| Estrutura ou identificadores inválidos, incluindo duplicados | 400 | `INVALID_REQUEST` | `invalid-request/` | Campo público seguro se conhecido, como `widgetIds` |
| Dashboard inexistente após validação do pedido | 404 | `DASHBOARD_NOT_FOUND` | `dashboard-not-found/` | Omitido |
| Composição divergente sob a trava | 409 | `WIDGET_ORDER_CONFLICT` | `widget-order-conflict/` | Omitido |
| Método não admitido, com cabeçalho `Allow` | 405 | `METHOD_NOT_ALLOWED` | `method-not-allowed/` | Omitido |
| Mídia não admitida | 415 | `UNSUPPORTED_MEDIA_TYPE` | `unsupported-media-type/` | Omitido |
| Falha inesperada | 500 | `INTERNAL_ERROR` | `internal-error/` | Omitido |
| Indisponibilidade ou timeout classificado | 503 | `DATA_SOURCE_UNAVAILABLE` | `data-source-unavailable/` | Omitido |

```json
{"type":"https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/widget-order-conflict/","title":"A lista não corresponde aos widgets do Dashboard","status":409,"code":"WIDGET_ORDER_CONFLICT"}
```

## 4. Criação sem ordem explícita e normalização (DA-05, DA-12 e DA-14)

**API-C01.** Em `POST /api/v1/dashboards/{dashboardId}/widgets`, quando `displayOrder` estiver ausente, calcular o valor sob a trava de escrita vigente, na transação da inclusão. Usar 0 se o Dashboard estiver vazio ou o maior `DisplayOrder` atual mais 1, até 2147483647. Se o maior já estiver nesse teto, impedir a inclusão automática sem overflow, empate ou renumeração. Preservar a semântica explícita vigente de `displayOrder`, incluindo `null` como 0, inteiros de 0 a 2147483647 e empates. A resposta 201 e o `Location` mantêm o contrato v1 e a representação do widget informa o valor efetivado. O PUT individual preserva suas regras de omissão e de valor explícito.

**API-C02.** Se o POST omitir `displayOrder` e o maior valor persistido sob a trava já for 2147483647, retornar HTTP 409 Conflict com `application/problem+json`. Usar o código `DISPLAY_ORDER_LIMIT_REACHED` e o tipo abaixo, omitindo `field`. Aplicar as demais regras de DC-05. A rejeição mantém integralmente o estado persistido, sem criar o widget ou renumerar a coleção. Edição, exclusão, ordenação e criação com posição explícita continuam disponíveis conforme seus contratos.

```json
{"type":"https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/display-order-limit-reached/","title":"Limite da ordenação automática atingido","status":409,"code":"DISPLAY_ORDER_LIMIT_REACHED"}
```

**API-C03.** Para recuperar o limite, o iOS pode enviar ao PUT de ordem a sequência confirmada completa, mesmo que ela permaneça idêntica e contenha somente um widget. API-O01 a API-O05 continuam a reger o mesmo pedido, sem parâmetro ou representação adicional. A normalização aplica ranks consecutivos e preserva a sequência visual. O conjunto e os ranks efetivos continuam sujeitos à validação sob a trava. As regras de releitura durante a edição e de admissibilidade enquanto houver resultado incerto são governadas pelo contrato iOS complementar (DA-13 e DA-15).

## 5. Aceite e homologação manual

Usar uma instalação de homologação com dados sintéticos e dois clientes, mediante autorização operacional. Capturar status, mídia, corpos e estados antes e depois, inclusive timestamps e propriedades persistidas quando a projeção HTTP não os expuser. Cenário sem execução fica sem evidência. Nenhum artefato de teste integra o recorte.

| ID e requisito | Ação | Resultado observável |
|---|---|---|
| API-H01 · S01–S02 | Escrever arco e barra nos quatro tipos. Consultar respostas de escrita, detalhe, `/data`, catálogo, registro legado e `line_chart`. Enviar `"BAR"`, booleano, número e string desconhecida. | Projeções legíveis retornam o estilo efetivo. Legado usa arco sem regravação. Catálogo mantém seus defaults e `line_chart` mantém seu contrato. Valores inválidos produzem o Problem Details do campo sem mutação. |
| API-H02 · S03 | Trocar Gauge → outro tipo → Gauge carregando a aparência, omitir `config`, substituir por objeto parcial, restaurar o membro, o grupo e a configuração integral. Exercitar fonte removida com configuração legível e recuperação explícita da ilegível. | Estilo acompanha a configuração legível e os resets seguem seus respectivos alcances. A troca de fonte preserva a configuração legível e a ilegível segue seu diagnóstico. |
| API-H03 · O01–O05 | Ordenar coleção com empates, lacunas, fonte removida e configuração ilegível. Comparar detalhe, `/data` e estado persistido. Repetir a mesma ordem e ordenar Dashboard vazio com `[]`. | Resposta 200 canônica. Só ranks alterados e seus timestamps mudam. Repetição normalizada e coleção vazia preservam timestamps. |
| API-H04 · O01–O05 | Combinar pai ausente com corpo inválido e depois válido. Enviar array nulo, omissão, elemento inválido, duplicata, ID omitido, inexistente, de outro pai e `[]` sobre coleção não vazia. Exercitar mídia e método inválidos. | Estrutura ou IDs inválidos dão 400 antes da consulta de existência. Pai ausente com pedido válido dá 404. Divergências dão 409 uniforme. Mídia e método seguem DC-05. Rejeições preservam a ordem. |
| API-H05 · O02–O04 | Enviar duas permutações do mesmo conjunto de clientes distintos, controlando a sequência de efetivação. Depois criar ou excluir um membro antes da validação de outra permutação. Induzir falha de preparação pré-commit e, em outro ensaio, perda da resposta. | Última permutação efetivada vence. Mudança de composição anterior à validação rejeita o lote inteiro. Falha pré-commit preserva o estado anterior. Perda de resposta exige observar o estado persistido. |
| API-H06 · C01 | Criar com ordem omitida em coleção vazia e em coleção com lacunas. Cruzar o POST com outra escrita serializada pela trava. Exercitar ordem explícita e nula. | Primeiro rank 0, demais máximo mais um na coleção sob a trava. Ordem explícita mantém suas regras. |
| API-H07 · C02–C03 | Preparar uma coleção com rank máximo 2147483647 e enviar POST com `displayOrder` omitido. Comparar a coleção e os timestamps antes e depois. Exercitar criação explícita, edição, exclusão e ordenação em ensaios sobre a coleção no teto. Em ensaios com um único widget e com vários widgets, normalizar enviando a sequência confirmada idêntica e repetir explicitamente o POST sem posição. | O primeiro POST retorna 409 com a mídia, o tipo e o código de API-C02, sem `field`. Nenhum widget é criado ou renumerado e o estado persistido permanece igual. As demais operações seguem seus contratos. A normalização preserva a sequência, com rank zero para o único widget. Após liberar posições, o novo POST retorna 201 com o próximo rank. |
| API-H08 · S02 | Ler um registro de homologação com estilo inválido no JSON armazenado, em detalhe e em `/data`. | O widget segue a representação e o diagnóstico de configuração ilegível vigentes. A leitura preserva o registro. |
| API-H09 · O01, O02 e O05 | Enviar query na rota de ordem. Exercitar IDs zero, negativos, Int64 máximo e acima do máximo no caminho e no array. Enviar DELETE para `/widgets/order` e para outro ID textual em rota individual. | Query e IDs fora do domínio dão 400. O Int64 máximo é sintaticamente válido e segue a verificação de existência ou composição. DELETE da rota literal dá 405 com `Allow`. Outro ID textual na rota individual dá 400. |
| API-H10 · O03–O05 | Em ambiente autorizado, induzir falha classificada de persistência e cancelamento antes do commit. Observar também perda de confirmação ou entrega após início do commit. | A falha classificada segue o Problem Details 503 quando houver resposta. Observar fase e rollback segundo a evolução. Em resultado incerto, somente a releitura permite observar o efeito persistido. |

## 6. Regime experimental (DA-11)

O [registro da decisão](../rfc/EKM-CHANGELOG.md#ekm-chg-0012--estilo-do-gauge-e-ordenação-dos-widgets) estende a revogação experimental de Repository Readiness a este incremento nos dois repositórios até conclusão, cancelamento ou nova decisão do Arquiteto. A extensão cobre as condições derivadas de entrada, inclusive nova qualificação ou extensão de contrato de engenharia. [SHD-ENGINEERING-001@0.1](../rfc/REPOSITORY-ENGINEERING-CONTRACT.md) segue aplicável no seu alcance aprovado, assim como os demais mecanismos EKOM, a análise de implementabilidade, a revisão e a homologação pelo Arquiteto. Esta ordem cobre consolidação documental.
