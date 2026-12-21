---
name: create-entity
description: Criar ou evoluir uma entidade de domínio conforme invariantes aprovadas e os padrões do backend DiscographIQ.
---

# Criar entidade de domínio

## Objetivo

Orientar a implementação de uma entidade de domínio sem transformar detalhes de outra entidade em regras universais.

## Quando usar

Use quando uma SPEC e um plano técnico aprovados incluírem uma nova entidade ou mudança em entidade existente. Não use para decidir o modelo de domínio antes da aprovação.

## Contexto necessário

- Critérios e regras de negócio da SPEC, atividades do PLAN e decisões de ADR aplicáveis.
- Estado atual do Domain e da suite unitária relevante.
- Rules de domínio, arquitetura e testes abaixo.

## Procedimento

1. Monte rastreabilidade proporcional entre requisitos aprovados, invariantes implementadas e testes; identifique estados e operações somente quando especificados.
2. Consulte a rule de domínio e os ADRs pertinentes. Não derive entidade ou persistência apenas de um contexto conceitual.
3. Encapsule criação e invariantes no Domain; mantenha mutações controladas e os tipos explícitos.
4. Considere como a entidade será materializada pela persistência aprovada sem introduzir dependência do Domain em Infrastructure.
5. Escreva testes para criação válida, invariantes violadas e limites/casos opcionais relevantes previstos. Artist é referência de implementação, não catálogo universal de campos ou regras.
6. Confira nomes e mensagens de violações com os contratos de validação da Application e HTTP previstos na SPEC.

## Rules aplicáveis

- `.agents/rules/domain-rule.md`
- `.agents/rules/architecture-rule.md`
- `.agents/rules/testing-rule.md`
- Consulte `.agents/rules/cancellation-token-rule.md` se introduzir operações assíncronas de I/O.

## Referências do projeto

- `src/Domain/Artists/Artist.cs`
- `src/Domain/Artists/ArtistRuleViolationException.cs`
- `tests/Unit/Domain/ArtistTests.cs`
- A entidade Artist demonstra uma implementação concreta; seus campos, limites, tipos e semânticas são específicos de Artist.

## Contexto/ADRs aplicáveis

- `.agents/adrs/0001-direcao-arquitetural.md` e `.agents/adrs/0002-topologia-projetos-backend.md`; use ADR 0003 somente se persistência de artistas estiver em escopo.

## Critérios de conclusão

- Toda invariante implementada está respaldada pela especificação aprovada.
- O domínio protege suas invariantes sem depender de protocolo HTTP ou persistência.
- Testes exercitam comportamento e falhas, e não apenas executam linhas.
- Build e verificações aplicáveis ao plano foram executados e seus resultados registrados.
- Invariantes e testes apontam para requisitos aprovados; evidências executadas constam em `EVIDENCE.md` quando a feature usa essa estrutura.

## Evite

- Copiar regras ou campos de Artist para outro conceito sem requisito explícito.
- Colocar configuração de banco, paginação de API ou mapeamento HTTP na entidade.
- Criar abstrações ou operações de ciclo de vida não aprovadas.
- Tratar validação na Application como substituta das invariantes do domínio.
