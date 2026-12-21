# Workflow: implementar especificação aprovada

## Objetivo

Executar uma feature ou correção depois da aprovação da especificação e do plano técnico.

## Documentos da feature

Para novas features, mantenha `SPEC.md`, `PLAN.md`, `EVIDENCE.md` e `REVIEW.md` em `.agents/features/<feature>/`. Use `.agents/templates/feature-spec-template.md`, `.agents/templates/feature-evidence-template.md` e `.agents/templates/feature-review-template.md` como referências. O plano deve refletir as atividades aprovadas na SPEC e os ADRs aplicáveis. Ajuste o nível de detalhe à complexidade e ao risco; não replique ADRs ou rules. Esta convenção não exige reorganizar documentação histórica existente.

## Sequência

1. Confirme que a especificação está em `Approved` e que seus critérios de aceite e decisões necessárias estão claros. Se houver conflito ou lacuna bloqueante, pare e peça esclarecimento.
2. Consulte os contextos, rules e ADRs aplicáveis. Descubra as skills em `.agents/skills/*/SKILL.md` pelo frontmatter e selecione somente as pertinentes. Verifique o estado real do código e das dependências.
3. Confirme que existe um plano técnico aprovado e consistente com SPEC, ADRs e rules. Se não houver plano aprovado, encaminhe à etapa de planejamento e aprovação; este workflow não autoriza implementação.
4. Associe cada atividade do plano às skills pertinentes. Skills complementam rules, SPEC, plano e ADRs; não mudam decisões aprovadas nem ampliam escopo.
5. Execute as atividades aprovadas sem aprovação por alteração individual. Se surgir mudança significativa de escopo ou conflito material, pare a atividade dependente e solicite aprovação/esclarecimento.
6. Implemente testes proporcionais aos critérios e execute as validações reais previstas. Registre em `EVIDENCE.md` comandos, estado, resultados observados e limitações; atualize a evidência afetada após novas alterações. Não reapresente resultados antigos como atuais.
7. Revise o diff, incluindo arquivos fora de escopo e arquivos não rastreados. Confira consistência entre código, SPEC, PLAN, ADRs e evidências. Use o verificador de cobertura existente quando aplicável e configurado; registre cobertura por arquivo e arquivos ausentes. Não crie scripts ou hooks para este workflow.
8. Execute `@workflow review-feature` e registre o parecer em `REVIEW.md`. Identifique autorrevisão ou revisão independente. Revisão independente deve ser feita por pessoa/agente diferente do implementador; autorrevisão não satisfaz esse requisito. Se não houver revisor independente disponível, declare a limitação e não chame a revisão de independente.
9. Atualize o status para `Implemented` apenas quando os critérios e validações aplicáveis estiverem concluídos com evidências atuais. Preserve integralmente históricos de aprovação, acrescentando registros em vez de reescrevê-los. Apresente entrega e parecer para aprovação humana final.

O status `Implemented` registra execução concluída; não substitui a aprovação humana final da entrega.
