---
name: create-repository
description: Definir e implementar persistência através de contrato de Application e adaptador de Infrastructure conforme ADRs e plano aprovados.
---

# Criar repositório

## Objetivo

Orientar a fronteira de persistência sem vazar detalhes de Infrastructure para Application ou Domain.

## Quando usar

Use quando um plano aprovado exigir nova leitura ou gravação persistente e os ADRs autorizarem a abordagem correspondente.

## Contexto necessário

- Casos de uso, requisitos de consistência e plano aprovados.
- Fronteiras de projeto e decisões de persistência aprovadas que se aplicam ao caso.

## Procedimento

1. Derive operações do repositório a partir dos casos de uso aprovados; não crie CRUD genérico por padrão.
2. Declare o contrato na Application usando tipos apropriados às fronteiras aprovadas.
3. Implemente o adaptador em Infrastructure com o contexto e tecnologia decididos nos ADRs/plano.
4. Mantenha translações, filtros, ordenação, paginação e contagem coerentes com os contratos; evite carregar dados antes do necessário.
5. Propague `CancellationToken` em operações de I/O.
6. Crie/ajuste configuração e migrations quando previstas no plano.
7. Teste contra o provedor real quando collation, SQL ou comportamento do provider afetar o resultado; confira também durabilidade e migrations conforme critérios aplicáveis.

## ADRs e rules aplicáveis

- `.agents/adrs/0001-direcao-arquitetural.md` e `.agents/adrs/0002-topologia-projetos-backend.md`.
- `.agents/adrs/0003-persistencia-e-consultas-de-artistas.md` é específico da feature de artistas; não adote suas escolhas automaticamente em outro domínio.
- Rules listadas abaixo, sem duplicar seu texto.

## Rules aplicáveis

- `.agents/rules/architecture-rule.md`
- `.agents/rules/domain-rule.md`
- `.agents/rules/cancellation-token-rule.md`
- `.agents/rules/testing-rule.md`
- Consulte os ADRs de topologia e persistência aplicáveis; não replique suas decisões nesta skill.

## Referências do projeto

- `src/Application.Abstractions/Repositories/IArtistRepository.cs`
- `src/Application.Abstractions/Repositories/ArtistRepositoryContracts.cs` (interface e tipo de página compartilhado)
- `src/Infrastructure/Persistence/DiscographIQDbContext.cs`
- `src/Infrastructure/Persistence/Configurations/ArtistConfiguration.cs`
- `src/Infrastructure/Persistence/Repositories/EfArtistRepository.cs`
- `src/Infrastructure/Persistence/Migrations/`
- `tests/Integration/Api/ArtistsApiTests.cs`

## Critérios de conclusão

- Contrato reside em Application.Abstractions e contém apenas operações necessárias aos casos de uso aprovados.
- Application/Domain não dependem de EF Core ou de detalhes concretos do banco.
- Implementação satisfaz filtros, ordenação, paginação e durabilidade definidos.
- Migrations e testes de persistência aplicáveis foram executados e verificados.
- A evidência de execução aplicável foi atualizada em `EVIDENCE.md`.

## Evite

- Repositório genérico sem necessidade concreta.
- Expor `IQueryable`, tipos do provider ou contexto EF através do contrato.
- Fazer filtro, ordenação ou paginação em memória sem justificativa aprovada.
- Escolher índice, collation, banco ou otimização fora do plano aprovado.
- Agrupar interface e modelos distintos somente para contornar métricas de cobertura.
