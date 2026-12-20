---
name: review-feature
description: Revisar uma feature contra requisitos, arquitetura, qualidade, evidências e escopo, emitindo parecer rastreável.
---

# Revisar feature

## Objetivo

Produzir revisão verificável de uma feature implementada e registrar achados e parecer para aprovação humana.

## Quando utilizar

Use ao fechar uma feature ou quando solicitada revisão estruturada. Uma revisão não substitui aprovação humana.

## Contexto necessário

- `SPEC.md`, `PLAN.md`, `EVIDENCE.md`, diff e código/testes no escopo.
- ADRs e rules pertinentes e resultados reais das validações disponíveis.
- Identidade/função de quem implementou e de quem revisa.

## Rules e ADRs aplicáveis

- `.agents/rules/architecture-rule.md`, `domain-rule.md`, `security-rule.md`, `testing-rule.md`, `cancellation-token-rule.md` e `scope-and-approval-rule.md`, conforme aplicabilidade.
- ADRs relevantes à feature. Não inferir implementação a partir de ADR e não repetir decisões aprovadas como regras universais.

## Procedimento

1. Determine a base de comparação e liste arquivos alterados, novos e fora do escopo, distinguindo alterações preexistentes.
2. Verifique aderência dos critérios SPEC ao código e aos testes; confira arquitetura, responsabilidades, segurança e cancelamento pertinentes.
3. Avalie qualidade e pertinência das suites unitária e integrada; para provider/HTTP, confira a evidência apropriada.
4. Confira cobertura por arquivo com `scripts/verify_per_file_coverage.py` quando aplicável e configurado. Inspecione arquivos ausentes e use resultados da execução atual.
5. Compare código, SPEC, PLAN, ADRs, rules e EVIDENCE. Identifique contradições, links inválidos e histórico alterado indevidamente.
6. Registre achados com classificação, evidência local, impacto, recomendação e estado. Ajuste o detalhe à complexidade e risco.
7. Em `REVIEW.md`, identifique a modalidade: **autorrevisão** quando feita pelo agente implementador; **revisão independente** somente quando feita por pessoa/agente diferente do implementador. A autorrevisão nunca deve ser apresentada como independente.
8. Emita parecer recomendado, condicionado ou não recomendado para aprovação humana. Declare limites quando não houver revisão independente ou evidência suficiente.

## Referências reais

- `.agents/features/artist-management/SPEC.md` registra uma revisão independente posterior, mas resume ressalvas documentais sem detalhá-las. Esse registro é contexto histórico, não substituto de `REVIEW.md` em novas features.
- `.agents/features/artist-management/PLAN.md` e `scripts/verify_per_file_coverage.py` demonstram evidências e verificação de cobertura existentes.

## Critérios de conclusão

- Foram avaliados aderência, arquitetura, código, testes, cobertura aplicável, documentação e escopo.
- Cada achado é localizável e tem severidade, justificativa e recomendação; ausência de achados também é registrada.
- A modalidade e a identidade/função dos participantes estão claras.
- O parecer não afirma aprovação humana nem validações que não foram observadas.

## Evite

- Chamar autorrevisão de revisão independente.
- Tratar checklist preenchido ou cobertura alta como prova de aderência funcional.
- Introduzir decisões de produto/arquitetura durante a revisão.
- Alterar históricos de aprovação ou apagar achados para produzir parecer favorável.
