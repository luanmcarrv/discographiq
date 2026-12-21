---
name: create-integration-test
description: Criar testes integrados para comportamentos que cruzam fronteiras ou dependem de infraestrutura aprovada.
---

# Criar teste integrado

## Objetivo

Verificar comportamento observável entre componentes e dependências reais aprovadas pelo plano.

## Quando utilizar

Use quando os critérios ou o plano exigirem verificar HTTP, persistência, migrations, provider, composição ou durabilidade. Não introduza infraestrutura de testes ou dependências sem aprovação.

## Contexto necessário

- SPEC e PLAN aprovados, código atual e suite de integração configurada.
- Requisitos que dependem de protocolo, persistência ou provider.

## Rules e ADRs aplicáveis

- `.agents/rules/testing-rule.md`, `.agents/rules/architecture-rule.md`, `.agents/rules/security-rule.md` e `.agents/rules/cancellation-token-rule.md` quando relevantes.
- ADR 0001/0002 para fronteiras; ADR 0003 somente para persistência e consultas de artistas.

## Procedimento

1. Identifique os requisitos que não podem ser demonstrados adequadamente por teste unitário.
2. Use a fixture e a infraestrutura aprovadas; mantenha dados de teste e credenciais de teste fora de configuração real.
3. Verifique resultados externos observáveis: status, headers e corpo HTTP; estado persistido, consulta, ordenação ou migrations quando aplicável.
4. Inclua durabilidade, semântica de provider e cenários de falha apenas quando critérios/plano exigirem.
5. Execute a suite integrada e registre comando, resultado e limitações atuais em `EVIDENCE.md`.

## Referências reais

- `tests/Integration/Api/ArtistsApiTests.cs` demonstra a integração da API com PostgreSQL via Testcontainers, além de cenários específicos da feature de artistas.
- `src/Infrastructure/Persistence/Repositories/EfArtistRepository.cs` e `src/Presentation/CoreApi/Controllers/ArtistsController.cs` são referências de implementação, não contratos reutilizáveis sem aprovação.

## Critérios de conclusão

- Os cenários cobrem requisitos integrados do plano e verificam resultados observáveis.
- As dependências usadas foram aprovadas e a suite pertinente foi executada.
- Evidências atuais registram o resultado; cobertura aplicável foi verificada pelo mecanismo existente.

## Evite

- Substituir provider real por SQLite ou doubles quando a semântica aprovada for específica de outro provider.
- Expandir os testes para comportamentos fora da SPEC.
- Criar scripts, hooks ou configuração de infraestrutura não aprovados.
- Tratar resultados históricos como validação da revisão atual.
