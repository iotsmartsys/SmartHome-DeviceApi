# EKM — Mapa das Fontes de Verdade

**Tipo:** Normativo

**Status:** Active

**Última auditoria:** 02/09/2026

## 1. Governança

| Área | Fonte | Tipo | Estado |
|---|---|---|---|
| Contrato de engenharia (recorte capabilities) | [SHD-ENGINEERING-001@0.1](REPOSITORY-ENGINEERING-CONTRACT.md) | Normativo | Approved 0.1; escopo capabilities |
| Engineering Model | [EKOM 6.0](https://github.com/iotsmartsys/EKOM-guidelines/blob/712864c25af55940d38c459125218bc4dc055911/docs/EKOM-METHOD.md) | Referência externa | Revisão adotada em [EKM-CHG-0014](EKM-CHANGELOG.md#ekm-chg-0014--adoção-da-ekom-60) |
| Configuração por arquivo na Devices API | [SHD-DOCKER-SECRETS-001@0.1](../specs/DOCKER-SWARM-SECRETS.md) | Normativo | Approved / Done 0.1; integração em main autorizada pelo Arquiteto |
| Bootstrap dos agentes | `AGENTS.md` | Normativo | Active |
| Política de build e validação | `AGENTS.md` + especificação aplicável | Normativo | Active |
| Conceito EKM | [Fonte](https://github.com/iotsmartsys/EKOM-guidelines/blob/712864c25af55940d38c459125218bc4dc055911/docs/EKM-CONCEPT.md) | Referência externa | EKOM 6.0 |
| Governança EKM | [Fonte](https://github.com/iotsmartsys/EKOM-guidelines/blob/712864c25af55940d38c459125218bc4dc055911/docs/GOVERNANCE.md) | Referência externa | EKOM 6.0 |
| Coordenação por atores | [Fonte](https://github.com/iotsmartsys/EKOM-guidelines/blob/712864c25af55940d38c459125218bc4dc055911/docs/experiments/COORDINATED-ACTOR-MODEL.md) | Protocolo experimental externo | Referência histórica experimental |
| Mapa de conhecimento | `docs/rfc/KNOWLEDGE-MAP.md` | Normativo | Active |
| Histórico e transações | `docs/rfc/EKM-CHANGELOG.md` | Operacional | Active |
| Visão do sistema | `docs/specs/SYSTEM-DOSSIER.md` | Informativo | Draft |

## 2. Índice de domínios e autoridade

### 2.1 Referência de produção

**Decisão confirmada pelo arquiteto:** a branch `main` é a referência de
produção do projeto.

As branches `qa` e `homolog` permanecem previstas para adoção futura. Não são
gates obrigatórios enquanto seu processo não estiver especificado e aprovado.

### 2.2 Domínios

| Domínio | Fonte normativa | Implementação principal | Evidência atual | Cobertura |
|---|---|---|---|---|
| Devices | `EKM-GAP-0001` | `src/Api/Controllers/DeviceController.cs`, `src/Core/Entities/Device.cs`, `src/Data.Repositories/Repositories/DeviceRepository.cs` | Código e build | Inventoried |
| Estado composto de ar-condicionado | [SHD-AIR-CONDITIONER-STATE-001@0.2](../specs/AIR-CONDITIONER-STATE.md) | AirConditionerState, CapabilityController, CapabilityRepository e inclusão em DeviceRepository | [Implementação/build para revisão](../reports/AIR-CONDITIONER-STATE/implementation/2026-09-24T021132Z-0.2-c8ed4cde-b583-477a-86d4-5f8cda26cb1e-implementation.md); HTTP/MySQL não executados | In Progress |
| Capabilities e histórico | `EKM-GAP-0001` | `src/Api/Controllers/CapabilityController.cs`, `src/Api/Controllers/CapabilityHistoryController.cs`, `src/Core/Services/AddCapabilityService.cs`, repositórios relacionados | Código e build | Inventoried |
| Settings globais e de device | `SHD-SETTINGS-RESET-001@0.1` + `EKM-GAP-0001` | `src/Api/Controllers/SettingsController.cs`, `src/Api/Controllers/DeviceSettingsController.cs`, `src/Data.Repositories/Repositories/SettingsRepository.cs`, `src/Data.Repositories/Repositories/DeviceSettingsRepository.cs` | Código, inspeção das queries e especificação de reset de settings específicos | Mapped |
| Consulta efetiva de Device Settings | [SHD-DEVICE-SETTINGS-QUERY-001@0.2](../specs/DEVICE-SETTINGS-QUERY.md) | GET dedicado, contrato de leitura e repositório Dapper | EKM-CHG-0015 | Implementação 0.2 aprovada para integração |
| Properties | `EKM-GAP-0001` | `src/Api/Controllers/PropertiesController.cs`, `src/Data.Repositories/Repositories/PropertyRepository.cs` | Código e build | Inventoried |
| Groups | `SHD-GROUPS-MAINTENANCE-SUPPORT-001@0.1`, `EKM-GAP-0001`, `EKM-GAP-0002` | `src/Api/Controllers/GroupController.cs`, modelos HTTP de Groups, `src/Core/Entities/Group.cs`, `src/Data.Repositories/Repositories/GroupRepository.cs` e queries relacionadas | Especificação v0.1 concluída; implementação, build Release e validação aceita pelo Arquiteto | Mapped |
| Métricas de device | `EKM-GAP-0001` | `src/Api/Controllers/DeviceMetricsController.cs`, `src/Data.Repositories/Repositories/DeviceMetricsRepository.cs` | Código, schema MySQL parcial e build da API; `tests/Api.Tests` é registro histórico `Retired`, não evidência | Mapped |
| Capability Types por id | `SHD-CAPABILITY-TYPE-ID-001@0.2` + `EKM-GAP-0001` | `src/Api/Controllers/CapabilityTypeController.cs`, modelo HTTP, contrato do Core e repositório/queries correspondentes | Versão 0.2 Done; build aprovado, validação e testes aceitos pelo Arquiteto | Mapped |
| Dashboard API v1 | [SHD-DASHBOARD-API-V1-001@0.3](../specs/DASHBOARD-API-V1.md) | Dashboard controllers/models, IDashboardService/Resolvers, entidades e queries Dapper | Ready; entrega anterior rejeitada; [reimplementação e build](../reports/DASHBOARD-API-V1/implementation/2026-09-05T233757Z-0.3-c7fc139b-4018-4bea-b6d3-6b35860a446a-reimplementation.md) para Revisão, aceite operacional pendente | In Progress |
| Estilo do Gauge e ordem dos widgets | [SHD-DASHBOARD-STYLE-ORDER-001@0.2](../specs/DASHBOARD-WIDGET-STYLE-AND-ORDER.md) | `DashboardWidgetController`, aparência comum e `DashboardRepository` | EKM-CHG-0012. Código e build entregues para revisão. Homologação manual pendente | Approved / In Progress 0.2 |
| Evolução da Dashboard API | [SHD-DASHBOARD-API-EVOLUTION-001@0.4](../specs/DASHBOARD-API-EVOLUTION.md), EKM-CHG-0010 | Manutenção básica, diagnóstico configUnreadable e recuperação atômica, mapa Problem Details e preparação pré-commit. DC-01.1 rege a criação sem confirmação. API-DC03.1 preserva leituras de widgets offline em `/data`. [Homologação](DASHBOARD-0.2-HOMOLOGACAO.md) e [planejamento](DASHBOARD-EVOLUTION-PLANNING.md) | Device API 0.4 implementada sob exceção experimental histórica de EKM-CHG-0010. Revisão e homologação pendentes | Approved / In Progress 0.4 |
| Aparência persistida dos widgets | [SHD-DASHBOARD-APPEARANCE-001@0.1](../specs/DASHBOARD-WIDGET-APPEARANCE.md), EKM-CHG-0011 | Aparência compartilhada e limiares do Gauge em `config`, persistidos no `ConfigJson` existente | Device API disponível para revisão. Homologação manual pelo Arquiteto pendente | Approved / In Progress 0.1 |
| Configuração por arquivo da connection string | [SHD-DOCKER-SECRETS-001@0.1](../specs/DOCKER-SWARM-SECRETS.md) | Bootstrap de `src/Api/Program.cs`, provider KeyPerFile e testes sintéticos específicos | [Builds e validação final](../reports/DOCKER-SWARM-SECRETS/implementation/2026-11-28T033921Z-0.1-1bf5a80e-5377-4d87-b3ca-894456a1df06-final-validation.md); 23/23 testes aprovados | Approved / Done; integração em main autorizada pelo Arquiteto |
| Suíte HTTP Dashboard | [SHD-DASHBOARD-API-INTEGRATION-TESTS-001@0.1](../specs/DASHBOARD-API-INTEGRATION-TESTS.md) | [tests/Api.IntegrationTests](../../tests/Api.IntegrationTests/README.md), `Makefile` (run-test/clear-test), run/cleanup e manifesto | [Build aprovado](../reports/DASHBOARD-API-INTEGRATION-TESTS/implementation/2026-09-06T023221Z-0.1-580c8d1e-f5fc-4ff1-b50e-7aef3801c25c-implementation.md); nenhum cenário executado | In Progress |
| Demais tipos, plataformas e locais monitorados | `EKM-GAP-0001` | controllers, entidades e repositórios correspondentes | Código e build | Inventoried |
| OAuth | `EKM-GAP-0001` | `src/Api/Controllers/OAuth/OAuthController.cs`, entidades e repositórios OAuth | Código e build | Inventoried |
| Persistência | `EKM-GAP-0002` | `src/Data.Repositories`, `database/` | Queries Dapper e scripts parciais | Inventoried |
| Integração ao CD centralizado | [SHD-DEVICE-API-CI-CD-001@0.7](../specs/DEVICE-API-CI-CD.md) | Publicação no GHCR e dispatch autenticado para o Infra-IoT via Environment `production` | Via automatizada única na branch de implementação. Ativação e homologação pendentes | In Progress |
| Build, validação, imagem e operação | `AGENTS.md` + `docs/specs/SYSTEM-DOSSIER.md` + especificação aplicável | `src/Api/Api.csproj`, `src/Api/Dockerfile`, `.github/workflows/docker-api.yml`, `build.sh`; Compose legado removido | Build canônico da API e validações declaradas por especificação; `tests/Api.Tests` é ignorado globalmente | Mapped |

## 3. Árvore de conhecimento

```text
SmartHome-DeviceApi
├── Contratos normativos
│   ├── Contrato de engenharia 0.1 (Approved; capabilities)
│   ├── Estado composto de ar-condicionado (0.2; código/build entregues; validação pendente)
│   ├── Dashboard API v1 (In Progress; reimplementação para Revisão)
│   ├── Estilo do Gauge e ordem dos widgets (Approved / In Progress 0.2)
│   ├── Evolução da Dashboard API (Approved / In Progress 0.4; manutenção básica e leitura offline)
│   ├── Aparência persistida dos widgets (Approved / In Progress 0.1)
│   ├── Suíte HTTP Dashboard (In Progress; criada/compilada, não executada)
│   ├── Capability Types por id (Done)
│   ├── Configuração da Devices API por arquivo (0.1 Done; 23/23 testes aprovados)
│   ├── Consulta efetiva de Device Settings (0.2, implementação aprovada para integração)
│   ├── Suporte à manutenção de Groups
│   └── Contratos funcionais ainda abertos em EKM-GAP-0001
├── API e modelos HTTP
├── Core e contratos de repositório
├── Persistência MySQL
└── Consumidores
    └── AIoTSmartHome — manutenção de Groups
```

## 4. Diagrama de relações

```mermaid
flowchart LR
    DSQSPEC[Consulta Device Settings 0.2] -->|contrato do GET| DSQAPI[DeviceSettingsController / repositório]
    DEVFIND[Consulta geral de dispositivos] -->|filtro por chave e valor| DSQVIEW[v_DeviceEffectiveSettings]
    ENGINEERING[Contrato engenharia 0.1 Approved] -->|regras de construção| ACSPEC
    ACSPEC[Estado de ar-condicionado 0.2 In Progress] -->|contrato| ACAPI[CapabilityController / SmartHomeCapability]
    ACAPI --> ACCORE[AirConditionerState / CapabilityRepository]
    ACCORE --> ACDB[Capabilities.Value: JSON textual]
    DASHSPEC[SHD-DASHBOARD-API-V1-001 In Progress] -->|contrato| DASHAPI[Dashboard controllers / Models]
    DASHSPEC -->|incremento| DASHSTYLEORDER[SHD-DASHBOARD-STYLE-ORDER-001 Approved / In Progress 0.2]
    DASHSTYLEORDER -->|config.appearance.style e PUT widgets/order| DASHAPI
    DASHAPPEARANCE[Aparência e limiares do Gauge 0.1 In Progress] -->|emenda| DASHSPEC
    DASHAPPEARANCE -->|complementa| DASHEVOL
    DASHAPPEARANCE -->|config.appearance e limiares| DASHCORE
    DASHEVOL[SHD-DASHBOARD-API-EVOLUTION-001 Approved / In Progress 0.4] -->|preserva e emenda| DASHSPEC
    DASHTESTSPEC[Suíte HTTP Dashboard 0.1] --> DASHTEST[Api.IntegrationTests: run / cleanup]
    DASHTEST -->|HTTP: manifesto por execução| DASHAPI
    DASHAPI --> DASHCORE[IDashboardService / Entidades / Resolvers]
    DASHCORE --> DASHDB[DashboardRepository / MySQL]
    DASHDB -->|leitura| DASHCAP[Capabilities existentes]
    DASHSPEC -.->|propõe contrato HTTP| DASHAPP[Editor e renderização Swift futuros]
    CTSPEC[SHD-CAPABILITY-TYPE-ID-001] -->|contrato| CTAPI[CapabilityTypeController]
    CTAPI --> CTCORE[CapabilityType / ICapabilityTypeRepository]
    CTCORE --> CTDB[CapabilityTypeRepository / MySQL]
    SECRETCONFIG[SHD-DOCKER-SECRETS-001 0.1] -->|contrato de configuração| DEVICESBOOT[Bootstrap Devices API / KeyPerFile]
    DEVICESBOOT -->|ConnectionStrings:Devices| DEVICESDB[Composição MySQL]
    SECRETCONFIG --> SECRETTESTS[Api.ConfigurationTests: 23 aprovados]
    APP[AIoTSmartHome Groups] -->|HTTP /api/v1/groups| API[GroupController]
    SPEC[SHD-GROUPS-MAINTENANCE-SUPPORT-001] --> API
    API --> CORE[Group / IGroupRepository]
    CORE --> DB[GroupRepository / MySQL]
    SPEC -->|Enables| APPSPEC[AIOTSMARTHOME-GROUPS-MAINTENANCE-001]
```

## 5. Lacunas

| ID | Estado | Lacuna | Critério de encerramento | Dependência |
|---|---|---|---|---|
| `EKM-GAP-0001` | Open | Parte dos contratos funcionais vigentes ainda não possui especificações EKM próprias; o reset de settings específicos de device foi coberto por `SHD-SETTINGS-RESET-001@0.1`, permanecendo os demais recortes em aberto. | Criar e aprovar especificações incrementalmente por domínio, usando specification on touch. | Priorização do arquiteto e mudanças funcionais. |
| `EKM-GAP-0002` | Open | O schema MySQL completo e sua autoridade de criação/migração não estão preservados no repositório; há scripts parciais e um `init.sql` com sintaxe de outro SGBD. | Identificar e registrar a fonte autoritativa do schema MySQL, incluindo tabelas e views consumidas pelas queries. | Inventário do banco vigente e decisão sobre migrações. |
| `EKM-GAP-0003` | Open | A suíte `tests/Api.Tests` foi descontinuada globalmente por decisão humana e deve permanecer ignorada; porém, `src/SmartHome-Api.sln` ainda referencia o projeto histórico e não existe uma estratégia automatizada substituta geral para os demais domínios. | Remover a referência legada da solução em mudança autorizada e garantir que cada especificação afetada declare evidências de validação suficientes, sem reativar ou reparar `tests/Api.Tests`. | Reconciliação de implementação separada e especificações incrementais. |
| `EKM-GAP-0004` | Open | A política de segredos e configurações operacionais não está documentada, e existe configuração sensível em artefato versionado de deploy. | Remover segredos versionados, rotacionar os valores afetados e documentar a fonte segura de configuração. | Decisão e execução operacional autorizadas. |
| `EKM-GAP-0005` | Open | O apontamento absoluto para a EKM externa é específico da máquina e não possui resolução portátil. | Especificar e validar um mecanismo portátil quando o experimento exigir execução em outra máquina ou automação. | Evidência de necessidade; não bloqueia o experimento local. |

## 6. Débitos técnicos

Nenhum débito técnico foi aceito pelo Arquiteto neste mapa. Lacunas e riscos
observados permanecem na seção 5 até decisão humana de disposição.

## 7. Manutenção

**Namespace de transações, lacunas e débitos:** `EKOM` | `EKM` legado para
transações e lacunas

Atualize este mapa quando uma especificação, fonte relacionada, autoridade,
responsabilidade, evidência, estado, lacuna ou débito mudar. Cada domínio deve
apontar para a especificação ou fonte normativa aplicável; não remova entrada
sem indicar o destino do conhecimento.

Reconcilie também a árvore quando contenção ou responsabilidade mudar e o
diagrama quando surgir, desaparecer ou mudar uma relação material entre alvos.

Somente o Arquiteto determina Concluída ou Reaberta. Estados mais granulares
podem permanecer na especificação quando necessários, sem transferir essa
autoridade.

## 8. Análise de Capability Types por id

Análise: `docs/reports/CAPABILITY-TYPE-ID/analysis/2026-09-05T011011Z-0567d22b-92cb7a87-7715-44ab-b007-9a3acecb5b82-implementability-analysis.md`.
Classificação `Ready` para a versão 0.2, SHA-256 `0567d22b2b1a3b0a376893a6b52cf67e1d071309472bba89b70ec12b5042066d`.
Implementação: `docs/reports/CAPABILITY-TYPE-ID/implementation/2026-09-05T011121Z-0567d22b-3af01aa2-0190-4147-9641-18a4b5044986-implementation.md`.
GET individual somente em `/api/v1/capabilities-types/{id}`; Location do POST
por id. Versão 0.2 Concluída (`Done`) por decisão humana após declaração de
validação e testes; promoção para main autorizada.
O SHA-256 identifica o snapshot analisado; os metadados de estado e o registro
da decisão de encerramento foram atualizados posteriormente, sem mudança
funcional. Relatórios anteriores permanecem históricos.
