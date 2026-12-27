# Repository Readiness — Device API

> **Registro histórico da EKOM 5.0.** As classificações, avaliações,
> habilitações e exceções abaixo perderam seus efeitos com a
> [adoção da EKOM 6.0](EKM-CHANGELOG.md#ekm-chg-0014--adoção-da-ekom-60).
> O conteúdo original permanece a seguir.

**Classe:** Operacional
**Estado no escopo declarado:** Ready
**Repositório:** SmartHome-DeviceApi
**Contrato aprovado:** [SHD-ENGINEERING-001@0.1](REPOSITORY-ENGINEERING-CONTRACT.md).
**Avaliação vigente:** [qualificação inicial aprovada](../reports/repository-readiness/2026-09-24T013135Z-0.1-approved-b4cb6af9-d2d1-4717-94a6-a4f09a50b632.md) e [extensão para configuração por arquivo](../reports/repository-readiness/2026-11-28T031617Z-0.1-8a136f88-2e3f-4f92-9d27-4681448629a1.md).
**Decisão humana de habilitação:** usuário interlocutor, Arquiteto humano, em 23/09/2026 (America/Bahia), “Aprovo!”, em resposta à pergunta de aprovação do contrato 0.1, adoção/habilitação EKOM 5.0 nesse escopo e reconciliação de AGENTS.md. Decisão posterior à entrega cbbad5a nesta tarefa.

**Extensão humana:** Arquiteto humano, ordem explícita de 28/11/2026 para
estender a qualificação a `SHD-DOCKER-SECRETS-001@0.1`; limitada ao bootstrap,
KeyPerFile, ambientes Development/Production, validação e testes sintéticos
desse recorte.

| Escopo/dependências | Estado | Bloqueadores | Decisão |
|---|---|---|---|
| Capabilities: inclusão/value/PATCH/consultas e Core, conversões, persistência, DI, falhas necessários ao ar 0.2 | Ready | Q-01/Q-02 resolvidos; nenhum bloqueador remanescente no recorte | Aprovado e habilitado |
| Configuração da Devices API por arquivo: bootstrap `src/Api`, KeyPerFile, ambiente Development/Production, validação e testes sintéticos de SHD-DOCKER-SECRETS-001@0.1 | Ready | Nenhum bloqueador material; build e testes são evidências da implementação, não pré-requisitos de qualificação | Extensão aprovada pelo Arquiteto em 28/11/2026, ordem explícita “Estenda a qualificação para SHD-DOCKER-SECRETS-001@0.1 e faça a implementação”; avaliação [8a136f88](../reports/repository-readiness/2026-11-28T031617Z-0.1-8a136f88-2e3f-4f92-9d27-4681448629a1.md) |
| Dashboard Device API 0.3, manutenção básica integral e dependências materiais | Not Ready histórico | Contrato e habilitação do recorte pendentes na avaliação. [Avaliação](../reports/repository-readiness/2026-12-21T225055Z-dashboard-0.3-3ddd0884-1413-42c6-b17c-95f59caa77fe.md) | Efeito impeditivo revogado experimentalmente para esta entrega pela [decisão do Arquiteto](EKM-CHANGELOG.md#decisão-experimental-do-arquiteto--dashboard-device-api); não declara qualificação nem Ready |
| Outros domínios | Não avaliado; não habilitado por este registro | Fora do alcance aprovado | Não inferir cobertura |

## Histórico e autoridade

[Preparação 0.1](../reports/repository-readiness/2026-09-24T010845Z-0.1-5a49a376-9cb5-41f6-8230-2ef148769689.md) permanece imutável. O contrato mantém revisão 0.1: somente metadados e registro de aprovação mudaram. A análise funcional 0.2 permanece válida; a ausência de qualificação ali registrada é um fato histórico superado por esta decisão, não defeito funcional novo.

## Validade e execução

Baseline de código cbbad5a. Alteração material no contrato, fronteiras ou dependências exige reavaliação do alcance. Aprovação revogada suspende habilitação. Não se exige nova aprovação para cada tarefa conforme no mesmo recorte. Implementação exige análise Ready da versão funcional e ordem humana; testes/HTTP/banco/deploy continuam sujeitos a autorização própria. Não se declara conclusão da funcionalidade nem qualificação global do repositório.

## Extensão experimental para aparência dos widgets

O incremento de persistência das configurações visuais está abrangido pela
[decisão DA-13 do Arquiteto](EKM-CHANGELOG.md#ekom-chg-0011--persistência-da-aparência-dos-widgets-do-dashboard).
O registro acima conserva o resultado e o alcance da avaliação histórica.
