# Feature: cadastro e consulta de artistas

- **Status:** Implemented
- **Responsável pela aprovação:** Responsável pelo produto
- **Data:** 2026-12-19

## Contexto

Esta feature é a primeira funcionalidade de catálogo do DiscographIQ. Ela permite cadastrar artistas e consultar seus registros, preparando o catálogo para funcionalidades futuras sem incluir essas funcionalidades nesta entrega.

Na análise que antecedeu o planejamento técnico, o repositório continha um host ASP.NET Core mínimo em `src/Presentation/CoreApi/`, com endpoints de saúde e informação da API, sem persistência, camadas Application, Domain ou Infrastructure e sem projetos de testes. Esse registro é a linha de base do planejamento; a implementação desta feature é descrita nos requisitos abaixo.

A direção aprovada no ADR 0001 é separar Presentation, Application, Domain e Infrastructure com evolução incremental. O ADR não define quantidade ou formato de projetos, banco de dados, bibliotecas ou padrão de mediação.

## Objetivo

Disponibilizar operações HTTP para cadastrar artistas, consultar um artista, listar artistas e pesquisar por trecho do nome, respeitando as regras de negócio aprovadas.

## Escopo

### Incluído

- Cadastro de artista.
- Consulta individual, listagem paginada e pesquisa paginada por trecho do nome.
- Validação das entradas conforme a especificação de negócio.
- Retenção dos registros após reinicialização da aplicação.
- Respostas HTTP e de erro conforme os contratos aprovados nesta especificação.
- Testes unitários e de integração vinculados aos critérios de aceite.

### Excluído

- Edição e exclusão de artistas.
- Álbuns, lançamentos, músicas, faixas, discografias e avaliações.
- Autenticação e autorização associada a usuários nesta feature.
- Exposição pública das operações de escrita; a API será utilizada localmente em ambiente de desenvolvimento controlado.
- Integrações externas e importação de metadados.
- Escolha de banco de dados, bibliotecas, formato de projetos ou detalhes de implementação nesta etapa.

## Critérios de aceite

