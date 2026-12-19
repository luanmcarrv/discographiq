# Workflow: especificar bug

## Objetivo

Documentar um bug com escopo e critérios de correção revisáveis, sem iniciar a correção.

## Sequência

1. Reúna o relato e as evidências disponíveis; consulte apenas contextos, rules e ADRs pertinentes.
2. Use `$specify-bug` e `.agents/templates/bug-spec-template.md`.
3. Salve em `.agents/bugs/nome-do-bug/SPEC.md` com status `Draft`.
4. Apresente comportamento observado e esperado, reprodução, escopo, critérios de aceite e pendências para revisão humana.
5. Pare até receber aprovação. Após aprovação explícita, marque `Approved`; então o workflow de implementação aprovada pode ser iniciado.

Não invente causa raiz, não amplie o escopo e não altere código neste workflow.
