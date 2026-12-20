# ADR 0002: Topologia dos projetos do backend

- **Status:** Accepted
- **Data:** 2026-12-19

## Contexto

O ADR 0001 aprovou a separação entre Presentation, Application, Domain e Infrastructure, deixando em aberto o número e o formato dos projetos. A primeira funcionalidade persistida requer regras de domínio, casos de uso, persistência e uma API HTTP, com fronteiras verificáveis no build.

## Decisão

Manter `src/Presentation/CoreApi` como Presentation e separar os projetos conforme as responsabilidades de cada camada:

- `src/Domain/DiscographIQ.Domain.csproj`: entidades e invariantes, sem dependências de outras camadas.
- `src/Application.Abstractions/DiscographIQ.Application.Abstractions.csproj`: contratos públicos de Commands, Queries e persistência; depende de Domain somente quando os contratos exigirem tipos de domínio.
- `src/Application/DiscographIQ.Application.csproj`: handlers e validação; depende de Application.Abstractions e Domain.
- `src/Infrastructure/DiscographIQ.Infrastructure.csproj`: persistência e integrações técnicas; implementa contratos de Application.Abstractions e depende dessa abstração e de Domain.
- `src/Presentation/CoreApi/DiscographIQ.Api.csproj`: controllers e composição; depende de Application, Application.Abstractions e Infrastructure.

A topologia será aplicada incrementalmente conforme as funcionalidades exigirem cada responsabilidade.

## Alternativas consideradas

- Um único projeto com pastas: menor custo inicial, mas sem enforcement de dependências.
- Um projeto por camada: maior clareza e isolamento das dependências, com custo estrutural moderado. Escolhido para suportar a direção arquitetural aprovada.
- Vertical slices: boa coesão por feature, mas não substitui as fronteiras de camada aprovadas para o backend.

## Consequências

- A solução terá cinco projetos de produção, incluindo o host existente: Domain, Application.Abstractions, Application, Infrastructure e Presentation.
- Contratos de Commands, Queries e repositório ficam em Application.Abstractions; seus handlers e validators ficam em Application. Infrastructure não vaza para domínio ou casos de uso.
- Novos projetos não devem ser criados sem necessidade de responsabilidade aprovada.

## Aprovação

- Accepted, 2026-12-19: responsável pelo produto aprovou a topologia de projetos separada por Presentation, Application, Domain e Infrastructure no plano técnico da feature de artistas.
- Accepted, 2026-12-20: responsável pelo produto aprovou a separação dos contratos de Commands e Queries em `Application.Abstractions`, mantendo handlers e validators em `Application`, conforme o padrão de diretórios apresentado. O contrato de repositório também reside em `Application.Abstractions`.
