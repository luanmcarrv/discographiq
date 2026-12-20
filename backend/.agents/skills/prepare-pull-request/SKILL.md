---
name: prepare-pull-request
description: Consolidar contexto aprovado, diff, evidências e revisão técnica em uma descrição de Pull Request para revisão humana.
---

# Preparar Pull Request

## Objetivo

Produzir uma descrição de PR aumentada, rastreável e baseada no estado observado do repositório. A descrição serve à revisão humana e não autoriza publicar ou abrir o PR.

## Contexto e referências

- Siga `.agents/workflows/prepare-pull-request/WORKFLOW.md` para a coleta e consolidação.
- Use `.agents/templates/pull-request-template.md` como estrutura de saída.
- Consulte SPEC, PLAN, EVIDENCE, REVIEW, ADRs e rules apenas quando forem relevantes ao diff.
- A skill `review-feature` orienta modalidade, achados e parecer quando houver revisão de feature. Não confunda esse parecer com aprovação humana.

## Regras

- O estado do código e do Git é a fonte do escopo implementado. Specs e ADRs registram intenção e decisões; não provam implementação.
- Distinga alterações da entrega, alterações preexistentes e alterações fora do escopo. Inclua alterações não rastreadas pertinentes na análise e não descarte nada.
- Identifique branch atual e destino. Use o destino somente se estiver sustentado por configuração ou contexto explícito; caso contrário marque-o como não confirmado.
- Registre aprovações somente quando houver registro humano explícito. `Draft`, parecer recomendado e aprovação de uma etapa não aprovam outras etapas.
- Registre testes, cobertura e validações apenas com resultados atuais observados e escopo identificável. Evidência histórica pode ser contextualizada como histórica.
- Para cobertura, reporte arquivos novos/alterados no escopo e resultados por arquivo disponíveis; explicite arquivos ausentes, falhas do verificador e lacunas de coleta.
- Achados precisam de evidência, impacto, recomendação e estado. Não marque como resolvido sem verificar a resolução no diff ou em evidência atual.
- Se houver conflito entre especificação, plano, ADR, rule e implementação, ou se faltar evidência essencial, descreva a pendência e não preencha a lacuna por inferência.
- Não faça commit, push, merge, publicação ou abertura do PR como parte da preparação. Não altere o código para tornar o diff mais conveniente.

## Saída

Entregue o título e a descrição preenchida com fontes rastreáveis, seguida das pendências que impedem afirmações confiáveis. Preserve itens não aplicáveis como “N/A” com motivo e deixe campos sem evidência como pendentes.
