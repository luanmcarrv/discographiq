---
name: create-query
description: Implementar uma consulta sem efeitos colaterais com Query, Handler e Validator em arquivos separados.
---

# Criar Query

## Objetivo

Orientar consultas de aplicação com parâmetros e resultados claros, sem alterar estado.

## Quando usar

Use quando a SPEC e o plano aprovados incluírem consulta individual, listagem, pesquisa ou paginação.

## Contexto necessário

- Requisitos aprovados para resultado, filtros, erros e comportamento sem efeitos colaterais.
- Plano aprovado, contrato de persistência e semântica do provider se relevantes.

## Procedimento

1. Confirme resultado, filtros, ordenação, paginação e erros na SPEC e no plano.
2. Crie o contrato em `Application.Abstractions/Queries/<Feature>/<UseCase>/` e handler/validator em `Application/Queries/<Feature>/<UseCase>/`, separado de `Commands`.
3. Mantenha `XQuery.cs`, `XQueryHandler.cs` e, quando aplicável, `XQueryValidator.cs` em arquivos distintos.
4. Valide parâmetros na Application; mantenha a consulta sem efeitos colaterais.
5. Delegue leitura ao contrato de persistência e propague `CancellationToken`.
6. Garanta que filtro, ordenação, contagem e paginação sejam executados no local definido pelo plano, sem materialização prematura.
7. Teste resultados vazios, limites, desempates e semânticas específicas do provedor quando exigido.

## ADRs e rules aplicáveis

- `.agents/adrs/0001-direcao-arquitetural.md` e `.agents/adrs/0002-topologia-projetos-backend.md`.
- ADR 0003 só se a consulta estiver no escopo de persistência e pesquisa de artistas; não aplicar PostgreSQL/ICU a outras features por analogia.
- Rules abaixo para arquitetura, domínio, cancelamento e testes.

## Rules aplicáveis

- `.agents/rules/architecture-rule.md`
- `.agents/rules/domain-rule.md`
- `.agents/rules/cancellation-token-rule.md`
- `.agents/rules/testing-rule.md`

## Referências do projeto

- `src/Application.Abstractions/Queries/Artists/BrowseArtists/BrowseArtistsQuery.cs`
- `src/Application/Artists/Queries/BrowseArtists/BrowseArtistsQueryHandler.cs`
- `src/Application/Artists/Queries/BrowseArtists/BrowseArtistsQueryValidator.cs`
- `src/Application.Abstractions/Queries/Artists/GetArtistById/GetArtistByIdQuery.cs`
- `src/Application/Artists/Queries/GetArtistById/GetArtistByIdQueryHandler.cs`
- `src/Infrastructure/Persistence/Repositories/EfArtistRepository.cs`
- `tests/Integration/Api/ArtistsApiTests.cs`

## Critérios de conclusão

- Query, Handler e Validator aplicável estão em arquivos distintos; contrato fica em Application.Abstractions e implementação em Application, ambos sob `Queries`.
- A consulta não altera estado e mantém filtros/ordenação/paginação definidos.
- Os testes demonstram os resultados e casos de borda declarados nos critérios de aceite.
- Semântica de banco é validada no banco/provedor aprovado quando necessário.
- Validações realizadas e resultados estão registrados em `EVIDENCE.md` quando aplicável.

## Evite

- Colocar tipos de Query e Handler no mesmo arquivo.
- Misturar consultas com operações de escrita.
- Paginar em memória uma consulta que deveria ser executada no banco.
- Assumir que ordenação, collation ou busca de um provedor é equivalente a outro.
- Promover parâmetros específicos de uma consulta a regra universal de domínio.
