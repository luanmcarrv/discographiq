# Workflow: implementar especificação aprovada

## Objetivo

Executar uma feature ou correção depois da aprovação da especificação e do plano técnico.

## Sequência

1. Confirme que a especificação está em `Approved` e que seus critérios de aceite e decisões necessárias estão claros. Se houver conflito ou lacuna bloqueante, pare e peça esclarecimento.
2. Consulte os contextos, rules, ADRs e skills aplicáveis. Verifique o estado real do código e das dependências.
3. Elabore um plano técnico limitado ao escopo aprovado e apresente-o para aprovação humana. Não implemente antes da aprovação explícita do plano.
4. Após a aprovação do plano, execute as alterações previstas sem solicitar aprovação para cada alteração individual. Se for necessária mudança significativa de escopo, pare e solicite aprovação.
5. Implemente testes adequados aos critérios de aceite e aplique a policy de cobertura quando as ferramentas estiverem configuradas.
6. Revise o diff e os resultados observados. Não declare validações que não executou.
7. Atualize a especificação para `Implemented` quando os critérios de aceite e verificações aplicáveis estiverem concluídos. Apresente a entrega para aprovação humana final.

O status `Implemented` registra execução concluída; não substitui a aprovação humana final da entrega.
