# Consulta de configurações do dispositivo

**ID e versão:** `SHD-DEVICE-SETTINGS-QUERY-001@0.2`

**Estado:** Implementação aprovada pelo Arquiteto para integração à `main`.
A evidência operacional dos critérios HTTP/MySQL permanece pendente.

**Relação normativa:** Corrige [`Corrects`] a revisão 0.1, alinhando o
AC-03 à nulabilidade física e esclarecendo o binding vigente no DSQ-04.
O documento estabelece o contrato do GET dedicado. Preserva a leitura geral de dispositivos e o
[contrato de reset](DEVICE-SETTINGS-RESET.md).

## Objetivo e alcance

Disponibilizar configurações operacionais e metadados de apresentação por
meio de `GET /devices/api/v1/devices/{device_id}/settings`, conservando sua
rota interna `/api/v1/devices/{device_id}/settings`. A mudança abrange a
leitura, a composição e a representação nesse endpoint.

O [contrato de engenharia `SHD-ENGINEERING-001@0.1`](../rfc/REPOSITORY-ENGINEERING-CONTRACT.md)
conserva o escopo aprovado para capabilities. Nesta consulta, preservam-se
os precedentes compatíveis de controller, contrato no Core, repositório
Dapper/MySQL, construção parametrizada e propagação de cancelamento.

A especificação do app `AIOTSMARTHOME-DEVICE-PROVISIONING-SETTINGS-001@0.2`
(M-05) origina a necessidade de selecionar padrões de apresentação. Sua
descrição do filtro deve ser reconciliada no app posteriormente. O
contrato da Device API aplica o filtro somente aos padrões.

## Requisitos

- **DSQ-01 — Identidade e ausência.** Resolver `device_id` público para
  `Devices.Id` e usar a chave interna para identificar as personalizações.
  Uma consulta válida para dispositivo inexistente, ou para dispositivo
  existente cuja composição esteja vazia, conserva o HTTP 404 e a
  mensagem atual de ausência de configurações. A presença de padrões no
  banco não produz resposta de sucesso para um dispositivo inexistente.
- **DSQ-02 — Seleção de padrões.** `scopes` é uma lista de valores separados
  por vírgula. Omissão ou valor vazio seleciona `devices`. Uma lista
  informada seleciona os padrões de `Settings` pela coluna `Scopes`,
  inclusive conjuntos além de `devices` e `app`. O seletor funciona nos
  dois formatos de resposta e não integra autorização. Prefixos como
  `ui_` não participam da seleção.
- **DSQ-03 — Composição.** Incluir todas as personalizações do dispositivo,
  inclusive sem padrão correspondente. Incluir também os padrões
  selecionados cujo `Name` não tenha personalização. A precedência é do
  registro personalizado inteiro. Atributos nulos são preservados, sem
  fallback de atributos nem uso de `COALESCE` para herdar dados do padrão.
  Preservar a ordenação por `Name`. A unicidade global de `Settings.Name`
  e a unicidade de `DeviceSettings(DeviceId, Name)` são garantias
  informadas pelo Arquiteto. A consulta não cria regras de resolução de
  colisões ou de precedência entre Scopes.
- **DSQ-04 — Formatos e projeção padrão.** Preservar a interpretação vigente
  de `use_key_value`: `yes` e `true` produzem lista key/value, e as
  demais entradas produzem a representação estruturada. Com `fields`
  ausente ou vazio, preservar a projeção key/value de `name`,
  `description` e `value` e a política vigente de serialização,
  inclusive a omissão de propriedades nulas. Preservar a expansão
  hierárquica e as conversões de valores na resposta estruturada. Manter
  o binding existente de `prefix_auto_format_properties_json` e o
  fallback para a chave persistida `prefix_auto_format_properies_json`
  e para os defaults do formatador. Se a query contiver somente a grafia
  `prefix_auto_format_properies_json`, o parâmetro de prefixos é tratado
  como ausente e aplica-se esse mesmo fallback. Um valor nulo dessa chave persistida
  não fornece prefixos. A mudança de precedência do DSQ-03 é intencional.
- **DSQ-05 — Projeção explícita.** `fields` preenchido contém uma lista
  separada por vírgulas com campos da lista explícita `name`,
  `description`, `value` e `type`. A lista é permitida quando o formato
  resultante é key/value, incluindo `yes` e `true`. Cada objeto deve
  conter exatamente os campos solicitados, com JSON `null` para todo
  valor solicitado que seja nulo. `type` representa `Settings.Type`
  para padrões e é nulo para personalizações. A inclusão explícita de
  nulos é local ao GET e não muda a política global.
