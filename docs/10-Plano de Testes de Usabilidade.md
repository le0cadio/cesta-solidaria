# Plano de Testes de Usabilidade

O planejamento dos testes de usabilidade a serem realizados com usuários são descritos na tabela a seguir:


| **Caso de Teste** | |
|:---:|---|
| **Requisito Associado** | RNF - 001 - O sistema deve ser compatível com os principais navegadores do mercado: Google Chrome, Firefox e Microsoft Edge. | 
| **Objetivo do Teste** |  | 
| **Passos** |
| **Critério de Êxito** |  |


| **Caso de Teste** |Implementação de banco de dados relacional. | 
|:---:|---|
| **Requisito Associado** | RNF - 002 -  O sistema deve utilizar um banco de dados relacional  |
| **Objetivo do Teste** |Verificar se a implementação do banco de dados segue o modelo relacional, garantindo a integridade, normalização e correta estruturação das tabelas e relacionamentos. | 
| **Passos** | 
1. Acessar o banco de dados e validar a existência das tabelas conforme o modelo definido.
2. Verificar se as chaves primárias e estrangeiras estão corretamente implementadas.
3. Inserir registros de teste para verificar a consistência dos dados.
4. Realizar consultas SQL para validar a integridade e os relacionamentos entre as tabelas.
5. Testar restrições, como NOT NULL, UNIQUE e CASCADE DELETE, para garantir conformidade com os requisitos do sistema.
6. Avaliar a performance de consultas em relação ao volume esperado de dados. 

 **Critério de Êxito** 
- Todas as tabelas e relacionamentos devem estar implementados conforme o modelo relacional.
- As chaves primárias e estrangeiras devem garantir integridade referencial.
- As consultas devem retornar dados consistentes, respeitando os relacionamentos definidos.
- O banco de dados deve impedir a inserção de dados inconsistentes ou duplicados indevidamente.
- O desempenho das operações deve estar dentro dos parâmetros aceitáveis para o sistema. 

| **Caso de Teste** |  |
|:---:|---|
| **Requisito Associado** | RNF - 003 - O sistema deve ser responsivo, permitindo a visualização em dispositivos com diferentes tamanhos de tela de forma adequada. |
| **Objetivo do Teste** |  |
| **Passos** |  |
| **Critério de Êxito** | |


| **Caso de Teste** |  | 
|:---:|---|
| **Requisito Associado** | RNF - 004 - O sistema deve permitir múltiplos acessos simultâneos.  | 
| **Objetivo do Teste** | | 
| **Critério de Êxito** | |


| **Caso de Teste** |  | 
|:---:|---|
| **Requisito Associado** | RNF - 005 - O sistema deve possuir uma interface simples e intuitiva para facilitar o uso. | 
| **Objetivo do Teste** |  | 
| **Critério de Êxito** |  |


| **Caso de Teste** |  | 
|:---:|---|
| **Requisito Associado** | RNF - 006 - O sistema deve ser desenvolvido com código bem estruturado, seguindo as melhores práticas. | 
| **Objetivo do Teste** |  | 
| **Critério de Êxito** |  |



| **Caso de Teste** | CT-20 – Conformidade com a LGPD | 
|:---:|---|
| **Requisito Associado** | RNF - 007 | 
| **Objetivo do Teste** |  | 
| **Passos** |  | 
| **Critério de Êxito** | |
