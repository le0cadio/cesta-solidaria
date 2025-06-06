# Especificações do Projeto

Definição do problema e ideia de solução a partir da perspectiva do usuário. É composta pela definição do  diagrama de personas, histórias de usuários, requisitos funcionais e não funcionais além das restrições do projeto.

## Personas

![Representante de uma ONG - Distribuição de Cestas Básicas](https://github.com/user-attachments/assets/7ee6877d-0c0c-43d8-a4b5-e37e218d5667)
![Comerciante varejista (1)](https://github.com/user-attachments/assets/4a74df65-c626-4057-a866-039cc85e653d)
![Pessoa Física (Doador Individual)](https://github.com/user-attachments/assets/001dabfa-60d3-4e95-9be5-1762a76bdd10)
![Organizadora de Eventos](https://github.com/user-attachments/assets/7274a575-be59-4448-920d-0714a40bc1d3)
![Beneficiário (Família que recebe as cestas básicas)](https://github.com/user-attachments/assets/748b029d-90b9-4ebb-b25e-8a5310d329fd)

## Histórias de Usuários

Com base na análise das personas foram identificadas as seguintes histórias de usuários:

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
|RF-001| A aplicação deve permitir que os usuários façam o seu cadastro. | ALTA |
|RF-002| A aplicação deve permitir que os usuários cadastrados realizem o login. | ALTA |
|RF-003| A aplicação deve permitir que doadores ofereçam doações de alimentos não perecíveis e cestas básicas completas. | ALTA |
|RF-004| A aplicação deve permitir que ONGs solicitem doações de alimentos não perecíveis e cestas básicas completas. | ALTA |
|RF-005| A aplicação deve permitir que doadores visualizem e gerenciem todas as ofertas de doação que cadastraram. | MÉDIA |
|RF-006| A aplicação deve permitir que ONGs visualizem e gerenciem todas as solicitações de doação que cadastraram. | MÉDIA |
|RF-007| A aplicação deve permitir que doadores cancelem ofertas de doações que cadastraram e justifiquem o cancelamento. | MÉDIA |
|RF-008| A aplicação deve permitir que ONGs cancelem solicitações de doações que cadastraram e justifiquem o cancelamento. | MÉDIA |
|RF-009| A aplicação deve permitir que doadores visualizem as doações solicitadas por ONGs em aberto no momento em seu estado. | ALTA |
|RF-010| A aplicação deve permitir que ONGs visualizem as doações oferecidas por doadores em aberto no momento em seu estado. | ALTA |
|RF-011| A aplicação deve permitir que doadores aceitem uma solicitação de doação disponível e agendem um dos horários disponibilizados para retirada ou entrega. | ALTA |
|RF-012| A aplicação deve permitir que ONGs aceitem uma oferta de doação disponível e agendem um dos horários disponibilizados para retirada ou entrega. | ALTA |
|RF-013| A aplicação deve permitir que os usuários visualizem e gerenciem todos os seus agendamentos de entrega de doações. | MÉDIA |
|RF-014| A aplicação deve enviar notificações a respeito de agendamentos, reagendamentos e cancelamentos de agendamentos de suas transações de doações.  | MÉDIA |


### Requisitos não Funcionais

|ID     | Descrição do Requisito  |Prioridade |
|-------|-------------------------|----|
|RNF-001| O sistema deve ser compatível com os principais navegadores do mercado: Google Chrome, Firefox e Microsoft Edge. | ALTA | 
|RNF-002| O sistema deve utilizar um banco de dados relacional. | ALTA |
|RNF-003| O sistema deve ser responsivo, permitindo a visualização em dispositivos com diferentes tamanhos de tela de forma adequada. | ALTA |
|RNF-004| O sistema deve permitir múltiplos acessos simultâneos. | ALTA |
|RNF-005| O sistema deve possuir uma interface simples e intuitiva para facilitar o uso. | MÉDIA |
|RNF-006| O sistema deve ser desenvolvido com código bem estruturado, seguindo as melhores práticas. | MÉDIA |


## Restrições

O projeto está restrito pelos itens apresentados nas tabelas a seguir.

|ID| Restrições de gestão                                  |
|--|-------------------------------------------------------|
|01| O projeto deverá ser entregue até o final do semestre letivo; |
|02| O projeto deverá ser desenvolvido utilizando ferramentas e softwares gratuitos ou com licenças acadêmicas, de forma que todos os membros da equipe tenham acesso às tecnologias necessárias. |
|03| O projeto deverá ser desenvolvido utilizando uma metodologia ágil, com reuniões semanais de acompanhamento para garantir o controle das atividades e o cumprimento do cronograma estabelecido. |


|ID| Restrições de negócio                                 |
|--|-------------------------------------------------------|
|01| O sistema deve estar em conformidade com a Lei nº 14.016/2020, que dispõe sobre o combate ao desperdício de alimentos e a doação de excedentes de alimentos para o consumo humano. |
|02| As doações devem seguir a Portaria MDS nº 966/2024, que define a relação de alimentos que podem compor a Cesta Básica de Alimentos. |
|03| Organizações que irão receber doações de alimentos precisam ter CNPJ ativo. |
|04| O sistema não pode permitir a revenda de doações, apenas a distribuição gratuita para beneficiários finais. |
|05| O backend precisa ser implementado utilizando C#. |


## Diagrama de Casos de Uso

<img src="img/diagrama-uc.png">
