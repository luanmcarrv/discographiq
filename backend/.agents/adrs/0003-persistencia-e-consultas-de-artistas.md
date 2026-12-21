# ADR 0003: Persistência e consultas de artistas

- **Status:** Accepted
- **Data:** 2026-12-19

## Contexto

A feature de artistas requer retenção após reinicialização, pesquisa por trecho sem distinção de caixa/acentuação, ordenação pt-BR estável e paginação. O ADR 0001 não escolheu tecnologia de persistência.

## Decisão

- Utilizar PostgreSQL com Entity Framework Core e o provider Npgsql.
- Usar `DiscographIQDbContext`, migrations versionadas e repositório específico para artistas.
- Utilizar `unaccent` com comparação `ILIKE` para pesquisa por trecho; escapar caracteres de padrão para preservar busca literal.
- Utilizar collation ICU `pt-BR` para ordenação primária e Guid crescente como desempate.
- Executar PostgreSQL localmente por Docker Compose, com a porta do banco limitada ao loopback.
- Começar sem índice de pesquisa por substring; avaliar otimização adicional com evidência de desempenho.

## Alternativas consideradas

- SQLite: menor operação local, mas não reproduz a collation ICU e os recursos PostgreSQL necessários para validar a semântica de busca e ordenação.
- Filtrar ou ordenar em memória: não permite paginação correta sem carregar todos os resultados.
- Coluna normalizada com índice especializado: pode reduzir custo de busca, mas adiciona estado derivado e manutenção; fica para avaliação após medição.

## Consequências

- Testes de persistência, busca, collation e paginação devem executar contra PostgreSQL real.
- Migrations devem criar a extensão, a collation e um índice de ordenação compatível com a expressão de ordenação consultada.
- Alterações futuras de versão/ICU podem alterar a ordem; os testes de contrato devem detectar mudanças.
- O banco não deve ser exposto publicamente no ambiente local.

## Aprovação

- Accepted, 2026-12-19: responsável pelo produto aprovou PostgreSQL, EF Core/Npgsql, `DiscographIQDbContext`, migrations, `unaccent`/`ILIKE`, collation ICU pt-BR, desempate por Guid e execução local via Docker Compose no plano técnico da feature de artistas.
