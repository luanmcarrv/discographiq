# Workflow: preparar Pull Request aumentado

## Objetivo

Consolidar contexto de negócio, decisões, escopo Git, evidências e revisão em uma descrição de PR pronta para revisão humana. Este workflow prepara conteúdo; não publica nem abre o PR.

## Procedimento

1. **Identifique branches.** Registre a branch atual e determine a branch de destino a partir de indicação explícita do usuário ou configuração/contexto verificável do repositório. A branch upstream da branch atual não é, por si só, prova do destino do PR. Se não for possível determinar a base, marque-a como não confirmada e solicite resolução antes de afirmar que o diff contra ela está completo.
2. **Registre o estado do Git.** Inspecione branch, upstream, HEAD, arquivos staged, unstaged, removidos, renomeados e não rastreados. Preserve todas as alterações; não faça reset, checkout destrutivo, limpeza ou descarte.
3. **Analise o diff.** Compare com a base confirmada e examine arquivos não rastreados relevantes. Identifique mudanças de código, documentação, configuração, migrations, dependências, testes e artefatos gerados. Relacione o que não aparece no diff quando for relevante para entender o estado de trabalho.
4. **Delimite o escopo.** Separe alterações da entrega, alterações preexistentes e alterações fora do escopo, registrando evidência e incerteza. Não atribua autoria com base apenas no diff. Se conjuntos independentes forem candidatos a PRs distintos, indique dependências, risco de mistura e recomendação; não reorganize a branch.
5. **Consulte contexto pertinente.** Leia os documentos de negócio, SPEC, PLAN, ADRs e rules aplicáveis. Use EVIDENCE e REVIEW para estado de validação e parecer. A intenção documentada não demonstra que o comportamento está implementado.
6. **Confirme aprovações.** Verifique registros explícitos de aprovação de especificação/plano e aprovação humana final quando aplicável. Registre ausências e estados pendentes. Um parecer técnico, estado `Implemented` ou aprovação de outra etapa não substitui a aprovação humana necessária.
7. **Verifique evidências atuais.** Examine comandos e resultados registrados e compare com arquivos de relatório disponíveis. Se for necessário executar uma validação para completar a preparação, registre o comando e o resultado observado; não altere código ou documentos de feature para fabricar evidência. Resultados antigos devem ser rotulados como históricos.
8. **Avalie cobertura por arquivo.** Use a configuração/verificador existente quando aplicável. Relacione escopo, resultado por arquivo, limite aplicável, arquivos sem dados e arquivos abaixo do limite. Se não houver coleta atual ou o verificador não estiver disponível, declare a limitação; não calcule nem estime valores.
9. **Consolide riscos e revisão.** Registre inconsistências entre diff e contexto, riscos, limitações, instruções manuais e achados com severidade, evidência, recomendação e estado. Preserve a identidade e modalidade da revisão. Ausência de revisão deve permanecer explícita.
10. **Use `$prepare-pull-request`.** Preencha `.agents/templates/pull-request-template.md` com afirmações sustentadas por fontes observáveis. Inclua links/caminhos e referências aos critérios de aceite. Deixe campos sem evidência como pendentes e marque N/A com justificativa.
11. **Entregue para revisão humana.** Apresente a descrição proposta, a recomendação de composição do PR e as pendências. Pare antes de commit, push, publicação ou abertura do PR; essas ações exigem autorização própria.

## Condições de parada ou ressalva

- Base de comparação incerta: não declarar o diff completo nem o destino confirmado.
- Alterações preexistentes que não podem ser atribuídas com segurança: listá-las separadamente e limitar as conclusões de escopo.
- Conflito de contexto ou aprovação necessária ausente: registrar como bloqueio/pendência, sem resolver por inferência.
- Teste, cobertura ou revisão sem resultado atual: declarar não verificado, mesmo que existam resultados históricos.
- Arquivos de outra área do produto ou artefatos gerados: indicar se estão fora do PR proposto, sem removê-los.

## Saída

- Título e descrição de PR conforme o template.
- Base e escopo observados, com alterações preexistentes e fora do escopo discriminadas.
- Evidências e fontes usadas, incluindo limitações.
- Recomendação de PR único ou separado quando houver mais de um conjunto de mudanças.
- Pendências que o revisor humano precisa resolver.
