# Integração da Device API ao CD centralizado

**ID e versão:** `SHD-DEVICE-API-CI-CD-001@0.7`

**Estado:** Aprovado [`Approved`].

**Estado de implementação:** Em andamento [`In Progress`]. O CI e a
solicitação de dispatch estão em consolidação. O Environment `production`
contém a configuração da App. Emissão do token, dispatch e homologação
no Swarm aguardam validação operacional.

**Relação normativa:** Substitui [`Supersedes`] a revisão 0.6. Incorpora a
[decisão sobre o flag de CD](../rfc/EKM-CHANGELOG.md#comparação-do-flag-de-cd-na-revisão-07). Preserva o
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
| API-04 | Usar o Infra-IoT como única via de deployment automatizado. O job `docker` mantém gatilhos, filtro de paths, build, publicação e cache e exporta o digest. O job `deploy` consome o digest via `needs`, executa apenas após sucesso de `docker` em push à `main` com `CENTRAL_CD_ENABLED` habilitado pela comparação nativa definida abaixo e é o único vinculado a `production`. | PR apenas compila. Tags e pushes à `main` sem habilitação publicam sem deployment. Push elegível com `true`, `TRUE` ou `True` solicita deployment. Variável ausente, vazia ou com valor que não corresponda a `true` mantém o dispatch desabilitado. Falha na solicitação falha o job sem acionar o Portainer. |
| API-05 | Registrar emissão, commit, digest, evento e resultado sanitizado. Manter operações manuais, concorrência, rollback e verificação do serviço no Infra-IoT. | Os registros distinguem publicação, solicitação e resultado do CD, sem exposição de credenciais. |

A proteção de `main` e do workflow emissor deve ser eficaz antes de
disponibilizar a chave da App. Restringir a credencial a execução em
`main` confiável, inclusive em face de reexecuções e alterações de workflow.
A decisão do Arquiteto nesta revisão encerra o webhook do Portainer
como via automatizada. O controle de habilitação usa a semântica nativa de
`vars.CENTRAL_CD_ENABLED == 'true'` do GitHub Actions. A comparação de strings
ignora a capitalização e dispensa validação adicional de capitalização.
A integração à `main`, a ativação e a primeira implantação serão coordenadas
na homologação, com a App, o catálogo e o runner do Infra-IoT. A aceitação
do pedido pelo GitHub não comprova implantação no Swarm.
A versão não contrata novos artefatos de teste. Validações externas exigem
autorização operacional.
