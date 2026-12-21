# Workflow: revisar feature

## Objetivo

Orquestrar uma revisão rastreável de feature e entregar parecer para aprovação humana.

## Preparação e independência

1. Leia SPEC, PLAN, EVIDENCE, diff e código/testes pertinentes; consulte apenas ADRs e rules aplicáveis.
2. Estabeleça base e escopo. Diferencie alterações da tarefa de alterações preexistentes e identifique arquivos alterados, novos e fora do plano.
3. Registre implementador e revisor. Marque **autorrevisão** se quem revisa é o agente implementador. Marque **revisão independente** somente se revisor pessoa/agente distinto do implementador examina o trabalho. Uma autorrevisão não se torna independente por usar outra sessão ou checklist. Se revisor independente não está disponível, declare a limitação.

## Revisão

4. **Aderência à SPEC:** mapeie os critérios relevantes a implementação e evidência observável; identifique requisitos não implementados, divergências ou mudanças sem respaldo.
5. **Arquitetura:** verifique fronteiras, dependências e decisões contra ADRs e rules aplicáveis. Não considere ADR intenção como evidência de código e não proponha tecnologia não aprovada.
6. **Código:** examine responsabilidades, fluxo, erros, segurança, cancelamento e manutenção conforme o risco e a área afetada.
7. **Testes:** confira se os critérios estão cobertos na camada adequada e se suites necessárias foram realmente executadas. Requisitos de HTTP/provider precisam de evidência de integração pertinente.
8. **Cobertura por arquivo:** quando aplicável e configurada, examine a execução atual do verificador `scripts/verify_per_file_coverage.py`; confira limite, arquivos ausentes e escopo. Não crie scripts, hooks ou automações.
9. **Consistência documental:** compare código, ADRs/rules, SPEC, PLAN e EVIDENCE. Confira links e referências; preserve históricos de aprovação e não reutilize resultados antigos como evidência atual.
10. **Escopo:** confronte diff e arquivos não rastreados com o plano aprovado; discrimine alterações preexistentes. Mudança material não aprovada é achado e pode exigir interrupção do trabalho dependente.

## Classificação e parecer

11. Registre achados em `.agents/templates/feature-review-template.md` ou formato equivalente em `REVIEW.md`, com categoria, localização/evidência, impacto, recomendação e estado. Classifique severidade assim: **bloqueador** impede validação/aprovação ou viola requisito essencial; **alta** representa falha relevante de requisito, segurança, integridade ou arquitetura; **média** tem impacto delimitado e requer correção ou decisão antes do fechamento conforme risco; **baixa** é melhoria de impacto reduzido sem bloquear aceite. Justifique níveis não óbvios. Agrupe duplicatas e mantenha detalhe proporcional; registre explicitamente “nenhum achado” quando for o caso.
12. Dê parecer recomendado, recomendado após correções ou não recomendado. Declare limites de evidência/revisão e nunca apresente recomendação como aprovação humana.
13. Atualize `REVIEW.md` preservando registros anteriores pertinentes. Revisão após correção deve indicar o que foi reavaliado. A aprovação humana permanece sob responsabilidade humana conforme `.agents/rules/scope-and-approval-rule.md`.

## Saída

- Identificação e modalidade de revisão explícitas.
- Resultados das dimensões aplicáveis: aderência, arquitetura, código, testes, cobertura, documentação e escopo.
- Achados classificados e parecer fundamentado, com limitações.
- Nenhuma declaração de validação sem resultado observado em EVIDENCE.
