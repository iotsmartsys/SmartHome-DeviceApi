# Implementação da integração da Device API ao CD centralizado

**Classe da fonte:** Relatório
**Papel:** Engenheiro Implementador
**Especificação:** `docs/specs/DEVICE-API-CI-CD.md` `SHD-DEVICE-API-CI-CD-001@0.5`
**Revisão confrontada:** branch `spec/device-api-implementation`; árvore em implementação
**Estado:** Etapa estrutural implementada e encaminhada à Revisão; especificação permanece `In Progress`

## Resultado

O workflow preserva o build e publicação multi-arch existentes no GHCR e captura `steps.build.outputs.digest`. O push para `main` é a única origem do dispatch centralizado. Quando `CENTRAL_CD_ENABLED=true`, é criado token de instalação da App de deploy e enviado `workflow_dispatch` ao Infra-IoT, sempre na ref `main`, com `application=devices-api` e o digest produzido pela mesma execução. O token não recebe permissão de escrita em conteúdo e não é usado para publicação GHCR. A chamada considera o status HTTP 204 para sucesso e falha de forma visível nos demais retornos.

Até a homologação coordenada, `CENTRAL_CD_ENABLED` permanece ausente/falso e o webhook Portainer existente continua como caminho ativo, preservando seu comportamento não bloqueante. Após homologação, a variável passa a `true`, desativa o webhook e habilita exclusivamente o dispatch. O Compose legado e sua referência obsoleta no build foram removidos; o dossiê e o mapa foram atualizados.

## Verificações

- YAML do workflow: carregado com Ruby Psych com sucesso.
- `git diff --check`: sucesso.
- Busca de referências ativas a `docker-compose.swarm.yaml`: nenhuma fora da especificação explicativa e histórico.
- Build: `dotnet build src/Api/Api.csproj --no-restore` — código 0. Avisos existentes: SDK .NET preview e NU1902 para MySqlConnector 2.4.0 (GHSA-473q-m89c-ghf8).
- Não foram criados nem executados testes. Ação, App, GHCR remoto e webhook não foram exercitados.

## Diagnosticabilidade e pendências

Digest inválido e respostas HTTP não exitosas falham a etapa de dispatch; o log de sucesso identifica o digest sem expor o token. O envio real ainda não está demonstrado. Permanecem pendentes a criação/configuração da App, secret e variável do repositório, provisionamento do runner e catálogo, primeira implantação e habilitação coordenada de `CENTRAL_CD_ENABLED`. O webhook só será retirado após essa homologação.