- **DSQ-06 — Erros de projeção.** Retornar HTTP 400 com o padrão de erro de
  validação da API e identificação de todos os campos desconhecidos
  presentes em `fields`. Retornar HTTP 400 para `fields` preenchido
  quando o formato resultante for estruturado. Ausência ou valor vazio
  de `fields` é válido em ambos os formatos.
- **DSQ-07 — Construção.** Usar as convenções dos Builders existentes em
  `Data.Repositories`, com parâmetros para a identidade e os valores
  de Scope. Selecionar identificadores SQL apenas de uma lista interna
  explícita. A consulta recupera os dados necessários para composição,
  ordenação e representação solicitada. A estratégia SQL física é
  escolha da Implementação dentro dessas restrições. Não introduzir
  biblioteca ou infraestrutura genérica de construção de consultas.
- **DSQ-08 — Preservação.** Substituir o uso da view somente neste GET.
  Preservar `v_DeviceEffectiveSettings` e o filtro por chave e valor
  da consulta geral de dispositivos. Preservar as operações de escrita
  e restauração, o schema, o conteúdo e as demais utilizações de
  `Settings.Type`, inclusive as políticas de retenção. A retirada da
  view, migrações, classificação de personalizações por Scope, alterações
  de autorização, app, BLE, firmware e inserção de metadados em produção
  ficam fora do recorte.

## Critérios de aceitação

| ID | Requisito | Cenário e resultado observável | Evidência |
|---|---|---|---|
| AC-01 | DSQ-01 | Consultar um ID inexistente com padrões disponíveis e um ID existente sem resultado efetivo. Ambos retornam 404 com a mensagem vigente. Consultar um ID existente com resultado retorna 200. | HTTP com dados controlados |
| AC-02 | DSQ-02, DSQ-03 | Consultar com `scopes` omitido, vazio, `devices`, `app`, `devices,app` e outro conjunto existente. Verificar, nos dois formatos, os padrões correspondentes ao seletor e todas as personalizações do dispositivo. | HTTP e dados MySQL controlados |
| AC-03 | DSQ-03, DSQ-04, DSQ-05 | Consultar personalização sem padrão e personalização com `Value` não nulo e `Description` nula diante de padrão homônimo com descrição preenchida. A primeira está presente e a segunda prevalece integralmente. Com projeção explícita de `description`, retorna `null`, sem fallback. Consultar também um padrão selecionado sem personalização e com `Value` nulo. A resposta key/value padrão omite `value`; a explícita com `fields=value` inclui `value: null`; a estruturada conserva a entrada nula na forma plana ou hierárquica aplicável. A lista mantém a ordenação por nome. | HTTP nos formatos aplicáveis e dados MySQL controlados |
| AC-04 | DSQ-04 | Comparar GET sem `fields` e com `fields=`, usando `yes` e `true`. Verificar as propriedades padrão, omissão de nulos e ausência de `type`, consideradas as mudanças de composição aprovadas. | Comparação HTTP |
| AC-05 | DSQ-04 | Consultar no formato estruturado com e sem prefixos explícitos e com o registro de prefixos ausente ou nulo. Conferir a forma hierárquica, valores planos, conversões e defaults aplicáveis. Usar também apenas a grafia da chave persistida como query e verificar equivalência à ausência do parâmetro reconhecido. Preservar a precedência do DSQ-03. | Comparação HTTP |
| AC-06 | DSQ-05 | Solicitar subconjuntos de campos com `yes` e `true`, incluindo `fields=type`. Conferir que campos solicitados nulos aparecem como JSON `null`, que os demais ficam ausentes e que `type` corresponde à origem do registro. | HTTP e inspeção da configuração de serialização |
| AC-07 | DSQ-06 | Enviar campos desconhecidos misturados com válidos e projeção preenchida em formato estruturado. Conferir 400 e a identificação dos campos desconhecidos quando aplicável. Verificar que projeção omitida ou vazia funciona nos dois formatos. | HTTP |
| AC-08 | DSQ-07 | Inspecionar a consulta do GET, parâmetros, seleção de colunas e propagação do cancelamento. Conferir que dados do consumidor não são usados como identificadores SQL. | Inspeção do delta e build canônico |
| AC-09 | DSQ-08 | Conferir a troca da fonte de leitura no GET, a preservação do segundo consumidor da view e a ausência de mudanças em escrita, reset, schema, retenção, configuração global e demais componentes. | Inspeção do delta e dos caminhos de chamada |

Nenhum artefato de teste integra o recorte. A execução de evidências HTTP e
MySQL depende de autorização operacional própria. O build canônico da futura
implementação é `dotnet build src/Api/Api.csproj`.
