# Separação CI/CD da Device API

**ID e versão:** `SHD-DEVICE-API-CI-CD-001@0.1`

**Estado:** Rascunho [`Draft`], submetido à avaliação arquitetural

**Relação normativa:** Nova [`New`]. O contrato de [configuração por arquivo](DOCKER-SWARM-SECRETS.md) e o contrato externo da stack continuam a governar o provisionamento e o consumo de secrets.

A [DA-01](../rfc/EKM-CHANGELOG.md#ekom-chg-0013--separação-cicd-da-device-api) admite esta evolução como exceção experimental ao escopo de `SHD-ENGINEERING-001@0.1` e dispensa Repository Readiness para este recorte. As demais regras EKOM se aplicam.

## Requisitos e aceite

| ID | Comportamento proposto | Evidência de aceite |
|---|---|---|
| R1 | O CI existente roda em runner hospedado pelo GitHub e mantém construção, tags e publicação atuais no GHCR. Pull requests mantêm o build sem publicação. O CI elimina a chamada ao webhook e disponibiliza o digest da imagem publicada, vinculado à execução, tentativa e commit que o produziram. | Os registros de CI mostram publicação e digest compatíveis no GHCR. O build de PR não publica nem aciona a implantação. A inspeção do fluxo confirma a retirada do webhook. |
| R2 | Um workflow independente usa `workflow_run` após sucesso do CI de um push à `main` do próprio repositório. Valida identidade do workflow de origem, evento, branch, repositório e artefato da execução e tentativa específicas. Aceita dados estritamente validados para a imagem esperada. Ausência, ambiguidade ou incompatibilidade bloqueiam a operação. | O CD seleciona o digest da execução de origem mesmo após mover uma tag. PR, fork, tag, CI com falha e metadados inválidos não causam atualização. |
| R3 | O CD roda no self-hosted runner existente, com acesso ao manager autorizado. Apenas workflows e refs confiáveis podem acessar esse runner e as credenciais de deploy. Dados do CI são tratados como dados e nenhuma entrada ou artefato de PR não confiável é executado nele. O acesso ao GHCR usa o mecanismo existente confirmado, com permissões mínimas e credenciais fora dos logs. | Inspeção do workflow e das restrições efetivas do runner e do ambiente confirma isolamento. A validação com acesso autorizado comprova leitura e pull da imagem, com registro sanitizado. |
| R4 | O CD faz pull pelo digest e executa `docker service update --image` no serviço identificado. Mantém Secrets, Configs, variáveis, redes overlay, volumes, réplicas e políticas vigentes. Aguarda convergência dentro de limite operacional e verifica o digest na especificação do serviço e nas tarefas ativas esperadas. Rejeição, pausa, rollback, divergência ou timeout produzem falha. | Uma implantação autorizada comprova digest e convergência e uma comparação sanitizada comprova preservação da configuração. A evidência distingue sucesso de falha, rollback e ausência de convergência. |
| R5 | A execução manual usa a definição confiável em `main` e recebe o digest explícito de imagem já publicada no repositório GHCR esperado. Pode selecionar intencionalmente uma versão anterior e passa pela mesma autenticação, serialização e verificação, sem reconstrução. | O procedimento manual implanta o digest escolhido. Referência inválida, imagem ausente ou ref de workflow não confiável não causa atualização. |
| R6 | Implantações automáticas e manuais do mesmo serviço compartilham exclusão mútua. Antes de alterar o serviço, dentro dessa exclusão, o CD verifica uma referência persistente e confiável de ordenação. Reexecuções de CI não tornam uma publicação antiga mais nova. Uma implantação manual impede que uma execução automática anterior ainda pendente a desfaça. Diante de ordenação indeterminada ou atualização ainda ativa no Swarm, o CD não altera o serviço. | Execuções invertidas, retry antigo e combinação de manual com automático pendente preservam a seleção mais recente aplicável. Cancelamento ou timeout do job durante uma atualização não permite sobrepor uma atualização ainda ativa no Swarm. |
| R7 | Logs e resumo registram versão solicitada, imagem anterior, digest selecionado, serviço, convergência, duração, resultado final e causa sanitizada de falha ou descarte. O guia operacional documenta configuração, acionamento automático, reimplantação, recuperação de falhas e transição sem webhook. | Inspeção do guia e dos registros dos cenários autorizados permite reconstruir o resultado de cada operação. |

## Fronteiras e transição

- GitHub Actions e o runner existente são os únicos executores previstos. O Portainer continua disponível para administração e monitoramento. A transição precisa desativar o caminho de implantação por webhook e coordenar outros caminhos que possam reescrever a imagem, inclusive reaplicações da stack.
- O Infra-IoT designa `enviroments/prod/apps/stack.devices.yml` como manifesto oficial. A versão consultada declara o serviço lógico `api` e imagem no GHCR. Evidência operacional histórica identifica `devices_api`. O alvo executável depende de confirmação atual.
- Por esclarecimento do Arquiteto, `docker-compose.swarm.yaml` é legado e está fora da infraestrutura vigente. A busca local encontrou um filtro ativo de paths no CI, comentários em `build.sh`, referências no dossiê e no mapa de conhecimento e menção em relatório histórico. Propõe-se excluir o Compose junto com seu filtro e comentários, reconciliar o dossiê e o mapa e preservar o relatório histórico. A remoção depende de confirmar ausência de consumidores externos ainda ativos. O manifesto oficial fica no Infra-IoT.
- A revisão não contrata criação ou alteração de artefatos de teste. As verificações de workflow e integração requerem autorização operacional aplicável. Nenhuma alteração na aplicação, na definição oficial da stack ou em sua configuração de produção integra esta etapa documental.

## Informações operacionais a confirmar com o Arquiteto

1. Grupo e labels do runner, acesso deste repositório e restrições efetivas a workflows e refs confiáveis. Confirmar como o runner alcança um manager do Swarm e com quais permissões.
2. Serviço e ambiente exatos, manifesto e revisão de referência, imagem efetivamente implantada e arquitetura disponível para a imagem existente do CI.
3. Mecanismo de leitura do GHCR pelo runner e pelos nós que executam tarefas, incluindo escopo e forma de disponibilização das credenciais. Fornecer apenas identificadores de configuração e evidência sanitizada.
4. Responsáveis e controles para desativação do webhook, para operações manuais e para reaplicação da stack sem reverter a imagem. Confirmar consumidores externos do Compose legado.
5. Janela de convergência compatível com a política efetiva e ambiente autorizado para homologar implantação, descarte por ordem e falha.

## Referências técnicas

- GitHub Actions [eventos de workflow](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows#workflow_run) e [concorrência](https://docs.github.com/en/actions/how-tos/write-workflows/choose-when-workflows-run/control-workflow-concurrency).
- Docker [atualização do serviço](https://docs.docker.com/reference/cli/docker/service/update/) e [inspeção das tarefas](https://docs.docker.com/reference/cli/docker/service/ps/).
