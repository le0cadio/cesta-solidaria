# Especificações do Projeto

<span style="color:red">Pré-requisitos: <a href="1-Documentação de Contexto.md"> Documentação de Contexto</a></span>

Definição do problema e ideia de solução a partir da perspectiva do usuário. É composta pela definição do  diagrama de personas, histórias de usuários, requisitos funcionais e não funcionais além das restrições do projeto.

Apresente uma visão geral do que será abordado nesta parte do documento, enumerando as técnicas e/ou ferramentas utilizadas para realizar a especificações do projeto

## Personas

![Representante de uma ONG - Distribuição de Cestas Básicas](https://github.com/user-attachments/assets/7ee6877d-0c0c-43d8-a4b5-e37e218d5667)
![Comerciante varejista (1)](https://github.com/user-attachments/assets/4a74df65-c626-4057-a866-039cc85e653d)
![Pessoa Física (Doador Individual)](https://github.com/user-attachments/assets/001dabfa-60d3-4e95-9be5-1762a76bdd10)
![Organizadora de Eventos](https://github.com/user-attachments/assets/7274a575-be59-4448-920d-0714a40bc1d3)
![Beneficiário (Família que recebe as cestas básicas)](https://github.com/user-attachments/assets/748b029d-90b9-4ebb-b25e-8a5310d329fd)

## Histórias de Usuários

Com base na análise das personas forma identificadas as seguintes histórias de usuários:

|EU COMO... `PERSONA`| QUERO/PRECISO ... `FUNCIONALIDADE` |PARA ... `MOTIVO/VALOR`                 |
|--------------------|------------------------------------|----------------------------------------|
|Mariana Soares - Representante de uma ONG| Receber notificações de novas doações disponíveis de comerciantes e pessoas físicas| Que eu possa planejar melhor a distribuição dos alimentos e atender as famílias de forma mais eficiente|
|Mariana Soares - Representante de uma ONG| Poder acompanhar o histórico de doações recebidas| Que eu possa verificar a quantidade de alimentos que já recebemos e organizar melhor as cestas básicas|

|EU COMO... `PERSONA`| QUERO/PRECISO ... `FUNCIONALIDADE` |PARA ... `MOTIVO/VALOR`                 |
|--------------------|------------------------------------|----------------------------------------|
|Antônio Silva - Comerciante Varejista| Cadastrar facilmente os alimentos próximos do vencimento na plataforma| Que eu possa doar esses produtos rapidamente e evitar o desperdício|
|Antônio Silva - Comerciante Varejista| Receber sugestões de ONGs ou doadores que possam receber meus alimentos| Que eu possa garantir que as doações cheguem a quem realmente precisa de forma eficiente|

|EU COMO... `PERSONA`| QUERO/PRECISO ... `FUNCIONALIDADE` |PARA ... `MOTIVO/VALOR`                 |
|--------------------|------------------------------------|----------------------------------------|
|Carlos Lima – Pessoa Física| Poder fazer a doação de alimentos de forma simples e rápida através da plataforma| Que eu possa ajudar famílias carentes sem complicação|
|Carlos Lima – Pessoa Física| Receber uma confirmação de que minha doação foi recebida e está sendo distribuída| Que eu tenha a certeza de que minha contribuição está fazendo a diferença|

|EU COMO... `PERSONA`| QUERO/PRECISO ... `FUNCIONALIDADE` |PARA ... `MOTIVO/VALOR`                 |
|--------------------|------------------------------------|----------------------------------------|
|Lara Costa – Organizadora de Eventos Solidários| Cadastrar campanhas de doação no aplicativo| Que doadores e voluntários possam visualizar, participar e contribuir facilmente|
|Lara Costa – Organizadora de Eventos Solidários| Compartilhar minhas campanhas de arrecadação em redes sociais diretamente pelo app| Que mais pessoas saibam e possam contribuir com doações|

|EU COMO... `PERSONA`| QUERO/PRECISO ... `FUNCIONALIDADE` |PARA ... `MOTIVO/VALOR`                 |
|--------------------|------------------------------------|----------------------------------------|
|Maria Santos - Beneficiária| Ter a certeza de que os alimentos da cesta atendem às necessidades básicas de minha família| Que eu possa contar com a doação para uma alimentação adequada e saudável|
|Maria Santos - Beneficiária| Poder receber a cesta em casa ou em um local próximo| Que eu não precise gastar tempo e dinheiro com o deslocamento, facilitando o acesso à ajuda|

## Requisitos

As tabelas que se seguem apresentam os requisitos funcionais e não funcionais que detalham o escopo do projeto.

### Requisitos Funcionais

|ID    | Descrição do Requisito  | Prioridade |
|------|-----------------------------------------|----|
|RF-001| A aplicação deve permitir que o usuário avalie uma agência de intercâmbio com base na sua experiência| ALTA | 
|RF-002| A aplicação deve permitir que o usuário inclua comentários ao fazer uma avaliação de uma agência de intercâmbio    | ALTA |
|RF-003| A aplicação deve permitir que o usuário consulte todas as agências de intercâmbio cadastradas ordenando-as com base em suas notas | ALTA |

### Requisitos não Funcionais

|ID     | Descrição do Requisito  |Prioridade |
|-------|-------------------------|----|
|RNF-001| A aplicação deve ser responsiva | MÉDIA | 
|RNF-002| A aplicação deve processar requisições do usuário em no máximo 3s |  BAIXA | 

Com base nas Histórias de Usuário, enumere os requisitos da sua solução. Classifique esses requisitos em dois grupos:

- [Requisitos Funcionais
 (RF)](https://pt.wikipedia.org/wiki/Requisito_funcional):
 correspondem a uma funcionalidade que deve estar presente na
  plataforma (ex: cadastro de usuário).
- [Requisitos Não Funcionais
  (RNF)](https://pt.wikipedia.org/wiki/Requisito_n%C3%A3o_funcional):
  correspondem a uma característica técnica, seja de usabilidade,
  desempenho, confiabilidade, segurança ou outro (ex: suporte a
  dispositivos iOS e Android).
Lembre-se que cada requisito deve corresponder à uma e somente uma
característica alvo da sua solução. Além disso, certifique-se de que
todos os aspectos capturados nas Histórias de Usuário foram cobertos.

## Restrições

O projeto está restrito pelos itens apresentados na tabela a seguir.

|ID| Restrição                                             |
|--|-------------------------------------------------------|
|01| O projeto deverá ser entregue até o final do semestre |
|02| Não pode ser desenvolvido um módulo de backend        |


Enumere as restrições à sua solução. Lembre-se de que as restrições geralmente limitam a solução candidata.

> **Links Úteis**:
> - [O que são Requisitos Funcionais e Requisitos Não Funcionais?](https://codificar.com.br/requisitos-funcionais-nao-funcionais/)
> - [O que são requisitos funcionais e requisitos não funcionais?](https://analisederequisitos.com.br/requisitos-funcionais-e-requisitos-nao-funcionais-o-que-sao/)

## Diagrama de Casos de Uso

![uc-diagram](https://github.com/user-attachments/assets/1534bebf-f401-41d4-b338-b5213c43f954)
