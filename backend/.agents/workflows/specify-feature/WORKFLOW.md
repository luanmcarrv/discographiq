# Workflow: especificar feature

## Objetivo

Elaborar uma especificação de feature revisável, sem iniciar planejamento ou implementação.

## Sequência

1. Leia `.agents/context/product.md` e os contextos de negócio pertinentes.
2. Identifique e consulte a especificação de negócio relacionada à feature.
3. Caso a necessidade de negócio ainda não esteja definida ou aprovada, solicite esclarecimento antes de avançar.
4. Consulte rules e ADRs relevantes, carregando apenas os documentos necessários.
5. Utilize a skill `specify-feature` e o template `.agents/templates/feature-spec-template.md`.
6. Registre a referência à especificação de negócio.
7. Salve a especificação em `.agents/features/nome-da-feature/SPEC.md` com status `Draft`.
8. Apresente requisitos, escopo, critérios de aceite, pendências e conflitos para revisão humana.
9. Pare até receber aprovação explícita.
10. Após aprovação, marque a especificação como `Approved`. O workflow de implementação aprovada poderá então ser iniciado.

## Restrições

- Não decida lacunas de negócio por conta própria.
- Não amplie o escopo sem aprovação.
- Não altere código neste workflow.
- Não inicie o planejamento técnico antes da aprovação da especificação.