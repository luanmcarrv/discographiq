# Evidências: cadastro e consulta de artistas

Esta é a evidência da execução atual em 20/12/2026. Resultados históricos continuam em SPEC.md; este registro corresponde ao estado local verificado abaixo.

## Estado avaliado

- **Data/hora e fuso:** 2026-12-20, aproximadamente 20:44–20:46 America/Sao_Paulo (UTC-03:00)
- **Base/revisão:** branch `lc/setup-ai-agents`, HEAD `4140a194478d6ad136ddbffdbc92b60c36f0d2f5`; estado staged e working tree local, comparado para escopo com `origin/main` (`454b38dfc8197bd54f372443678520c1b4bb03e5`).
- **Escopo:** feature de artistas no backend, suites Domain/Application/API integration, migration inicial e cobertura de arquivos de produção em `src/`.
- **Ambiente relevante:** .NET SDK 11.0.101, Linux x64; Docker Server 29.9.3. Testes integrados usaram a infraestrutura configurada pela suite com Testcontainers.

## Validações executadas

| Comando/ação | Estado | Resultado observado | Escopo/observações |
| --- | --- | --- | --- |
| `dotnet tool restore` | Aprovado | Ferramentas `dotnet-ef` 11.0.1 e ReportGenerator 5.6.3 restauradas. | Manifesto local `.config/dotnet-tools.json`. |
| `dotnet restore DiscographIQ.slnx` | Aprovado | Projetos estavam atualizados; restore terminou sem erro. | Solução backend. |
| `dotnet build DiscographIQ.slnx --no-restore` | Aprovado | Build succeeded; 0 warnings e 0 errors. | Todos os projetos da solução. |
| `dotnet test tests/Unit/Domain/DiscographIQ.Domain.Tests.csproj --no-build --collect:"XPlat Code Coverage" --results-directory .artifacts/pr-validation/domain` | Aprovado | 16 aprovados, 0 falhas, 0 ignorados. | Suite Domain. |
| `dotnet test tests/Unit/Application/DiscographIQ.Application.Tests.csproj --no-build --collect:"XPlat Code Coverage" --results-directory .artifacts/pr-validation/application` | Aprovado | 14 aprovados, 0 falhas, 0 ignorados. | Suite Application. |
| `dotnet test tests/Integration/Api/DiscographIQ.Api.IntegrationTests.csproj --no-build --collect:"XPlat Code Coverage" --results-directory .artifacts/pr-validation/integration` | Aprovado | 7 aprovados, 0 falhas, 0 ignorados. | Suite API/Infrastructure integration. |
| `python3 scripts/verify_per_file_coverage.py --repo-root . --report-root .artifacts/pr-validation --threshold 80` | Aprovado | 3 relatórios agregados; 26 arquivos de produção; nenhum ausente ou abaixo do limite. Todos os arquivos: 100%; 516/516 linhas. | Resultado detalhado na seção seguinte. |
| `dotnet tool run reportgenerator -reports:.artifacts/pr-validation/coverage-merged.cobertura.xml -targetdir:.artifacts/pr-validation/report -reporttypes:HtmlSummary` | Aprovado | `summary.html` gerado. | Agregado produzido pelo verificador na execução atual. |
| `POSTGRES_DB=discographiq POSTGRES_USER=discographiq POSTGRES_PASSWORD=local-validation-only docker compose config --quiet` | Aprovado | Configuração Compose válida. | Variáveis temporárias de validação, sem criar `.env` ou alterar configuração local. |
| `dotnet tool run dotnet-ef migrations has-pending-model-changes --project src/Infrastructure/DiscographIQ.Infrastructure.csproj --startup-project src/Presentation/CoreApi/DiscographIQ.Api.csproj` | Aprovado | “No changes have been made to the model since the last migration.” | Nenhuma atualização de banco foi executada. |
| `docker compose config --quiet` sem variáveis | Falhou | Compose reportou variáveis obrigatórias ausentes. | Reexecutado com variáveis temporárias acima; a execução corrigida passou. |
| `git diff --cached --check` | Aprovado | Nenhum whitespace problem no conteúdo staged. | Verificação do index atual. |
| `git diff --check` antes de retirar `bin/obj` do rastreamento | Falhou | Espaços finais em sete propriedades vazias de `src/Presentation/CoreApi/obj/Debug/net11.0/DiscographIQ.Api.GeneratedMSBuildEditorConfig.editorconfig`. | Arquivo gerado que era rastreado; os arquivos locais foram preservados. |
| `git diff --check` após retirar `bin/obj` do rastreamento | Aprovado | Nenhum erro de whitespace no diff de trabalho. | Estado final do candidato, depois de remover os artefatos gerados do index. |

