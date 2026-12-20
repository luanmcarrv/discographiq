---
name: create-command
description: Implementar um caso de uso de escrita com Command, Handler e Validator separados e alinhados ao plano aprovado.
---

# Criar Command

## Objetivo

Orientar um caso de uso que altera estado, preservando as fronteiras entre entrada, validação, orquestração e domínio.

## Quando usar

Use quando o plano aprovado incluir uma operação de escrita. Não use para decidir contratos ou adicionar escrita fora do escopo aprovado.

## Contexto necessário

- SPEC e PLAN aprovados para comportamento, erros, contratos e dependências.
- Skills/regras de entidade, repositório e endpoint quando essas atividades constarem do plano.

## Procedimento

1. Confirme o comportamento, os erros e os dados definidos na SPEC e no plano.
2. Crie o contrato em `Application.Abstractions/Commands/<Feature>/<UseCase>/` e handler/validator em `Application/Commands/<Feature>/<UseCase>/`.
3. Mantenha `XCommand.cs`, `XCommandHandler.cs` e, quando aplicável, `XCommandValidator.cs` em arquivos distintos.
4. Valide entradas na Application com a abordagem aprovada e mantenha invariantes no Domain.
5. Injete diretamente as dependências aprovadas; não introduza Mediator/MediatR sem decisão explícita.
6. Propague `CancellationToken` por todas as chamadas compatíveis e teste validação, sucesso e falhas relevantes.
7. Verifique consistência entre erros da Application e sua representação HTTP.

## ADRs e regras aplicáveis

- `.agents/adrs/0001-direcao-arquitetural.md` e `.agents/adrs/0002-topologia-projetos-backend.md`.
- ADR 0003 apenas para persistência/consulta de artistas; não generalize sua tecnologia a outros casos.
- Rules listadas abaixo. A SPEC/PLAN determinam os detalhes do caso de uso.

## Rules aplicáveis

- `.agents/rules/architecture-rule.md`
- `.agents/rules/domain-rule.md`
- `.agents/rules/security-rule.md`
- `.agents/rules/cancellation-token-rule.md`
- `.agents/rules/testing-rule.md`

## Referências do projeto

- `src/Application.Abstractions/Commands/Artists/CreateArtist/CreateArtistCommand.cs`
- `src/Application/Artists/Commands/CreateArtist/CreateArtistCommandHandler.cs`
- `src/Application/Artists/Commands/CreateArtist/CreateArtistCommandValidator.cs`
- `src/Application.Abstractions/Repositories/ArtistRepositoryContracts.cs`
- `tests/Unit/Application/ArtistApplicationTests.cs`
- `src/Presentation/CoreApi/Controllers/ArtistsController.cs`

## Critérios de conclusão

- Command, Handler e Validator aplicável estão em arquivos separados; contrato fica em Application.Abstractions e implementação em Application, ambos sob `Commands`.
- O Handler coordena o caso de uso sem assumir responsabilidades HTTP ou de persistência concreta.
- Entrada inválida produz erros verificáveis e invariantes seguem protegidas no domínio.
- Testes cobrem critérios de aceite, falhas importantes e cancelamento quando aplicável.
- A evidência de validação atual foi registrada em `EVIDENCE.md` quando aplicável.

## Evite

- Colocar Command, Handler ou Validator no mesmo arquivo.
- Misturar Commands e Queries no mesmo diretório.
- Duplicar critérios de validação de forma divergente ou mover invariantes para o controller.
- Adicionar abstrações, bibliotecas ou comportamentos fora das decisões aprovadas.
