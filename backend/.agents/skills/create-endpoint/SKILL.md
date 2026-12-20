---
name: create-endpoint
description: Expor caso de uso aprovado via HTTP com controller, DTOs, códigos de status e tratamento de erros coerentes com a SPEC.
---

# Criar endpoint

## Objetivo

Orientar a camada HTTP para que traduza o protocolo em chamadas de Application e respostas verificáveis.

## Quando usar

Use quando uma SPEC e um plano aprovados incluírem contrato HTTP. Não use para definir rotas ou códigos de status sem aprovação.

## Contexto necessário

- SPEC/PLAN aprovados com rotas, payloads, erros, status e requisitos de exposição.
- Casos de uso de Application e composição atual do host.

## Procedimento

1. Extraia rota, método, parâmetros, payloads, status e erros da SPEC aprovada.
2. Crie ou ajuste controller em Presentation e DTOs de request/response em diretório próprio de contratos.
3. Faça binding e tradução entre DTO e Command/Query; mantenha regras de negócio fora do controller.
4. Propague `CancellationToken` ao caso de uso.
5. Mapeie validação e falhas para o formato aprovado; respostas internas não devem expor detalhes técnicos.
6. Teste HTTP com os mecanismos aprovados, incluindo status, corpo, headers, `Location`, identificadores inválidos e erros.

## ADRs e rules aplicáveis

- `.agents/adrs/0001-direcao-arquitetural.md`, `.agents/adrs/0002-topologia-projetos-backend.md` e rules listadas abaixo.
- ADR 0003 apenas quando a atividade também envolver persistência de artistas; não é decisão geral de API.

## Rules aplicáveis

- `.agents/rules/architecture-rule.md`
- `.agents/rules/security-rule.md`
- `.agents/rules/cancellation-token-rule.md`
- `.agents/rules/testing-rule.md`
- `.agents/rules/scope-and-approval-rule.md`

## Referências do projeto

- `src/Presentation/CoreApi/Controllers/ArtistsController.cs`
- `src/Presentation/CoreApi/Contracts/Artists/CreateArtistRequest.cs`
- `src/Presentation/CoreApi/Contracts/Artists/ArtistResponse.cs`
- `src/Presentation/CoreApi/Contracts/Artists/ArtistPageResponse.cs`
- `src/Presentation/CoreApi/Errors/ApiExceptionHandler.cs`
- `tests/Integration/Api/ArtistsApiTests.cs`

## Critérios de conclusão

- Contrato HTTP corresponde à SPEC aprovada e não contém decisões inventadas.
- Controller delega casos de uso e não contém regras de domínio ou persistência.
- DTOs expõem somente dados de contrato e os erros seguem o padrão aprovado.
- Testes verificam comportamento observável, incluindo conteúdo de headers e proteção contra detalhes internos.
- Resultados de validação HTTP executados foram registrados em `EVIDENCE.md` quando aplicável.

## Evite

- Implementar regras de negócio ou consultas diretamente no controller.
- Retornar entidades de domínio como contrato HTTP sem decisão explícita.
- Considerar um header correto apenas porque está presente; valide seu valor e destino quando aplicável.
- Expor stack traces, exceções ou configuração em respostas de erro.
- Abrir acesso público de escrita ou adicionar autenticação/autorização fora do escopo aprovado.
