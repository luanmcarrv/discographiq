# DiscographIQ Backend

Este arquivo é o ponto de entrada para a engenharia de contexto do backend. Consulte apenas os documentos especializados relevantes para a tarefa. O código existente é a fonte do estado atual; especificações e ADRs registram intenção e decisões sem implicar implementação.

## Estado do repositório

- Solução: `DiscographIQ.slnx`.
- API atual: `src/Presentation/CoreApi/`.
- O repositório contém atualmente um host ASP.NET Core mínimo, sem camadas Application, Domain ou Infrastructure separadas e sem projeto de testes.
- Não há banco de dados, Mediator, autenticação, multi-tenancy, Coverlet ou ReportGenerator configurados.
- Não crie projetos ou camadas de código durante a organização da engenharia de contexto.

## Produto e arquitetura pretendida

- O propósito e o escopo do produto estão em [product.md](.agents/context/product.md).
- Os conceitos de catálogo e avaliação estão em [music-catalog.md](.agents/context/music-catalog.md) e [music-evaluation.md](.agents/context/music-evaluation.md). Conceitos não definem automaticamente entidades ou persistência.
- A direção arquitetural pretendida está registrada como proposta em [ADR 0001](.agents/adrs/0001-direcao-arquitetural.md); não confunda essa direção com a arquitetura implementada.
- Decisões pendentes devem permanecer explícitas. Não assuma tecnologias não aprovadas.

## Como trabalhar

- Especificações de negócio: `.agents/business-specs/nome-da-especificacao.md`.
- Features: `.agents/features/nome-da-feature/SPEC.md`.
- Bugs: `.agents/bugs/nome-do-bug/SPEC.md`.
- Modelos: `.agents/templates/`.
- Regras: `.agents/rules/`.
- Skills: `.agents/skills/*/SKILL.md`.
- Workflows: `.agents/workflows/*/WORKFLOW.md`, chamados textualmente como `@workflow nome-do-workflow`.

Para uma feature ou bug, use o workflow correspondente para elaborar a especificação, obter aprovação, preparar o plano técnico e obter sua aprovação antes da implementação. Após a aprovação do plano, execute as atividades previstas sem pedir aprovação por alteração individual. Peça nova aprovação se houver mudança significativa de escopo. Submeta a entrega para aprovação humana antes de encerrá-la.

Skills de especificação podem ser invocadas como `$specify-feature` e `$specify-bug`. Skills deste repositório seguem o formato `SKILL.md` com frontmatter `name` e `description`; consulte a skill aplicável antes de criar especificações.

Consulte as regras aplicáveis: [arquitetura](.agents/rules/architecture-rule.md), [domínio](.agents/rules/domain-rule.md), [segurança](.agents/rules/security-rule.md), [testes](.agents/rules/testing-rule.md), [aprovação e escopo](.agents/rules/scope-and-approval-rule.md) e [CancellationToken](.agents/rules/cancellation-token-rule.md).

## Status e qualidade

Especificações usam `Draft`, `Approved` e `Implemented`. Somente uma pessoa pode aprovar uma especificação ou plano. Registre as decisões pendentes e não trate `Draft` como autorização para implementar.

A política de cobertura é 80% de linhas por arquivo novo ou alterado no escopo da suite afetada; branches são complementares. Coverlet e ReportGenerator serão usados após configuração. Exclusões precisam de justificativa e aprovação. Não declare testes ou validações sem executá-los.

Em caso de conflito entre contexto, especificação, regra e ADR, interrompa a atividade dependente e solicite esclarecimento. Ao concluir, informe arquivos alterados, validações executadas e pendências.
