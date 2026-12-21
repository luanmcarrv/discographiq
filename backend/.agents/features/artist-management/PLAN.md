# Plano técnico: cadastro e consulta de artistas

- **Status:** Approved
- **Responsável pela aprovação:** Responsável pelo produto
- **Data:** 2026-12-19

## Referências

- Feature aprovada: [SPEC.md](SPEC.md)
- Especificação de negócio: [artist-management.md](../../business-specs/artist-management.md)
- ADRs: [0001](../../adrs/0001-direcao-arquitetural.md), [0002](../../adrs/0002-topologia-projetos-backend.md), [0003](../../adrs/0003-persistencia-e-consultas-de-artistas.md)
- Regras: arquitetura, domínio, segurança, testes, CancellationToken e aprovação/escopo.

## Diagnóstico confirmado

- Solução inicial com um projeto `src/Presentation/CoreApi/DiscographIQ.Api.csproj` targeting `net11.0`.
- SDK instalado: 11.0.101 (global.json); runtimes .NET e ASP.NET Core 11.0.1.
- Dependência existente direta: `Microsoft.AspNetCore.OpenApi` 11.0.1; transitiva: `Microsoft.OpenApi` 3.11.0.
- Nenhuma persistência, camadas separadas, autenticação ou testes configurados.
- O `project.assets.json` do host estava versionado e impedia o restore incremental de reconhecer as novas referências; foi removido do controle de versão e passa a ser regenerado sob o `.gitignore`.
- Docker 29.9.3 e Docker Compose 5.7.1 instalados e daemon acessível.

## Decisões aprovadas

- Projetos separados para Presentation, Application, Domain e Infrastructure; controllers ASP.NET Core.
- PostgreSQL com EF Core/Npgsql; migrations e `DiscographIQDbContext` evolutivo.
- Commands e Queries com handlers diretos por DI, sem Mediator/MediatR.
- FluentValidation na Application e invariantes protegidas no domínio, com regras compartilhadas para evitar divergência.
- Repositório específico de artistas.
- xUnit, `WebApplicationFactory`, Testcontainers, Coverlet, ReportGenerator e Docker Compose.
- Gerenciamento centralizado de versões de pacotes.
- ADRs 0002 e 0003 aceitos.

## Dependências propostas e compatibilidade

- Target/API: .NET 11 (`net11.0`), SDK 11.0.101.
- EF Core e `Microsoft.EntityFrameworkCore.Design`: 11.0.1; Npgsql EF provider: 11.0.0, série compatível com EF Core 11.
- `Microsoft.EntityFrameworkCore.Relational`: 11.0.1, alinhado ao EF Core.
- FluentValidation: 12.2.0.
- `Microsoft.AspNetCore.Mvc.Testing`: 11.0.1.
- xUnit: `xunit.v3.mtp-off` 4.0.4, `xunit.runner.visualstudio` 4.0.2, `Microsoft.NET.Test.Sdk` 18.13.0.
- Testcontainers PostgreSQL: 4.17.0.
- `coverlet.collector`: 10.1.1 via VSTest; ReportGenerator local tool: 5.6.3.
- `dotnet-ef`: ferramenta local 11.0.1.
- PostgreSQL local: imagem `postgres:18.7-bookworm`.

As versões foram restauradas e resolvidas no SDK instalado. A compatibilidade entre target `net11.0`, EF Core 11.0.1, Npgsql provider 11.0.0, VSTest 18.13.0, xUnit v3 via runner VSTest e Coverlet collector 10.1.1 foi confirmada por restore/build e execução das suites. Licenças declaradas nos metadados NuGet locais: MIT (EF Core, ferramentas Microsoft, ASP.NET Core OpenAPI/MVC Testing, Test SDK, Testcontainers e Coverlet), PostgreSQL License (Npgsql EF provider), Apache-2.0 (FluentValidation, xUnit e ReportGenerator). A imagem PostgreSQL usa PostgreSQL License. A relação é informativa e não substitui revisão formal de licenças do produto.

As versões resolvidas não exigiram mudança material do plano. Mudanças incompatíveis em futuras atualizações devem passar por nova avaliação e aprovação.

## Modelo, casos de uso e validação

- `Artist` com Guid gerado no backend, nome normalizado, tipo, país, ano de início e descrição; fábrica encapsula invariantes, sem setters públicos.
- Contratos `CreateArtistCommand`, `GetArtistByIdQuery` e `BrowseArtistsQuery` em `src/Application.Abstractions/Commands` e `src/Application.Abstractions/Queries`; handlers e validators em arquivos separados sob `src/Application/Artists/Commands` e `src/Application/Artists/Queries`.
- Valores de tipo HTTP mapeados explicitamente entre `band`/`soloArtist` e enum do domínio; nunca expor números.
- Aplicação usa `TimeProvider` para ano UTC. Constantes de limites ficam em um único local compartilhado entre validação da Application e invariantes de domínio, evitando cópias divergentes.
- Erros de validação da Application são convertidos para Problem Details por campo sem alterar nomes de campo/códigos do contrato HTTP.

## Persistência, consulta e paginação