- [ ] Dada uma requisição de cadastro válida, quando o artista é cadastrado, então a API responde HTTP 201, retorna sua representação e um cabeçalho `Location` que permite consultá-lo individualmente.
- [ ] O identificador retornado é um UUID representado como string, gerado pelo backend, único, estável e imutável para o registro.
- [ ] Dado nome ausente, vazio ou composto apenas por espaços, quando o cadastro é solicitado, então a API retorna HTTP 400 em Problem Details com o erro associado ao campo.
- [ ] Dado nome com espaços nas extremidades, quando o cadastro é solicitado, então esses espaços são removidos antes do armazenamento; a validação do comprimento usa a string resultante e aceita de 1 a 200 unidades UTF-16.
- [ ] Dado nome válido, quando armazenado ou retornado, então capitalização, acentuação e caracteres especiais são preservados.
- [ ] Dado tipo ausente, inválido, numérico ou diferente das strings `band` e `soloArtist`, quando o cadastro é solicitado, então a API retorna HTTP 400 em Problem Details com o erro associado ao campo. O contrato não expõe valores numéricos de enum.
- [ ] Dado país de origem ou descrição omitidos ou nulos, quando o cadastro é solicitado, então são aceitos como ausência. Quando vazios ou compostos somente por espaços, são normalizados para `null`.
- [ ] Dado país de origem acima de 100 unidades UTF-16, descrição acima de 2.000 unidades UTF-16, ano não inteiro, não positivo ou posterior ao ano atual em UTC, quando o cadastro é solicitado, então a API retorna HTTP 400 em Problem Details com erro associado ao campo.
- [ ] A validação de `startYear` usa uma referência temporal UTC controlável, de modo que seus testes possam ser determinísticos.
- [ ] Dado dois cadastros válidos com o mesmo nome, quando ambos são processados, então cada cadastro resulta em um artista distinto e consultável; não há rejeição por duplicidade de nome.
- [ ] Dada pesquisa por trecho, quando executada, então retorna os artistas correspondentes ignorando diferenças de maiúsculas, minúsculas e acentuação, sem alterar os nomes armazenados.
- [ ] Dado `search` ausente, vazio ou composto somente por espaços, quando a coleção é consultada, então o resultado equivale à listagem sem filtro.
- [ ] Dada uma listagem ou pesquisa sem parâmetros numéricos, quando executada, então usa `page=1` e `pageSize=20`.
- [ ] Dado `page` inteiro maior ou igual a 1 e `pageSize` inteiro entre 1 e 100, quando enviados, então a API retorna esses valores nos metadados da página.
- [ ] Dado parâmetro numérico inválido, não inteiro ou fora do intervalo permitido, quando a coleção é consultada, então a API retorna HTTP 400 em Problem Details.
- [ ] Dada uma página válida além da última, quando consultada, então a API retorna HTTP 200 com `items` vazio.
- [ ] Dada uma listagem ou pesquisa, quando há resultados, então ordena pelo nome em ordem alfabética crescente segundo a cultura pt-BR e, para nomes iguais, pelo UUID crescente; para o mesmo conjunto de dados a ordem é determinística.
- [ ] Listagens e pesquisas retornam os campos `items`, `page`, `pageSize`, `totalItems` e `totalPages`. Resultados vazios retornam HTTP 200 e coleção vazia.
- [ ] Dada consulta individual com UUID malformado, quando executada, então a API retorna HTTP 400; dado UUID válido sem registro correspondente, retorna HTTP 404.
- [ ] Dada consulta individual para artista existente, quando executada, então a API retorna HTTP 200 e os dados registrados.
- [ ] Dadas consultas, quando executadas, então não alteram os registros cadastrados.
- [ ] Dado reinício da aplicação, quando os artistas cadastrados são consultados novamente, então continuam disponíveis.
- [ ] Falhas internas retornam resposta genérica sem detalhes internos.
- [ ] A API opera localmente em ambiente de desenvolvimento controlado, sem exposição pública das operações de escrita e sem exigir autenticação nesta feature.
- [ ] Não existem operações HTTP para editar ou excluir artistas nesta feature.

## Restrições e dependências

- A especificação de origem é aprovada: [`.agents/business-specs/artist-management.md`](../../business-specs/artist-management.md).
- A API atual é ASP.NET Core e a solução usa `net11.0`; esta especificação não exige bibliotecas adicionais nem presume que as dependências atuais serão suficientes para toda a implementação.
- A direção arquitetural aprovada é a do [ADR 0001](../../adrs/0001-direcao-arquitetural.md). A solução deve evoluir incrementalmente e não deve descrever como existentes as camadas que ainda não foram criadas.
- A regra de domínio exige manter regras de negócio fora dos endpoints e consultas sem alteração de estado.
- A regra de segurança exige validação na fronteira da aplicação e não exposição de detalhes internos. O uso é local e controlado; não publicar operações de escrita.
- A regra de testes estabelece cobertura mínima de 80% de linhas por arquivo novo ou alterado no escopo da suite afetada; esta implementação usa Coverlet e ReportGenerator, conforme o plano aprovado.
- Chamadas assíncronas de I/O devem aceitar e propagar `CancellationToken` quando suportado pela API chamada.
- Os dados precisam sobreviver à reinicialização da aplicação; PostgreSQL, EF Core e Npgsql foram aprovados no plano técnico e registrados no ADR 0003.

## Decisões técnicas aprovadas

Não há decisões de negócio, contrato ou implementação pendentes para o escopo implementado. As decisões técnicas aprovadas no plano incluem:

