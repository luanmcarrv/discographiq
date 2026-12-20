# <título do Pull Request>

## Contexto e objetivo de negócio

<Qual necessidade de negócio esta entrega atende e qual resultado esperado?>

## Especificações relacionadas

- <SPEC/bug/business spec e estado registrado>
- <critérios de aceite cobertos ou pendentes>

## Escopo implementado

- <comportamentos/alterações confirmados pelo diff>
- **Base e branches:** <branch de origem, destino confirmado ou não confirmado, referência comparada>
- **Alterações preexistentes ou fora do escopo:** <itens e tratamento proposto; não afirmar que foram removidos>

## Alterações técnicas

- <componentes, contratos, configuração e comportamento alterados>
- **ADRs e decisões:** <referências e relação com a implementação>
- **Dependências adicionadas/alteradas:** <pacotes e versões, ou nenhuma>
- **Banco de dados e migrations:** <mudanças e efeito operacional, ou N/A com motivo>

## Rastreabilidade dos critérios de aceite

| Critério | Implementação/evidência | Estado |
| --- | --- | --- |
| <critério da SPEC> | <caminho, teste ou observação verificável> | Atendido / Pendente / Não verificado |

## Testes e validações

| Comando/ação | Resultado observado | Escopo e referência da evidência |
| --- | --- | --- |
| `<comando executado>` | <resultado atual; não usar resultado presumido> | <suite, EVIDENCE ou saída observada> |

### Cobertura por arquivo

<Execução e verificador usados; tabela/relatório por arquivo no escopo; limite aplicável; arquivos ausentes ou abaixo do limite. Se não houver resultado atual, declarar “Não verificada” e explicar.>

## Revisão técnica

- **Revisor e modalidade:** <identidade/função; autorrevisão ou revisão independente>
- **Parecer registrado:** <recomendação e referência a REVIEW.md, ou não realizada>
- **Achados e resoluções:** <ID, severidade, evidência, resolução verificada e estado; escrever “Nenhum achado” apenas se revisão observável sustentar isso>

## Riscos e limitações

- <risco, impacto e mitigação/limitação; ou nenhum identificado com base na revisão realizada>

## Validação manual

1. <passo reproduzível, dados/ambiente necessários e resultado esperado>

## Checklist de revisão humana

- [ ] Objetivo e escopo correspondem às mudanças propostas.
- [ ] Especificações, decisões e aprovações citadas estão corretas.
- [ ] Evidências de testes e cobertura são atuais e suficientes.
- [ ] Achados e limitações foram considerados.
- [ ] Dependências, migrations e instruções manuais foram revisadas.
- [ ] Alterações preexistentes e arquivos fora do escopo têm tratamento acordado.
- [ ] Aprovação humana final registrada antes de considerar a entrega encerrada.