## Cobertura por arquivo

- **Coleta:** Coverlet `XPlat Code Coverage`, suites Domain, Application e Integration; relatórios novos em `.artifacts/pr-validation/{domain,application,integration}/`.
- **Verificador:** `scripts/verify_per_file_coverage.py`, limite de 80%; aprovado para 26 arquivos de produção.
- **Agregado deduplicado:** 516/516 linhas cobertas (100%).
- **Arquivos ausentes/abaixo do limite:** nenhum.

| Arquivo | Linhas cobertas |
| --- | ---: |
| `src/Application.Abstractions/Commands/Artists/CreateArtist/CreateArtistCommand.cs` | 6/6 (100%) |
| `src/Application.Abstractions/Queries/Artists/BrowseArtists/BrowseArtistsQuery.cs` | 1/1 (100%) |
| `src/Application.Abstractions/Queries/Artists/GetArtistById/GetArtistByIdQuery.cs` | 1/1 (100%) |
| `src/Application.Abstractions/Repositories/ArtistRepositoryContracts.cs` | 6/6 (100%) |
| `src/Application/Artists/Commands/CreateArtist/CreateArtistCommandHandler.cs` | 20/20 (100%) |
| `src/Application/Artists/Commands/CreateArtist/CreateArtistCommandValidator.cs` | 29/29 (100%) |
| `src/Application/Artists/Queries/BrowseArtists/BrowseArtistsQueryHandler.cs` | 8/8 (100%) |
| `src/Application/Artists/Queries/BrowseArtists/BrowseArtistsQueryValidator.cs` | 13/13 (100%) |
| `src/Application/Artists/Queries/GetArtistById/GetArtistByIdQueryHandler.cs` | 2/2 (100%) |
| `src/Domain/Artists/Artist.cs` | 51/51 (100%) |
| `src/Domain/Artists/ArtistRuleViolationException.cs` | 2/2 (100%) |
| `src/Domain/Artists/ArtistRules.cs` | 1/1 (100%) |
| `src/Domain/Artists/ArtistType.cs` | 18/18 (100%) |
| `src/Infrastructure/Persistence/Configurations/ArtistConfiguration.cs` | 32/32 (100%) |
| `src/Infrastructure/Persistence/DiscographIQDbContext.cs` | 7/7 (100%) |
| `src/Infrastructure/Persistence/DiscographIQDbContextFactory.cs` | 8/8 (100%) |
| `src/Infrastructure/Persistence/Migrations/20261219200553_InitialArtistCatalog.Designer.cs` | 48/48 (100%) |
| `src/Infrastructure/Persistence/Migrations/20261219200553_InitialArtistCatalog.cs` | 33/33 (100%) |
| `src/Infrastructure/Persistence/Migrations/DiscographIQDbContextModelSnapshot.cs` | 49/49 (100%) |
| `src/Infrastructure/Persistence/Repositories/EfArtistRepository.cs` | 33/33 (100%) |
| `src/Presentation/CoreApi/Contracts/Artists/ArtistPageResponse.cs` | 12/12 (100%) |
| `src/Presentation/CoreApi/Contracts/Artists/ArtistResponse.cs` | 14/14 (100%) |
| `src/Presentation/CoreApi/Contracts/Artists/CreateArtistRequest.cs` | 6/6 (100%) |
| `src/Presentation/CoreApi/Controllers/ArtistsController.cs` | 28/28 (100%) |
| `src/Presentation/CoreApi/Errors/ApiExceptionHandler.cs` | 54/54 (100%) |
| `src/Presentation/CoreApi/Program.cs` | 34/34 (100%) |

## Limitações e pendências

- Não foi executado smoke test HTTP manual separado; os contratos HTTP foram cobertos pela suite de integração.
- Não foi executado `database update` contra uma instância local persistente; foi verificada a ausência de mudanças de modelo pendentes, e a suite integrada passou.
- `git diff --check` continua apontando whitespace em arquivo gerado rastreado, conforme detalhado acima.
- A revisão independente anterior é registrada separadamente em `REVIEW.md`; esta coleta não é uma revisão independente.

## Atualizações de evidência

Este registro documenta a coleta executada em 20/12/2026. Os artefatos da execução estão sob `.artifacts/pr-validation/` e são ignorados pelo Git; resultados históricos e aprovações em SPEC.md e PLAN.md foram preservados.
