# Contexto de negócio: catálogo musical

## Conceitos

- **Artista:** banda ou músico individual.
- **Discografia:** conjunto de lançamentos associados a um artista.
- **Lançamento:** obra publicada, como álbum, EP ou single.
- **Edição:** versão específica de um lançamento.
- **Música:** composição musical.
- **Gravação:** registro de uma interpretação musical.
- **Faixa:** ocorrência de uma gravação em uma edição.
- **Faixa bônus:** faixa adicional presente em determinada edição.
- **Metadados:** informações descritivas sobre o catálogo.

Estas são definições conceituais. Não as transforme automaticamente em entidades, tabelas, coleções ou modelos de persistência. A modelagem técnica depende de especificação e decisão arquitetural próprias.

## Decisões pendentes

- Regras de duplicidade para artistas, lançamentos, músicas, gravações e faixas.
- Representação de colaborações e relações entre artistas.
- Identificadores externos e sua unicidade.
- Política e fluxo de importação de metadados.
- Precedência entre metadados informados manualmente e fontes importadas.

Não escolha uma regra para esses pontos sem validação humana na especificação pertinente.