- Projetos separados para Presentation, Application, Domain e Infrastructure, com evolução incremental (ADR 0002).
- PostgreSQL, EF Core/Npgsql, migrations e `DiscographIQDbContext` evolutivo (ADR 0003).
- Controllers ASP.NET Core, Commands e Queries com handlers diretos por DI, sem Mediator/MediatR, FluentValidation e repositório específico para artistas.
- xUnit, WebApplicationFactory, Testcontainers, Coverlet, ReportGenerator e PostgreSQL local via Docker Compose.
- Pesquisa PostgreSQL com `unaccent`/`ILIKE`, escaping literal de caracteres de padrão, collation ICU `pt-BR` compartilhada entre coluna/índice/consulta e Guid como desempate.
- `TimeProvider` para validar o ano corrente UTC de forma determinística, Problem Details com erros por campo e composição de tipos HTTP como strings.
- Binding do banco no loopback e execução da API local em ambiente de desenvolvimento controlado.

## Histórico de aprovação

- Draft, 2026-12-19: especificação técnica elaborada a partir da especificação de negócio aprovada; aguardando aprovação humana.
- Approved, 2026-12-19: responsável pelo produto aprovou os contratos HTTP e as decisões de identidade, normalização, pesquisa, ordenação, paginação, validação, erros, persistência durável e uso local controlado registrados nesta revisão.
- Implemented, 2026-12-19: critérios de aceite e verificações de implementação executados; entrega apresentada para aprovação humana final.

## Especificação de negócio relacionada

- [Cadastro e consulta de artistas](../../business-specs/artist-management.md) — status `Approved`.

## Requisitos funcionais

- **RF-01 — Cadastrar artista:** aceitar nome, tipo e campos opcionais país de origem, ano de início e descrição; validar conforme as regras abaixo; gerar UUID no backend; persistir e retornar o artista criado.
- **RF-02 — Consultar artista:** localizar artista por UUID; responder HTTP 404 se não existir e HTTP 400 para UUID malformado.
- **RF-03 — Listar artistas:** retornar página ordenada dos artistas cadastrados.
- **RF-04 — Pesquisar artistas:** filtrar por ocorrência do trecho no nome, ignorando caixa e acentuação. Pesquisa ausente, vazia ou composta somente por espaços equivale à listagem. A paginação deve permitir alcançar todos os correspondentes.
- **RF-05 — Ordenar resultados:** usar cultura pt-BR em ordem alfabética crescente e UUID crescente como desempate, com resultado determinístico para o mesmo conjunto de dados.
- **RF-06 — Manter consultas sem efeitos colaterais:** consultas individuais, listagens e pesquisas não modificam cadastro.
- **RF-07 — Reter dados:** manter artistas cadastrados disponíveis após reinicialização da aplicação.
- **RF-08 — Não expor mutações fora do escopo:** não oferecer operações de edição ou exclusão e não expor publicamente as operações de escrita.

## Regras de negócio

