---
name: create-unit-test
description: Planejar e escrever testes unitários alinhados a comportamentos e fronteiras aprovados.
---

# Criar teste unitário

## Objetivo

Verificar comportamentos locais de Domain ou Application sem depender de infraestrutura externa, conforme os critérios aprovados.

## Quando utilizar

Use quando SPEC/PLAN incluírem testes unitários ou uma alteração de domínio/caso de uso exigir cobertura unitária. Não use para provar semântica real de HTTP, SQL ou provider.

## Contexto necessário

- Requisitos e casos de borda da SPEC, atividades do PLAN e implementação atual.
- Suite, framework e convenções já aprovadas no projeto.

## Rules e ADRs aplicáveis

- `.agents/rules/testing-rule.md`, `.agents/rules/domain-rule.md` e `.agents/rules/architecture-rule.md` conforme a camada.
- ADR 0001 e ADR 0002 para fronteiras; ADR 0003 somente para contexto de artistas, sem transformar seus detalhes em padrão geral.

## Procedimento

1. Relacione os comportamentos observáveis a testar com critérios de aceite ou decisões aprovadas.
2. Escolha a suite e a fronteira adequadas: invariantes de domínio no Domain; validação/orquestração e contratos de Application em Application.
3. Use doubles somente para dependências externas à unidade; não simule regras cuja semântica precisa ser comprovada por integração.
4. Cubra caminhos válidos, inválidos e limites relevantes; teste cancelamento quando fizer parte do contrato.
5. Execute a suite pertinente e registre comando e resultado atual em `EVIDENCE.md`, se a feature adota esse registro.

## Referências reais

- `tests/Unit/Domain/ArtistTests.cs` demonstra testes de invariantes, normalização e limites específicos de Artist.
- `tests/Unit/Application/ArtistApplicationTests.cs` demonstra handlers, validators, doubles e cancelamento.
- Os detalhes de Artist são exemplos locais, não regras universais.

## Critérios de conclusão

- Cada teste representa comportamento aprovado e falha quando esse comportamento é violado.
- A suite executada tem resultado observado e evidência atual registrada quando aplicável.
- A cobertura por arquivo atende à policy aplicável, verificada com o mecanismo existente quando configurado.

## Evite

- Testar apenas implementação interna sem relação com contrato/comportamento.
- Usar mocks para substituir o provider quando o requisito depende dele.
- Copiar campos, limites ou fixtures de Artist sem respaldo na nova SPEC.
- Declarar testes executados sem executar a suite e observar o resultado.
