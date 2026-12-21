# DiscographIQ Backend

Este arquivo é o ponto de entrada para a engenharia de contexto do backend. Consulte apenas os documentos especializados relevantes para a tarefa. O código existente é a fonte do estado atual; especificações e ADRs registram intenção e decisões sem implicar implementação.

## Estado do repositório

- Solução: `DiscographIQ.slnx`.
- API atual: `src/Presentation/CoreApi/`.
- O backend possui projetos separados para Presentation, Application, Application.Abstractions, Domain e Infrastructure, conforme os ADRs aceitos.
- A feature de artistas implementa cadastro, consulta, pesquisa e paginação com PostgreSQL/EF Core/Npgsql; os detalhes aprovados estão nos ADRs e na especificação da feature.
- Existem suites de testes unitários e de integração. A solução também contém configuração de cobertura e ferramentas locais; consulte o estado real antes de afirmar que uma validação foi executada.
- Autenticação, autorização associada a usuários e multi-tenancy continuam fora do escopo atual.
- Não crie projetos ou camadas de código durante a organização da engenharia de contexto.

## Produto e arquitetura

- O propósito e o escopo do produto estão em [product.md](.agents/context/product.md).
- Os conceitos de catálogo e avaliação estão em [music-catalog.md](.agents/context/music-catalog.md) e [music-evaluation.md](.agents/context/music-evaluation.md). Conceitos não definem automaticamente entidades ou persistência.
- A direção arquitetural e a topologia aprovada estão registradas em [ADR 0001](.agents/adrs/0001-direcao-arquitetural.md) e [ADR 0002](.agents/adrs/0002-topologia-projetos-backend.md). A persistência e consulta de artistas estão em [ADR 0003](.agents/adrs/0003-persistencia-e-consultas-de-artistas.md).
- Decisões pendentes devem permanecer explícitas. Não assuma tecnologias não aprovadas.

## Como trabalhar

- Especificações de negócio: `.agents/business-specs/nome-da-especificacao.md`.
- Features: `.agents/features/nome-da-feature/SPEC.md`.
- Plano técnico aprovado: `.agents/features/nome-da-feature/PLAN.md`.
- Evidências atuais de execução: `.agents/features/nome-da-feature/EVIDENCE.md`.
- Parecer de revisão: `.agents/features/nome-da-feature/REVIEW.md`.
- Bugs: `.agents/bugs/nome-do-bug/SPEC.md`.
- Modelos: `.agents/templates/`.
- Regras: `.agents/rules/`.
- Skills: `.agents/skills/*/SKILL.md`.
- Workflows: `.agents/workflows/*/WORKFLOW.md`, chamados textualmente como `@workflow nome-do-workflow`.
- Preparação de Pull Requests: use `$prepare-pull-request` e `@workflow prepare-pull-request` para consolidar escopo, contexto, evidências e revisão em uma descrição para aprovação humana.

Para futuras features, use `SPEC.md`, `PLAN.md`, `EVIDENCE.md` e `REVIEW.md` no diretório da feature. Ajuste a profundidade dos registros à complexidade, risco e quantidade de atividades: uma alteração pequena pode ter rastreabilidade enxuta, desde que requisitos, decisões, validações e pareceres relevantes continuem verificáveis. Use os templates de feature, plano (quando aplicável), evidências e revisão como ponto de partida; não replique ADRs ou rules.

Para uma feature ou bug, use o workflow correspondente para elaborar a especificação, obter aprovação, preparar o plano técnico e obter sua aprovação antes da implementação. Após a aprovação do plano, execute as atividades previstas sem pedir aprovação por alteração individual. Peça nova aprovação se houver mudança significativa de escopo. Submeta a entrega para aprovação humana antes de encerrá-la.

Skills podem ser invocadas pelo nome, por exemplo `$specify-feature`. Antes de uma tarefa, descubra as skills pertinentes em `.agents/skills/*/SKILL.md` lendo seu frontmatter `name` e `description`; consulte apenas as aplicáveis ao trabalho. Skills deste repositório seguem esse formato e complementam, mas não substituem, especificações, planos, rules ou ADRs. Para implementação, consulte as skills de criação de entidade, command, query, repositório e endpoint quando forem relevantes aos itens do plano aprovado.

Skills de testes unitários e integrados orientam a escolha de evidências conforme as fronteiras e dependências envolvidas. Use `review-feature` para revisão estruturada. Registre se a revisão foi autorrevisão ou independente: autorrevisão é feita pelo agente implementador e não conta como revisão independente; revisão independente requer outro agente/revisor que não tenha implementado a mudança, com identidade/função e escopo registrados. Não alegue independência quando essa condição não foi atendida.

Preparar uma descrição de Pull Request não autoriza commit, push, publicação ou abertura do PR. Use o template em `.agents/templates/pull-request-template.md`; nunca invente aprovações, resultados de validação, cobertura ou resoluções de achados.

Consulte as regras aplicáveis: [arquitetura](.agents/rules/architecture-rule.md), [domínio](.agents/rules/domain-rule.md), [segurança](.agents/rules/security-rule.md), [testes](.agents/rules/testing-rule.md), [aprovação e escopo](.agents/rules/scope-and-approval-rule.md) e [CancellationToken](.agents/rules/cancellation-token-rule.md).

## Status e qualidade

Especificações usam `Draft`, `Approved` e `Implemented`. Somente uma pessoa pode aprovar uma especificação ou plano. Registre as decisões pendentes e não trate `Draft` como autorização para implementar.

A política de cobertura é 80% de linhas por arquivo novo ou alterado no escopo da suite afetada; branches são complementares. Coverlet e ReportGenerator serão usados após configuração. Exclusões precisam de justificativa e aprovação. Não declare testes ou validações sem executá-los.

Em caso de conflito entre contexto, especificação, regra e ADR, interrompa a atividade dependente e solicite esclarecimento. Ao concluir, informe arquivos alterados, validações executadas e pendências.
