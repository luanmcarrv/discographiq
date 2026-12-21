# ADR 0001: Direção arquitetural em camadas

- **Status:** Accepted
- **Data:** 2026-12-19

## Contexto

O backend está no início e atualmente contém um host ASP.NET Core mínimo. O projeto precisa registrar uma direção arquitetural para orientar futuras especificações sem afirmar que as camadas já existem ou antecipar escolhas tecnológicas.

## Decisão

Adotar como direção arquitetural a separação de responsabilidades em:

- **Presentation:** entrada HTTP e composição da aplicação.
- **Application:** casos de uso e orquestração.
- **Domain:** conceitos, invariantes e regras de negócio.
- **Infrastructure:** persistência e integrações externas.

A separação entre comandos e consultas é desejável. A forma concreta de implementá-la será decidida depois.

## Não decidido por este ADR

Este ADR não escolhe banco de dados, Mediator, Repository, FluentValidation, autenticação, identidade, multi-tenancy, tecnologias de integração ou número/formato de projetos. Multi-tenancy não é requisito atual.

## Alternativas consideradas

- Projeto único ASP.NET Core

Manter endpoints, casos de uso, regras de negócio e persistência dentro de um único projeto.

Vantagem: menor complexidade inicial.

Desvantagem: maior risco de acoplamento entre responsabilidades conforme o crescimento do produto.

- Arquitetura em camadas

Separar responsabilidades entre Presentation, Application, Domain e Infrastructure.

Vantagens: isolamento das regras de negócio, facilidade de testes e separação entre domínio e detalhes técnicos.

Desvantagem: maior complexidade estrutural e necessidade de controlar dependências entre camadas.

- Vertical Slice Architecture

Organizar o código predominantemente por funcionalidades ou casos de uso.

Vantagens: maior coesão por funcionalidade e menor dispersão de alterações.

Desvantagem: necessidade de convenções para manter consistência e evitar duplicações inadequadas.

- Justificativa da direção adotada

A arquitetura em camadas foi aceita devido à expectativa de evolução do domínio musical, incluindo catálogo, avaliações, rankings e integrações externas.

A separação de responsabilidades permite preservar as regras de negócio independentemente das tecnologias de persistência e integração.

A organização deve evoluir de maneira incremental, evitando abstrações e projetos sem necessidade concreta.

## Consequências esperadas

- Especificações poderão indicar responsabilidades sem pressupor tecnologia.
- A estrutura de código atual permanece inalterada.
- Camadas e dependências serão introduzidas somente em planos técnicos aprovados.

## Aprovação

- Accepted, 2026-12-19: responsável pelo produto aprovou a separação de responsabilidades entre Presentation, Application, Domain e Infrastructure, com evolução incremental conforme as necessidades das funcionalidades.
- Esta aprovação registra a direção arquitetural; não autoriza criar camadas imediatamente, instalar dependências ou alterar código-fonte.
