# Atualização da análise de impacto de Device Settings Query

**Classe da fonte:** Relatório

**Papel:** Autor da Especificação

**Especificação:** [SHD-DEVICE-SETTINGS-QUERY-001@0.1](../../../specs/DEVICE-SETTINGS-QUERY.md)

**Revisão confrontada:** `c2eec05c360f6ff3324960c7b4dcef6bb0e4310f`

**Estado:** Entregue

A [investigação anterior](2026-12-27T022326Z-as-is-e-impacto.md)
preserva a descrição do AS IS e as evidências disponíveis naquele momento.

## Disposição das pendências

- **Unicidade.** O Arquiteto informou que substituiu `IX_Settings_Name`
  pelo índice global exclusivo `UQ_Settings_Name` e confirmou por
  `SHOW INDEX FROM Settings` os campos `Column_name=Name`,
  `Non_unique=0` e `Index_type=BTREE`. Também informou a restrição
  composta `UQ_DeviceId_SettingsName` sobre `DeviceId, Name`. Essas
  garantias passam a ser premissas da consulta. Esta atuação não verificou
  independentemente o banco. O formato estruturado segue o formatador
  existente, sem introduzir arbitragem entre Scopes.
- **Representação.** A D-02 mantém a decisão de formato do controller.
  `true` e `yes` viabilizam projeção explícita. A D-03 mantém a omissão
  legada de nulos na projeção padrão e exige nulidade explícita apenas nos
  campos solicitados. O impacto de serialização fica restrito ao GET.
- **View.** A ordem preserva a view em razão do uso identificado em
  `DeviceQuery.ClauseDeviceSettings`. O GET dedicado muda sua fonte,
  enquanto a consulta geral e as etapas de evolução do schema ficam
  fora do recorte. A lacuna `EKM-GAP-0002` continua aberta e deixa de
  condicionar a retirada da view nesta entrega, pois essa retirada
  foi excluída do escopo.
- **App.** A definição de Scope de M-05 na especificação 0.2 deve
  explicitar que a filtragem atinge apenas `Settings`. Personalizações
  sempre participam da consulta. A decisão da API prevalece, e o app
  permanece intocado nesta atuação.

## Impacto consolidado

O controller e o contrato de leitura precisam transportar os seletores e
representar campos selecionados e nulos. O repositório usa o padrão de
Builders Dapper para combinar dados de `Devices`, `DeviceSettings` e
`Settings`. A mesma associação pela chave interna sustenta a resposta
vazia para dispositivo inexistente e evita disponibilizar padrões sem
dispositivo. O suporte à projeção explícita pode ser isolado da
serialização global e do contrato de escrita, sem novo componente
compartilhado.

A investigação não localizou a definição completa da view ou dos eventos
de retenção. A confirmação de compatibilidade no ambiente, inclusive de
collations e comportamento real da leitura legada, pertence às evidências
de validação da implementação. A preservação da view e dos eventos evita
depender de sua alteração. Não houve execução HTTP, MySQL, build ou testes
nesta atividade documental.