- **RN-01:** nome é obrigatório. Remover espaços das extremidades antes de armazenar; o valor resultante deve ter de 1 a 200 unidades UTF-16. Nome vazio ou composto somente por espaços é inválido. Preservar capitalização, acentuação e caracteres especiais.
- **RN-02:** tipo é obrigatório e só admite as strings `band` e `soloArtist` no contrato HTTP. Não aceitar nem expor valores numéricos de enum.
- **RN-03:** país de origem é opcional; pode ser omitido ou nulo. Quando informado, admite até 100 unidades UTF-16. Valor vazio ou composto somente por espaços é normalizado para `null`.
- **RN-04:** ano de início é opcional; pode ser omitido ou nulo. Quando informado, deve ser inteiro positivo e não posterior ao ano atual em UTC. Para banda representa o ano de formação; para músico individual, o início da carreira artística. A fonte temporal deve permitir validação determinística em testes.
- **RN-05:** descrição é opcional; pode ser omitida ou nula. Quando informada, admite até 2.000 unidades UTF-16. Valor vazio ou composto somente por espaços é normalizado para `null`.
- **RN-06:** nomes podem se repetir entre artistas distintos; não há unicidade global por nome.
- **RN-07:** cada artista recebe no backend um UUID único, estável e imutável, representado como string no JSON.
- **RN-08:** pesquisa é por trecho, sem distinção de maiúsculas/minúsculas ou acentuação. Pesquisa ausente, vazia ou composta somente por espaços equivale à listagem. A normalização para busca não altera os dados armazenados ou apresentados.
- **RN-09:** listagens e pesquisas usam `page` com padrão 1 e mínimo 1, e `pageSize` com padrão 20 e intervalo de 1 a 100. Parâmetros numéricos inválidos resultam em HTTP 400. Página válida sem itens, inclusive posterior à última, retorna HTTP 200 com coleção vazia.
- **RN-10:** listagens e pesquisas são ordenadas pelo nome em ordem alfabética crescente com referência pt-BR; nomes iguais são ordenados por UUID crescente. A ordenação é determinística para o mesmo conjunto de dados.
- **RN-11:** resposta paginada contém `items`, `page`, `pageSize`, `totalItems` e `totalPages`.
- **RN-12:** consulta existente retorna HTTP 200; UUID válido sem correspondência retorna HTTP 404; UUID malformado retorna HTTP 400. Cadastro inválido retorna HTTP 400 com Problem Details e erros por campo. Falha interna não expõe detalhes internos.
- **RN-13:** consultas não alteram estado; artistas cadastrados continuam disponíveis após reinicialização da aplicação.
- **RN-14:** a API é utilizada localmente em ambiente de desenvolvimento controlado, sem exposição pública de escrita e sem autenticação nesta feature.

## Requisitos técnicos

### Contratos HTTP aprovados

| Operação | Contrato | Sucesso | Erros |
| --- | --- | --- | --- |
| Cadastrar | `POST /api/artists` | `201 Created`, representação do artista e cabeçalho `Location` para consulta individual | `400 Bad Request` para corpo ou campos inválidos; falha interna genérica |
| Consultar individualmente | `GET /api/artists/{artistId}` | `200 OK`, representação do artista | `400 Bad Request` para UUID malformado; `404 Not Found` para UUID sem registro |
| Listar | `GET /api/artists?page={page}&pageSize={pageSize}` | `200 OK`, coleção paginada | `400 Bad Request` para parâmetros numéricos inválidos; falha interna genérica |
| Pesquisar | `GET /api/artists?search={term}&page={page}&pageSize={pageSize}` | `200 OK`, coleção paginada | `400 Bad Request` para parâmetros numéricos inválidos; falha interna genérica |

`search` é opcional; quando ausente, vazio ou composto somente por espaços, a operação equivale à listagem. Todas as respostas de coleção usam ordenação aprovada e paginação. Não há parâmetro de ordenação.

### Entrada de cadastro

Corpo JSON:

```json
{
  "name": "  João & Banda  ",
  "type": "band",
  "countryOfOrigin": "Brasil",
  "startYear": 2000,
  "description": "Descrição opcional"
}
```

`name` e `type` são obrigatórios. `type` aceita somente `band` e `soloArtist`, como strings. Campos opcionais podem ser omitidos ou nulos. Campos textuais opcionais vazios ou compostos somente por espaços são normalizados para `null`.

### Representação do artista

```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "João & Banda",
  "type": "band",
  "countryOfOrigin": "Brasil",
  "startYear": 2000,
  "description": "Descrição opcional"
}
```

O exemplo de `id` demonstra formato UUID em string, sem fixar uma versão ou biblioteca. O backend gera o identificador; ele não é aceito como campo de entrada de cadastro.

### Resposta paginada

```json
{
  "items": [],
  "page": 1,
  "pageSize": 20,
  "totalItems": 0,
  "totalPages": 0
}
```

`totalItems` conta todos os registros correspondentes ao filtro antes da paginação; `totalPages` representa a quantidade de páginas para o tamanho solicitado e é zero quando não há itens. Os parâmetros são `page` e `pageSize`; padrões 1 e 20, respectivamente. Valores válidos: `page >= 1`, `1 <= pageSize <= 100`. Valor não inteiro, fora do intervalo ou numérico malformado resulta em HTTP 400. Página válida posterior à última retorna HTTP 200 com `items` vazio e metadados da consulta.

