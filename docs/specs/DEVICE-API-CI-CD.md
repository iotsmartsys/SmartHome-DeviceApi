# Integração da Device API ao CD centralizado

**ID e versão:** `SHD-DEVICE-API-CI-CD-001@0.5`

**Estado:** Aprovado [`Approved`].

**Estado de implementação:** Em andamento [`In Progress`]. O CI e a
solicitação de dispatch estão implementados estruturalmente. Credencial da
App, execução do dispatch e homologação no Swarm permanecem pendentes.

**Relação normativa:** Substitui [`Supersedes`] o rascunho 0.2. Preserva o
[contrato de configuração por arquivo](DOCKER-SWARM-SECRETS.md).
`IOTSM-CD-CENTRALIZADO-001@0.4` no Infra-IoT governa o CD e o
manifesto oficial permanece em `enviroments/prod/apps/stack.devices.yml`
naquele repositório. A [exceção EKOM](../rfc/EKM-CHANGELOG.md#ekm-chg-0013--separação-cicd-da-device-api)
vigora nesta evolução. A DA-12 reserva o runner ao Infra-IoT.

## Requisitos e aceite

| ID | Requisito | Evidência de aceite |
|---|---|---|
| API-01 | Manter o CI em runner hospedado pelo GitHub, com build, tags e publicação atuais no GHCR. Pull requests continuam com build sem publicação. | Build de PR não publica nem despacha. Publicação emite digest válido de `ghcr.io/iotsmartsys/devices-api`. |
| API-02 | Solicitar deploy apenas após publicação bem-sucedida causada por push à `main` do próprio repositório. Usar o digest retornado pela publicação da mesma execução. Despachar o workflow de CD de `marceloc312/Infra-IoT` via `workflow_dispatch`, com `ref: main` e inputs `application: devices-api` e `digest`. | Push elegível envia o digest exato mesmo se a tag mudar; PR, fork, tag, falha de publicação e digest inválido não enviam. Falha de dispatch é visível como falha da etapa de solicitação. A resposta de sucesso da API confirma aceitação, e o resultado de deploy é apurado no Infra-IoT. |
| API-03 | Usar token de instalação de GitHub App exclusiva da Device API para o dispatch. A App é instalada somente no destino, com `Actions: write` e sem escrita de conteúdo, workflow ou administração. Guardar chave em secret do CI, acessível ao job emissor confiável. Manter o token de publicação GHCR separado do token de dispatch. | Identidade GitHub corresponde à entrada de catálogo; logs, artefatos e PRs não recebem credenciais. O job emissor não processa código de contribuições não confiáveis. |
| API-04 | Retirar a chamada ao webhook do Portainer após homologar coordenadamente o Infra-IoT. Até essa transição, manter o webhook como caminho ativo e preservar seu
comportamento não bloqueante. Remover `docker-compose.swarm.yaml`, filtro de paths, comentários obsoletos e referências vigentes após verificar as dependências conhecidas. | Antes da transição, apenas o webhook solicita implantação. Após habilitar `CENTRAL_CD_ENABLED`, apenas o dispatch centralizado solicita implantação. A remoção do Compose usa a confirmação do Arquiteto e é verificada no workflow, build, mapa e dossiê. |
| API-05 | Registrar emissão, commit, digest, evento e resultado sanitizado. Manter operações manuais, concorrência, rollback e verificação do serviço no Infra-IoT. | Os registros distinguem publicação, solicitação e resultado do CD, sem exposição de credenciais. |

A proteção de `main` e do workflow emissor deve ser eficaz antes de
disponibilizar a chave da App. Restringir a credencial a execução em
`main` confiável, inclusive em face de reexecuções e alterações de workflow.
O webhook do Portainer permanece ativo quando `CENTRAL_CD_ENABLED` não for
`true`. A variável só deve ser ativada após o runner, a App, o catálogo e a
primeira implantação serem homologados conforme este contrato; a partir daí,
o workflow usa somente o dispatch centralizado.
A versão não contrata novos artefatos de teste. Validações externas exigem
autorização operacional.
