---
name: specify-feature
description: Elaborar ou revisar uma especificação de feature do DiscographIQ antes do planejamento técnico e da implementação.
---

# Especificar feature

Use esta skill para transformar uma necessidade aprovada para análise em uma especificação revisável. Ela não autoriza implementação.

- Identifique e consulte a especificação de negócio relacionada à feature, quando existente.

- Registre a referência à especificação de negócio.

- Caso a necessidade de negócio ainda não esteja definida, solicite esclarecimento antes de avançar.

## Processo

1. Leia o contexto de produto e somente os contextos, rules e ADRs pertinentes.
2. Consulte o template `.agents/templates/feature-spec-template.md` e a convenção `.agents/features/nome-da-feature/SPEC.md`.
3. Registre contexto, objetivo, escopo e exclusões, critérios de aceite, decisões pendentes e status `Draft`.
4. Separe fatos fornecidos, decisões aprovadas e questões abertas. Não preencha lacunas de negócio por suposição.
5. Confira que a especificação não prescreve tecnologia ainda não aprovada nem descreve funcionalidades futuras como implementadas.
6. Apresente a especificação para aprovação humana e pare. Só altere para `Approved` após aprovação explícita.

## Resultado

Produza ou revise somente a especificação solicitada. Informe lacunas e conflitos encontrados. O planejamento técnico é uma etapa posterior e requer aprovação da especificação.
