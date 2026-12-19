# Regra de arquitetura

- A direção arquitetural pretendida é Presentation, Application, Domain e Infrastructure, conforme proposta em `.agents/adrs/0001-direcao-arquitetural.md`.
- A estrutura atual não deve ser descrita como se já possuísse essas camadas.
- Introduza projetos, camadas e abstrações conforme aprovados em especificações e planos técnicos; esta regra não autoriza criar código ou projetos fora do escopo aprovado.
- Preserve a separação de responsabilidades: apresentação trata protocolo e composição; aplicação coordena casos de uso; domínio concentra regras e invariantes de negócio; infraestrutura contém detalhes técnicos externos ao domínio.
- A separação conceitual entre comandos (mudança de estado) e consultas (leitura sem efeitos colaterais) é desejável.
- Não assuma Mediator, banco de dados, Repository, FluentValidation ou outra tecnologia. Cada escolha técnica requer avaliação e aprovação próprias.
- Não coloque regras de negócio em controllers, endpoints ou componentes de persistência.
