---
name: specify-bug
description: Documentar ou revisar um bug do DiscographIQ com comportamento observado, esperado e critérios verificáveis de correção.
---

# Especificar bug

Use esta skill para documentar um problema antes de planejar sua correção. Ela não autoriza implementação.

## Processo

1. Leia o relato e examine apenas os documentos e evidências disponíveis e pertinentes.
2. Consulte `.agents/templates/bug-spec-template.md` e use o caminho `.agents/bugs/nome-do-bug/SPEC.md`.
3. Separe comportamento observado, comportamento esperado, passos de reprodução e evidências. Não invente causa raiz.
4. Registre impacto, escopo da correção, critérios de aceite, decisões pendentes e status `Draft`.
5. Não amplie a correção para comportamento adjacente sem aprovação.
6. Apresente a especificação para aprovação humana e pare. Só altere para `Approved` após aprovação explícita.

## Resultado

Produza ou revise somente a especificação do bug solicitada. Se reprodução, impacto ou comportamento esperado não puderem ser determinados, registre a lacuna para validação humana.