- `DiscographIQDbContext` em Infrastructure, preparado para DbSets futuros sem criar agregados fora do escopo.
- `IArtistRepository` e `ArtistPage<T>` em Application.Abstractions; implementação EF específica na Infrastructure. A interface co-localiza-se com o tipo executável associado para permitir cobertura verificável sem exclusões.
- PostgreSQL UUID como PK; sem unicidade por nome.
- Migration habilita `unaccent`, cria collation ICU pt-BR, campos/limites e índice composto de ordenação.
- A expressão do índice e a consulta usam a mesma collation explícita: `Name COLLATE <collation pt-BR>, Id`; validar o plano/resultado contra PostgreSQL real.
- Pesquisa usa `unaccent`/`ILIKE`, com `%`, `_` e `\\` escapados para pesquisa literal; consulta e contagem são executadas no banco.
- Paginação usa page a partir de 1, pageSize 1..100 e defaults 1/20. Validar números antes do cálculo; calcular offset em `long` checked e retornar 400 se não representável. Página válida além do fim retorna coleção vazia.
- Retornar `items`, `page`, `pageSize`, `totalItems`, `totalPages`; leituras sem mutação.

## HTTP

- `ArtistsController`: `POST /api/artists`, `GET /api/artists/{artistId}` e `GET /api/artists` com `search`, `page`, `pageSize`.
- DTOs request/response/page; 201 + Location, 200, 400, 404 e erros internos genéricos conforme SPEC.
- Problem Details com erros por campo; exception handler não expõe detalhes internos.
- API e banco limitados a uso local; porta do PostgreSQL bind em `127.0.0.1`; sem autenticação nesta feature.

## Testes e cobertura

- Domain unit: invariantes, Unicode UTF-16, normalização, tipo, ano controlado e Guid imutável.
- Application unit: handlers, validators, repositório fake, resultados/erros e CancellationToken.
- API/Infrastructure integration: `WebApplicationFactory` + Testcontainers PostgreSQL real; migrations, pesquisa, literalidade de caracteres especiais, casing/acentos, ordenação pt-BR + Guid, paginação, overflow e Problem Details.
- Durabilidade: cadastrar usando uma instância da API, descartar e recriar `WebApplicationFactory` mantendo o mesmo container/banco, consultar pelo Guid e verificar os dados.
- Cobertura: usar um diretório de execução novo para as três suites; o verificador agrega a união de linhas por arquivo, produz Cobertura deduplicado e falha para arquivo de produção ausente; ReportGenerator recebe esse agregado de escopo sem exclusões de arquivos de produção. Nenhum arquivo de produção é excluído sem aprovação humana.
- Executar `dotnet tool restore` antes de `dotnet ef`/ReportGenerator. Invocar `dotnet tool run dotnet-ef ...` e `dotnet tool run reportgenerator ...` pelo manifesto local versionado.

## Riscos e mitigação

- ICU/locale pode variar entre imagens: fixar imagem 18.7 e testar nomes acentuados e empates no PostgreSQL real.
- Busca substring pode varrer tabela: medir antes de adicionar índice trigram/coluna derivada.
- Mudança concorrente entre contagem e página: contrato só garante estabilidade para mesmo conjunto; usar ordenação total por nome+Guid.
- Sem autenticação: bind local e nenhum perfil público/container da API.
- Cobertura por arquivo: verificar entradas ausentes explicitamente, relatório novo por execução e soma por arquivo sem duplicar linhas.

## Arquivos previstos

- Alterar `DiscographIQ.slnx`, `src/Presentation/CoreApi/DiscographIQ.Api.csproj`, `Program.cs`, `.http`.
- Criar `Directory.Packages.props`, `.config/dotnet-tools.json`, `compose.yaml`, `.env.example`, `.gitignore`; remover o cache gerado de restore versionado do host API.
- Criar projetos Domain, Application.Abstractions, Application e Infrastructure, migrations e arquivos de API para controller/DTOs.
- Criar testes Domain, Application e API/Infrastructure integration.
- Criar verificador de cobertura por arquivo em `scripts/`; interfaces sem linhas executáveis ficam junto ao contrato executável correspondente, sem ocultar arquivos ausentes do relatório.
- Registrar ADRs 0002 e 0003.

## Sequência

1. Registrar decisões e plano aprovado; montar solução, projetos, package/tool manifests.
2. Restaurar e confirmar versões/compatibilidade efetivamente resolvidas.
3. Implementar domínio e testes unitários.
4. Implementar Application, Commands/Queries, validators e testes.
5. Implementar EF/PostgreSQL, migration, collation, índice e Compose.
6. Implementar controller/DTO/error handling e testes integrados, incluindo durabilidade com nova instância da aplicação.
7. Restaurar ferramentas locais, executar build, suites, migration, relatório novo e regra de 80% por arquivo.
8. Revisar diff e critérios; não declarar conclusão com qualquer verificação obrigatória pendente.

## Validações planejadas

`dotnet tool restore`; `dotnet restore`; `dotnet list package --include-transitive`; `dotnet build`; `docker compose config`; migrations `has-pending-model-changes` e `database update`; `dotnet test` separado para unit e integration com Coverlet; ReportGenerator; script de cobertura por arquivo; smoke HTTP local.

## Histórico de aprovação do plano

- Approved, 2026-12-19: aprovação original do plano técnico pelo responsável pelo produto; este registro permanece inalterado.
- Approved, 2026-12-20: aprovação posterior pelo responsável pelo produto da separação dos contratos de Commands e Queries em `Application.Abstractions`, mantendo handlers e validators em `Application`; o contrato de repositório também reside em `Application.Abstractions`, conforme registrado no ADR 0002.
