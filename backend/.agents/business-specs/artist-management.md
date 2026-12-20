# Especificação de negócio: cadastro e consulta de artistas

- **Status:** Approved
- **Responsável pela aprovação:** Responsável pelo produto
- **Data:** 2026-12-19

## Contexto

O DiscographIQ organiza e analisa catálogos musicais. O cadastro e a consulta de artistas são a primeira funcionalidade do produto e servirão de base para organizar discografias, álbuns, músicas e avaliações em etapas futuras. Artista significa banda ou músico individual, conforme o contexto de catálogo musical.

Esta especificação define o comportamento de negócio para cadastro e consulta. Não define arquitetura, tecnologias, estrutura de dados nem interface de integração. A API será utilizada localmente em ambiente de desenvolvimento controlado, sem exposição pública das operações de escrita.

## Objetivo

Permitir registrar artistas musicais e consultar os registros cadastrados, viabilizando a organização futura do catálogo musical do DiscographIQ.

## Escopo

### Incluído

- Cadastrar um artista com nome e tipo obrigatórios.
- Registrar país de origem, ano de início e descrição quando informados.
- Manter os cadastros disponíveis após reinicialização da aplicação.
- Consultar individualmente um artista cadastrado.
- Listar artistas cadastrados de forma paginada.
- Pesquisar artistas pelo trecho do nome, de forma paginada.
- Permitir artistas diferentes com o mesmo nome.
- Ordenar listagens e pesquisas pelo nome em ordem alfabética crescente e, em caso de nomes iguais, por um critério secundário estável.

### Excluído

- Editar ou excluir artistas.
- Cadastro ou consulta de álbuns, lançamentos, músicas, faixas, discografias ou avaliações.
- Autenticação e autorização associada a usuários nesta feature.
- Disponibilização pública das operações de escrita; eventual exposição pública requer definição futura de segurança e autorização.
- Importação de metadados de fontes externas.
- Definição de tecnologias, arquitetura, entidades ou modelos C#, persistência, banco de dados e endpoints.

## Critérios de aceite

- [ ] É possível cadastrar um artista com nome e tipo válidos; o tipo deve ser banda ou músico individual.
- [ ] O nome é obrigatório e, após a remoção de espaços das extremidades, deve ter entre 1 e 200 caracteres.
- [ ] Nomes compostos exclusivamente por espaços são inválidos.
- [ ] Caracteres especiais e acentos são permitidos no nome; espaços das extremidades são removidos antes do armazenamento, preservando capitalização, acentuação e caracteres especiais.
- [ ] Não é possível cadastrar um artista sem nome ou sem tipo válido.
- [ ] País de origem é opcional e, quando informado, pode ter até 100 caracteres; valor vazio ou composto somente por espaços é normalizado para ausência.
- [ ] Ano de início é opcional e, quando informado, deve ser um número inteiro positivo não superior ao ano atual em UTC. Para bandas, representa o ano de formação; para músicos individuais, representa o início da carreira artística.
- [ ] Descrição é opcional e, quando informada, pode ter até 2.000 caracteres; valor vazio ou composto somente por espaços é normalizado para ausência.
- [ ] É possível cadastrar artistas diferentes com o mesmo nome.
- [ ] A pesquisa localiza artistas cujo nome contenha o trecho pesquisado, ignorando diferenças de maiúsculas, minúsculas e acentuação; pesquisa ausente, vazia ou composta somente por espaços equivale à listagem.
- [ ] Listagens e pesquisas são paginadas, usam 20 artistas por página por padrão e não permitem mais de 100 artistas por página.
- [ ] Listagens e pesquisas são ordenadas alfabeticamente em ordem crescente pelo nome segundo a cultura pt-BR; nomes iguais são ordenados pelo identificador crescente, de forma determinística para o mesmo conjunto de dados.
- [ ] Listagens e pesquisas sem resultados retornam uma coleção vazia.
- [ ] É possível consultar individualmente um artista previamente cadastrado e obter os dados registrados para ele.
- [ ] A consulta individual de um artista inexistente informa que não existe registro correspondente.
- [ ] Listagens, pesquisas e consultas individuais não alteram os dados cadastrados.
- [ ] Artistas cadastrados permanecem disponíveis após reinicialização da aplicação.
- [ ] Não há operações de edição ou exclusão de artistas disponíveis nesta funcionalidade.
- [ ] A feature não exige autenticação nem autorização associada a usuários e a API é utilizada localmente em ambiente de desenvolvimento controlado, sem exposição pública das operações de escrita.

## Decisões pendentes

- Definir requisitos de segurança e autorização antes de qualquer futura disponibilização pública das operações de escrita; essa disponibilização está fora do escopo aprovado.

## Histórico de aprovação

- Draft, 2026-12-19: especificação elaborada; aguardando revisão e aprovação humana.
- Approved, 2026-12-19: responsável pelo produto aprovou a especificação e as decisões de negócio registradas nesta revisão.
- Approved, 2026-12-19: responsável pelo produto aprovou a normalização do nome e dos textos opcionais, pesquisa vazia como listagem, ordenação pt-BR com identificador como desempate, referência UTC para o ano, retenção dos cadastros após reinicialização e uso local controlado sem exposição pública de escrita.
