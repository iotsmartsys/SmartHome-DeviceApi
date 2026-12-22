# Dashboard — Persistência da aparência na Device API

**ID:** `SHD-DASHBOARD-APPEARANCE-001`

**Versão:** 0.1

**Aprovação normativa:** Aprovada [`Approved`] pelo Arquiteto em 22/12/2026. Snapshot `bc94f17`, parecer Ready `099e11c` e contrato complementar iOS `bc0f267`. A ordem formal autoriza a implementação integral.

**Estado do workflow:** Em andamento [`In Progress`]

**Classe da fonte:** Normativa

**Relação normativa:** Emenda [SHD-DASHBOARD-API-V1-001@0.3](DASHBOARD-API-V1.md), §§6, 7 e 13, para incluir o objeto aninhado `appearance`, sua representação, a retirada de `config.showLastUpdated` do contrato de escrita e resposta e os quatro limiares funcionais do Gauge, com a ordenação não decrescente definida em DA-17. Complementa [SHD-DASHBOARD-API-EVOLUTION-001@0.3](DASHBOARD-API-EVOLUTION.md) quanto a defaults, diagnóstico e campos de Problem Details. As disposições anteriores seguem aplicáveis nos demais casos.

**Coordenação:** [IOS-DASHBOARD-APPEARANCE-001@0.1](https://github.com/marceloc312/iotsmarthome/blob/docs/ios-dashboard-investigation/docs/specs/IOS-DASHBOARD-APPEARANCE.md).

## 1. Escopo e responsabilidade

A aparência integra a definição do widget e é persistida pela Device API em `config.appearance`, no `ConfigJson` existente (DA-01, DA-02). Preservar dados, vínculos e configurações funcionais dos dashboards existentes. Manter rotas, persistência, entidades e fronteiras arquiteturais existentes. Abas e última seleção são preferências locais do iOS. Ownership, MQTT em tempo real, novas tabelas, entidades, frameworks e abstrações ficam fora deste incremento.

## 2. Representação e validação (DA-03 a DA-05, DA-08, DA-09, DA-11)

Usar o mesmo modelo para Gauge, Value Card, State Icon e Status Card. A API aceita todas as propriedades do modelo para qualquer um desses tipos. `appearance` aceita objeto JSON ou `null`. O objeto admite exclusivamente os membros abaixo, todos opcionais na escrita.

| Propriedade | Valores aceitos além de `null` | Padrão efetivo |
|---|---|---|
| `symbol` | String com prefixo literal `sf:` seguido de segmentos alfanuméricos ASCII não vazios separados por pontos. Exemplo `sf:bolt.fill`. | `null` |
| `primaryColor`, `warningColor`, `dangerColor`, `inactiveColor` | Strings RGB `#RRGGBB`, com seis dígitos hexadecimais em maiúsculas ou minúsculas. Cada cor é independente. | `null` |
| `showLastUpdated` | Booleano JSON. | `true` |

O aplicativo resolve o significado visual dos padrões e a disponibilidade do SF Symbol. A API valida a sintaxe, sem catálogo ou consulta de símbolos. Transparência, gradientes e valores por tema ficam fora do modelo. A API fornece `lastUpdatedAt` no formato UTC já contratado, independentemente de `showLastUpdated`. A configuração de aparência não altera os dados nem seus indicadores de qualidade.

No sucesso, retornar os seis membros de `appearance` em `config` nas respostas de POST e PUT de widget, no detalhe do Dashboard e em `/data`, e em `defaultConfig` do catálogo para os quatro tipos. O contrato de configuração ilegível da evolução 0.3 continua sendo a exceção para widgets nessa condição, com marcador e configuração vazia. O tipo planejado `line_chart` conserva seu contrato.

Exemplo de configuração efetiva de Gauge:

```json
{
  "unit": null,
  "min": 0,
  "max": 100,
  "decimals": 2,
  "dangerBelow": 10,
  "warningBelow": 20,
  "warningFrom": 70,
  "dangerFrom": 85,
  "appearance": {
    "symbol": null,
    "primaryColor": "#1689ED",
    "warningColor": "#E68A35",
    "dangerColor": "#D84848",
    "inactiveColor": null,
    "showLastUpdated": true
  }
}
```

## 3. Escrita, persistência e recuperação (DA-06, DA-07, DA-10, DA-12)

Usar `POST /api/v1/dashboards/{dashboardId}/widgets` e `PUT /api/v1/dashboards/{dashboardId}/widgets/{widgetId}`. No POST, omitir ou enviar `config: null` usa os padrões do tipo. No PUT, omitir `config` preserva o valor persistido, sob a revalidação já exigida para mudança de tipo. Enviar `config: null` restaura toda a configuração do tipo efetivo. Enviar um objeto substitui toda a configuração a partir dos padrões do tipo, sem mescla com o valor salvo. Ao compor o objeto, `appearance` ausente ou nula usa todos os padrões visuais. Em `appearance` objeto, cada membro omitido ou nulo usa seu padrão individual, sem mesclar com a aparência salva.

Validar o conjunto efetivo antes de persistir. Tipos, formatos e propriedades inválidos de aparência retornam `400 INVALID_WIDGET_CONFIG` pelo contrato Problem Details existente. Usar `field: "config.appearance"` para valor que não seja objeto ou nulo e para membro desconhecido. Usar o caminho completo, como `config.appearance.primaryColor`, para membro conhecido inválido. Uma falha de validação preserva o widget e a configuração anteriores. Manter a unidade atômica de escrita e a preparação da resposta já contratadas.

Em `ConfigJson` e `DefaultConfigJson` legados, tolerar e ignorar `showLastUpdated` na raiz de `config`. Sua presença isolada não causa `configUnreadable`. A chave legada não aparece no novo contrato de resposta e segue a rejeição de propriedade não permitida nas escritas novas. Configuração armazenada inválida por outro motivo segue o diagnóstico e as opções de recuperação da evolução 0.3, inclusive a troca atômica de fonte com reset quando aplicável. Ler configuração legada sem `appearance` aplica os padrões no retorno, sem reescrever o registro apenas pela leitura.

O iOS compõe a substituição completa quando precisa preservar uma parte da configuração, inclusive a aparência na troca de tipo. Publicar a Device API antes do iOS. O Arquiteto aceita o risco de clientes antigos enviarem a chave descontinuada ou substituírem a configuração sem aparência. Vale a semântica de substituição existente, sem mecanismo adicional de compatibilidade de escrita.

## 4. Limiares funcionais do Gauge (DA-17)

`config.dangerBelow` e `config.warningBelow` complementam `config.warningFrom` e `config.dangerFrom`. Os quatro campos pertencem somente ao Gauge, fora de `appearance`. Cada campo é opcional e aceita um número JSON finito ou `null`, com padrão `null`. Preservar as regras de escala existentes, inclusive `min < max`. Cada limiar informado deve estar dentro de `[min, max]`, com extremos inclusivos. Aplicar a sequência não decrescente abaixo aos limiares presentes, ignorando posições nulas. A igualdade entre limiares é válida.

```text
min ≤ dangerBelow ≤ warningBelow ≤ warningFrom ≤ dangerFrom ≤ max
```

Para a apresentação, os limites inferiores usam `valor < limiar`, os superiores usam `valor >= limiar` e perigo tem precedência sobre atenção. Regiões de largura zero não têm representação gráfica própria. A condição operacional exibida pelo Gauge é independente da qualidade da leitura e do valor medido. A API preserva seus contratos de dados e status e fornece os limiares ao cliente.

Persistir os quatro campos no `ConfigJson` existente e retorná-los, inclusive quando nulos, nas respostas de escrita, detalhe, `/data` e `defaultConfig` do Gauge. Aplicar a semântica da seção 3, inclusive a exceção de configuração ilegível. Um objeto de substituição compõe os limiares a partir dos padrões e `config: null` restaura todos a `null`. Aplicar `400 INVALID_WIDGET_CONFIG` via Problem Details a tipos, valores fora da escala ou ordenações inválidas, apontando o campo de limiar correspondente. Para ordem inválida, o campo deve identificar um dos limiares em conflito.

Preservar os valores dos Gauges existentes na leitura, emitindo `null` para os novos campos ausentes, sem regravar por efeito da leitura. Aplicar a mesma validação a configurações novas e existentes. Preservar integralmente os fluxos de manutenção e recuperação da evolução 0.3 para configuração legível, inclusive PUT vazio sem alteração e troca para fonte compatível com `config` omitido. Um par superior igual pode ser mantido nesses fluxos e reenviado em um objeto de substituição para edição visual. Nenhuma migração, mudança de schema ou rota adicional integra o recorte.

## 5. Aceite e homologação manual

| ID | Ação | Resultado observável |
|---|---|---|
| AP-API-01 | Criar e editar os quatro tipos com valores distintos, consultar detalhe, `/data` e catálogo e reabrir em outro cliente atualizado. | Escrita e leituras do widget retornam a mesma aparência efetiva. O catálogo informa os padrões. Cores independentes, hexadecimal em ambas as caixas e propriedades válidas mesmo fora da aplicabilidade visual são aceitos. |
| AP-API-02 | Sobre widget personalizado, omitir `config`, enviar um objeto parcial, enviar objeto com `appearance: null`, enviar membros nulos e enviar `config: null`. Comparar as releituras. | Omissão preserva tudo. Objeto substitui a partir dos padrões. Aparência nula restaura só o grupo visual no objeto enviado. Membro nulo usa seu padrão. `config: null` restaura toda a configuração. |
| AP-API-03 | Consultar widget e catálogo legados, incluindo configuração funcional e chave antiga, e fazer uma escrita nova com a chave antiga. | Leitura mantém dados funcionais e retorna os padrões de aparência sem sinalizar ilegibilidade pela chave antiga. Escrita nova rejeitada sem mutação. |
| AP-API-04 | Enviar aparência com tipo incorreto, membro desconhecido, cor inválida, símbolo inválido e valor não booleano; reler após cada falha. Exercitar o fluxo existente de configuração armazenada ilegível em ambiente autorizado. | Problem Details aponta o campo contratado e o estado persistido permanece íntegro. Ilegibilidade real continua diagnosticada, com reset explícito conforme a evolução 0.3. |
| AP-API-05 | Escrever e reler Gauges com apenas inferiores, apenas superiores, ambos os grupos, todos nulos e campos intercalados ausentes. Comparar detalhe, `/data`, resposta de escrita e catálogo. | Os campos efetivos são coerentes nas representações. O catálogo informa os quatro padrões nulos. Limiares iguais a `min` ou `max` são aceitos quando a ordem entre os limiares é válida. |
| AP-API-06 | Enviar limiar de tipo inválido, fora da escala, par invertido e par fora de ordem separado por um ou mais nulos. Reler após cada tentativa. | Problem Details identifica um campo pertinente e a configuração anterior permanece persistida. |
| AP-API-07 | Reler Gauges legados com limites superiores, incluindo par igual, e sem limites. Exercitar PUT omitindo `config` em configuração válida e comparar objeto substituto e restauração com `config: null`. | A leitura preserva os valores legados e preenche novos campos com `null`. Omissão preserva a configuração válida, substituição usa os padrões para ausências e restauração torna os quatro limiares nulos. |
| AP-API-08 | Criar e reler um Gauge com o par inferior igual a 20 e o par superior igual a 70. Em seguida, alterar só a aparência enviando a configuração funcional completa. | As duas escritas são aceitas e as releituras preservam os quatro valores. Só a aparência muda na segunda escrita. |
| AP-API-09 | Em Gauge legível com par superior igual, enviar PUT vazio. Remover a fonte no cenário de homologação e trocar para fonte compatível enviando apenas `capabilityId`. | PUT vazio é bem-sucedido sem alteração. A troca recupera o vínculo, mantém `configUnreadable: false` e preserva a configuração funcional e a aparência na releitura. |

A homologação integrada cabe ao Arquiteto em ambiente autorizado, com requisições HTTP, releituras e observação no iOS. Registrar os resultados por cenário. Cenário sem observação permanece sem evidência. Nenhum artefato de teste integra o recorte.

## 6. Regime de engenharia (DA-13)

Aplicar [SHD-ENGINEERING-001@0.1](../rfc/REPOSITORY-ENGINEERING-CONTRACT.md) dentro do seu alcance aprovado. A [extensão experimental](../rfc/EKM-CHANGELOG.md#ekom-chg-0011--persistência-da-aparência-dos-widgets-do-dashboard) cobre este incremento nos dois repositórios. A análise de implementabilidade, a revisão de engenharia e a homologação manual pelo Arquiteto continuam aplicáveis.