### Pesquisa e ordenação

A pesquisa compara o trecho do nome ignorando diferenças de caixa e acentuação e abrange todos os correspondentes ao percorrer as páginas. A implementação usa `unaccent` e `ILIKE`, escapando `%`, `_` e `\\` para tratá-los literalmente; não modifica o nome armazenado.

A ordenação primária usa collation ICU `pt-BR` em ordem alfabética crescente; o UUID em ordem crescente resolve empates. A coluna, a expressão de ordenação e o índice composto usam a mesma collation. O resultado é determinístico para o mesmo conjunto de dados e parâmetros, inclusive entre páginas.

### Validação e erros

- Limites de strings usam a semântica de `string.Length` do C#, em unidades UTF-16.
- Espaços das extremidades do nome são removidos antes de armazenar; a validação do limite considera o valor resultante.
- Textos opcionais podem ser omitidos ou nulos. Valor vazio ou somente espaços vira `null`.
- Validar o ano de início contra o ano corrente em UTC. A referência temporal usada pela regra deve ser controlável/injetável para permitir testes determinísticos.
- UUID malformado, corpo inválido, valores de campo inválidos ou parâmetros numéricos inválidos retornam HTTP 400.
- Erros usam Problem Details; falhas de validação incluem erros associados aos campos.
- Cadastro bem-sucedido retorna HTTP 201, representação criada e `Location`. Consulta existente retorna HTTP 200; inexistente retorna HTTP 404.
- Listagem e pesquisa sem resultados retornam HTTP 200 com coleção vazia. Página válida além da última também retorna coleção vazia.
- Falhas internas retornam resposta genérica sem exceções, consultas, detalhes de infraestrutura ou outros dados internos.
- Consultas são somente leitura. Chamadas assíncronas de I/O propagam cancelamento quando suportado.

### Estratégia de testes

As suites foram implementadas e vinculadas aos critérios de aceite:

- `DiscographIQ.Domain.Tests`: invariantes, normalização, limites UTF-16, tipo, campos opcionais e ano UTC determinístico.
- `DiscographIQ.Application.Tests`: Commands/Queries, validators, erros, paginação e propagação de `CancellationToken`.
- `DiscographIQ.Api.IntegrationTests`: contratos HTTP, persistência, busca e ordenação em PostgreSQL real via Testcontainers, migrations e durabilidade recriando a aplicação sobre o mesmo banco.
- Registro da execução anterior: 16 testes de domínio, 14 de Application e 7 de integração; cobertura agregada deduplicada registrada como 100% (564/564 linhas) em 21 arquivos de produção novos ou alterados. Esse resultado foi substituído pela coleta posterior abaixo, referente ao estado atual do repositório.
- Revisão independente posterior: 37 testes aprovados (16 de Domain, 14 de Application e 7 de integração). Nova coleta Coverlet, agregação deduplicada e verificação por arquivo confirmaram 100% de cobertura (516/516 linhas) em 26 arquivos de produção, sem arquivos ausentes nos relatórios. A revisão técnica independente foi realizada em 20/12/2026; o parecer recomendou aprovação técnica com ressalvas documentais.

## Riscos

- **Busca por substring:** pode exigir índice especializado se o volume crescer; avaliar após medição, sem ampliar esta entrega.
- **Ordenação ICU:** mudança de versão da imagem PostgreSQL/ICU pode alterar a ordem; preservar testes de contrato ao atualizar a infraestrutura.
- **Paginação sob concorrência:** inserções entre consultas de contagem e página podem mudar os totais; o contrato garante ordem estável para um mesmo conjunto de dados.
- **Ambiente local:** ausência de autenticação depende de manter a API sem exposição pública das operações de escrita.
