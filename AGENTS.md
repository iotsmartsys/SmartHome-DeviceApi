# Instruções permanentes e roteamento EKOM

**Modelo EKOM:** 6.0

**Modalidade:** capacidades referenciadas e governança proporcional

**Estado:** vigente

**Referência adotada:** [commit `712864c25af55940d38c459125218bc4dc055911`](https://github.com/iotsmartsys/EKOM-guidelines/commit/712864c25af55940d38c459125218bc4dc055911).

## Autoridade

O Arquiteto humano tem autoridade final sobre intenção, prioridade, escopo,
arquitetura, risco aceitável, relevância das críticas, suficiência das
evidências, aprovação, conclusão ou reabertura e integração. A especificação é
a fonte da verdade para comportamento e governa a execução dos agentes.

## Fonte dos perfis

**Raiz do EKOM:** `/Users/marcelocostamiranda/source/EKM-guidelines`

Use os perfis oficiais na revisão adotada. Se o checkout local estiver em outra
revisão, leia os arquivos no commit indicado com `git show <commit>:<caminho>`.

Antes de qualquer atuação EKOM:

1. leia integralmente `roles/REGRAS-COMUNS.md` na raiz do EKOM;
2. leia o perfil correspondente à capacidade recebida;
3. leia a especificação indicada, quando aplicável;
4. leia somente as fontes técnicas pertinentes.

| Capacidade recebida | Perfil |
|---|---|
| Autor da Especificação | `roles/AUTOR-DA-ESPECIFICACAO.md` |
| Engenheiro Analista | `roles/ENGENHEIRO-ANALISTA.md` |
| Engenheiro Implementador | `roles/ENGENHEIRO-IMPLEMENTADOR.md` |
| Crítico ou Engenheiro Revisor | `roles/ENGENHEIRO-REVISOR.md` |
| Consultor de Arquitetura | `roles/CONSULTOR-DE-ARQUITETURA.md` |

Análise de implementabilidade é obrigatória antes da implementação, mas pode
ser executada na mesma atuação quando autorizada. Challenge é consultivo e
proporcional ao risco, não um gate universal.

A implementação exige aplicação do contrato de engenharia aprovado conforme
seu alcance, análise `Ready` e ordem humana para a mesma versão da
especificação. A ordem explícita autoriza a passagem para implementação.
O build canônico dos entregáveis construíveis afetados integra essa atuação. Coleta ou execução de testes, flash, monitor e hardware exigem
autorização própria.

## Contrato de engenharia e método

Contrato aprovado: [SHD-ENGINEERING-001@0.1](docs/rfc/REPOSITORY-ENGINEERING-CONTRACT.md).
O escopo do contrato e as decisões arquiteturais por recorte constam nas
respectivas fontes. Consulte o [método EKOM 6.0](https://github.com/iotsmartsys/EKOM-guidelines/blob/712864c25af55940d38c459125218bc4dc055911/docs/EKOM-METHOD.md)
e o [registro da adoção](docs/rfc/EKM-CHANGELOG.md#ekm-chg-0014--adoção-da-ekom-60).

## Fontes locais do projeto

- especificações: `docs/specs/`;
- relatórios: `docs/reports/`;
- transações e lacunas: `docs/rfc/EKOM-CHANGELOG.md`;
- débitos técnicos aceitos: `docs/rfc/KNOWLEDGE-MAP.md`, namespace
  `EKOM-DEBT-NNNN`;
- mapa de conhecimento: `docs/rfc/KNOWLEDGE-MAP.md`;
- visão e navegação: `docs/specs/SYSTEM-DOSSIER.md`;
- arquitetura e contratos: contrato de engenharia, dossiê e especificação aplicável;
- targets e execução de testes: política abaixo e especificação aplicável;
- guarda documental: execute o script da revisão EKOM adotada a partir da
  raiz da Device API, passando os documentos novos ou alterados.

```sh
git -C /Users/marcelocostamiranda/source/EKM-guidelines show \
  712864c25af55940d38c459125218bc4dc055911:templates/tools/validate_ekom_documents.py |
  python3 - . "docs/rfc/KNOWLEDGE-MAP.md"
```

## Suite de testes descontinuada

Por decisão humana de 25/07/2026, `tests/Api.Tests` está classificada como
`Retired` em todo o repositório.

- Não execute, repare ou evolua essa suíte.
- Não use seus resultados como evidência, critério de aceite ou bloqueio em
  nenhuma atuação.
- Os arquivos permanecem apenas como registro histórico.
- A referência ainda existente em `src/SmartHome-Api.sln` é uma discrepância
  legada e não reativa a suíte; sua reconciliação está registrada em
  `EKM-GAP-0003`.
- Use `dotnet build src/Api/Api.csproj` como build canônico da API.
- Obtenha as demais validações obrigatórias da especificação aplicável à
  mudança.

## Limites

## Invariantes locais


> **Specifications orchestrate. Code implements.**
