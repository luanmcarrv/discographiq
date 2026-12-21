# Regra de segurança

- Não grave ou exponha credenciais, tokens ou outros segredos em código ou documentação versionada.
- Valide entradas nos limites da aplicação e não exponha detalhes internos em respostas externas.
- Não confie em identificadores de usuário ou permissões fornecidos pelo cliente quando a identidade puder ser determinada por um mecanismo de autenticação aprovado.
- Autenticação e Keycloak estão fora do escopo atual. Não os configure nem assuma um mecanismo de identidade nesta etapa.
- Não assuma multi-tenancy; ele não é requisito atual.
- Requisitos de autorização e privacidade devem ser especificados antes de implementar operações que dependam deles.
