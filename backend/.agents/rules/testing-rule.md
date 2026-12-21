# Regra de testes e cobertura

- Features e correções devem incluir testes adequados aos critérios de aceite e às regras afetadas.
- A cobertura mínima é 80% de linhas por arquivo novo ou alterado dentro do escopo da suite afetada.
- Cobertura de branches é métrica complementar.
- Utilize Coverlet para coleta e ReportGenerator para relatórios após a configuração das ferramentas no projeto.
- A aplicação automatizada desta policy depende dessa configuração posterior.
- Toda exclusão de cobertura exige justificativa documentada e aprovação humana.
- Não declare testes, cobertura ou validações como concluídos sem executá-los e observar seus resultados.
- Não crie dependências de teste ou infraestrutura de testes antes de decisão e configuração aprovadas.
