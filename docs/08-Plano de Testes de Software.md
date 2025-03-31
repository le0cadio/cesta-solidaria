# Plano de Testes de Software

<span style="color:red">Pré-requisitos: <a href="2-Especificação do Projeto.md"> Especificação do Projeto</a></span>, <a href="3-Projeto de Interface.md"> Projeto de Interface</a>
 
> **Links Úteis**:
> - [IBM - Criação e Geração de Planos de Teste](https://www.ibm.com/developerworks/br/local/rational/criacao_geracao_planos_testes_software/index.html)
> - [Práticas e Técnicas de Testes Ágeis](http://assiste.serpro.gov.br/serproagil/Apresenta/slides.pdf)
> -  [Teste de Software: Conceitos e tipos de testes](https://blog.onedaytesting.com.br/teste-de-software/)
> - [Criação e Geração de Planos de Teste de Software](https://www.ibm.com/developerworks/br/local/rational/criacao_geracao_planos_testes_software/index.html)
> - [Ferramentas de Test para Java Script](https://geekflare.com/javascript-unit-testing/)
> - [UX Tools](https://uxdesign.cc/ux-user-research-and-user-testing-tools-2d339d379dc7)

Os testes funcionais a serem realizados no aplicativo são descritos a seguir:

| **Caso de Teste** 	| **CT01 -** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-01 - A aplicação deve permitir que os usuários façam o seu cadastro. |
|**Objetivo do Teste** 	| verificar se a funcionalidade de cadastro de usuário está operando corretamente, garantindo que os usuários possam se registrar na aplicação com sucesso, de acordo com os requisitos especificados. |
| **Passos** 	|

**Caso de Teste 1 - Cadastro bem-sucedido**

Passos:

- Acessar a tela de cadastro.

- Preencher todos os campos obrigatórios corretamente (Nome,CPF ou CNPJ), E-mail, Senha, Confirmação de Senha, etc.).

- Clicar no botão "Cadastrar".

- Verificar se o sistema exibe uma mensagem de sucesso e redireciona o usuário para a tela de login ou página inicial.

- Critério de Êxito: O usuário é cadastrado com sucesso e recebe uma confirmação adequada.

**Caso de Teste 2 - Cadastro com campos obrigatórios em branco**

Passos:

- Acessar a tela de cadastro.

- Deixar um ou mais campos obrigatórios em branco.

- Clicar no botão "Cadastrar".

- Verificar se o sistema exibe mensagens de erro informando os campos obrigatórios que nao foram preenchidos.

- Critério de Êxito: O sistema nao permite o cadastro e exibe mensagens de erro apropriadas.

**Caso de Teste 3 - Cadastro com e-mail já existente**

Passos:

- Acessar a tela de cadastro.

- Preencher os campos obrigatórios utilizando um e-mail já cadastrado.

- Clicar no botão "Cadastrar".

- Verificar se o sistema exibe uma mensagem informando que o e-mail já está sendo usado.

- Critério de Êxito: O sistema bloqueia o cadastro e informa que o e-mail já está registrado.

**Caso de Teste 4 - Cadastro com senha e confirmação de senha diferentes**

Passos:

- Acessar a tela de cadastro.

- Preencher os campos obrigatórios.

- Informar uma senha no campo "Senha" e uma outra senha diferente no campo "Confirmação de Senha".

- Clicar no botão "Cadastrar".

- Verificar se o sistema exibe uma mensagem de erro informando que as senhas não sao iguais.

- Critério de Êxito: O sistema impede o cadastro e exibe uma mensagem de erro adequada.

**Caso de Teste 5 - Cadastro com formato de e-mail inválido**

Passos:

- Acessar a tela de cadastro.

- Preencher os campos obrigatórios.

- Informar um e-mail em formato inválido

- Clicar no botão "Cadastrar".

- Verificar se o sistema exibe uma mensagem de erro informando o formato incorreto do e-mail.

| **Caso de Teste** 	| **CT02 -** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-02 - A aplicação deve permitir que os usuários cadastrados realizem o login. |
|**Objetivo do Teste** 	| verificar se a funcionalidade de login de usuário está operando corretamente, garantindo que os usuários cadastrados possam acessar a aplicação com sucesso, de acordo com os requisitos especificados.|
| **Passos** 	| 

**Caso de Teste 1 - Login bem-sucedido**

Passos:

- Acessar a tela de login.

- Inserir um Email, CPF ou CNPJ e senha que sejam válidos.

- Clicar no botão "Entrar".

- Verificar se o sistema permite o acesso e redireciona o usuário para a página inicial.

- Critério de Êxito: O usuário é autenticado com sucesso e tem acesso ao sistema.

**Caso de Teste 2 - Login com senha incorreta**

Passos:

- Acessar a tela de login.

- Inserir um Email, CPF ou CNPJ cadastrado e uma senha incorreta.

- Clicar no botão "Entrar".

- Verificar se o sistema exibe uma mensagem de erro informando credenciais inválidas.

- Critério de Êxito: O sistema impede o login e exibe a mensagem de erro apropriada.

**Caso de Teste 3 - Login com Email não cadastrado**

Passos:

- Acessar a tela de login.

- Inserir um Email,CPF ou CNPJ não cadastrado e uma senha válida.

- Clicar no botão "Entrar".

- Verificar se o sistema exibe uma mensagem informando que o Email, CPF ou CNPJ não está registrado.

- Critério de Êxito: O sistema impede o login e exibe uma mensagem de erro adequada.

**Caso de Teste 4 - Login com campos vazios**

Passos:

- Acessar a tela de login.

- Deixar o campo de Email e/ou senha em branco.

- Clicar no botão "Entrar".

- Verificar se o sistema exibe mensagens informando que os campos são obrigatórios.

- Critério de Êxito: O sistema impede o login e exibe mensagens de erro apropriadas.

**Caso de Teste 5 - Login com formato de Email inválido**

Passos:

- Acessar a tela de login.

- Inserir um email em formato inválido

- Inserir uma senha válida.

- Clicar no botão "Entrar".

- Verificar se o sistema exibe uma mensagem informando o formato incorreto do Email.

- Critério de Êxito: O sistema impede o login e exibe uma mensagem de erro adequada.

| **Caso de Teste** 	| **CT03 -** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-03 - A aplicação deve exibir funcionalidades específicas de acordo com o perfil cadastrado (doadores de alimentos e organizações que recebem doações de alimentos). |
|**Objetivo do Teste** 	| Verificar se a aplicação exibe corretamente as funcionalidades adequadas para cada perfil de usuário (Doador PF, Doador PJ e ONG) após o login. |
| **Passos** 	| 
- Acessar a tela de login da aplicação.

- Inserir credenciais válidas de um Doador PF e realizar login.

- Verificar se a interface exibe funcionalidades específicas para doadores, como "Cadastrar Doação" e "Gerenciar Minhas Doações".

- Deslogar e realizar login com um Doador PJ.

- Verificar se as funcionalidades exibidas são compatíveis com este perfil.

- Deslogar e realizar login com um usuário ONG.

- Verificar se as funcionalidades exibidas incluem a opção de "Buscar Doações", "Solicitar Doação" e "Gerenciar Entregas". 

|**Critério de Êxito** |
- Cada tipo de usuário deve visualizar apenas as funcionalidades destinadas ao seu perfil.

- Usuários não devem ter acesso a funcionalidades que não pertencem ao seu perfil.

- O sistema deve garantir a navegação correta sem erros ou inconsistências ao alternar entre os perfis.  

| **Caso de Teste** 	| **CT04 -** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-04 - A aplicação deve permitir que sejam cadastradas solicitações e ofertas de doações de alimentos não perecíveis e cestas básicas completas, incluindo detalhes de localização e horários disponíveis para entrega ou retirada, e a categorização de acordo com tipo, quantidade, urgência e validade do alimento. |
|**Objetivo do Teste** 	|Verificar se a aplicação permite corretamente o cadastro de solicitações e ofertas de doações, garantindo que todos os campos obrigatórios sejam preenchidos e exibidos corretamente.
  |
| **Passos** 	| 
1. Acessar a aplicação e realizar login com um perfil de doador ou ONG.
2. Para um Doador: Acessar a opção "Cadastrar Doação".
3. Inserir os detalhes da doação, incluindo tipo de alimento, quantidade, validade, localização e horários disponíveis.
4. Confirmar o cadastro e verificar se a doação aparece na listagem.
5. Para uma ONG: Acessar a opção "Solicitar Doação".
6. Inserir os detalhes da solicitação, incluindo tipo de alimento, quantidade, urgência, localização e horários disponíveis.
7. Confirmar o cadastro e verificar se a solicitação aparece na listagem. 


**Critério de Êxito**  - As doações e solicitações devem ser cadastradas corretamente e aparecer na listagem de doações/solicitações.
- Todos os campos obrigatórios devem ser preenchidos e validados corretamente.
- O sistema deve impedir o cadastro de solicitações ou doações sem informações essenciais.
- O usuário deve receber uma confirmação visual ou notificação após o cadastro bem-sucedido. 

| **Caso de Teste** 	| **CT05 - Visualizar as solicitações e ofertas de doações disponíveis** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-05 - A aplicação deve permitir a visualização das solicitações e ofertas de doações em aberto no momento. |
|**Objetivo do Teste**  | 1. Verificar se os usuários doadores conseguem visualizar as solicitações de doações disponíveis. <br> 2. Verificar se os usuários de ONGs conseguem visualizar as ofertas de doações disponíveis. |
| **Passos** 	| Contexto 1: O usuário fez o login como doador <br> - Acessar o painel de doador <br> - Clicar em solitições de doações <br> - Visualizar as solicitações de doações disponíveis. <br> Contexto 2: O usuário fez login como ONG <br> - Acessar o painel de ONG <br> - Clicar em ofertas de doações <br> - Visualizar as ofertas de doações cadastradas. |
|**Critério de Êxito** | O usuário doador deve conseguir fazer o login, acessar o painel e visualizar as solicitações de doações disponíveis. <br> O usuário de ONG deve conseguir fazer o login, acessar o painel e visualizar as ofertas de doações cadastradas. |
|  	|  	|

| **Caso de Teste** 	| **CT06 - Filtrar as solicitações e ofertas de doações por localização e categorias** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-06 - A aplicação deve permitir que os usuários filtrem as solicitações e ofertas de doações exibidos de acordo com localização e categorias. |
|**Objetivo do Teste** 	| 1. Verificar se os usuários doadores conseguem filtrar as solicitações de doações por localização e categorias. <br> 2. Verificar se os usuários de ONGs conseguem filtrar as ofertas de doações por localização e categorias. |
| **Passos** 	| Contexto 1: O usuário fez o login como doador <br> - Acessar o painel de doador <br> - Clicar em solicitações de doações <br> - Clicar em filtros <br> - Selecionar o que deseja filtrar (localização e outras categorias) <br> - Aplicar filtros. <br> Contexto 2: O usuário fez login como ONG <br> - Acessar o painel de ONG <br> - Clicar em ofertas de doações <br> - Clicar em filtros <br> - Selecionar o que deseja filtrar (localização e outras categorias) <br> Aplicar filtros. |
|**Critério de Êxito** | O usuário doador deve conseguir fazer o login, acessar o painel de solicitações de doações e aplicar os filtros desejados. <br> O usuário de ONG deve conseguir fazer o login, acessar o painel de ofertas de doações e aplicar os filtros desejados. |
|  	|  	|

| **Caso de Teste** 	| **CT07 - Agendar a entrega da doação** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-07 - A aplicação deve permitir que os usuários agendem um dos horários disponibilizados para retirada ou entrega. |
| **Objetivo do Teste** 	| 1. Verificar se os doadores conseguem agendar um horário para entrega da doação solicitada por uma ONG; <br> 2. Verificar se ONGs conseguem agendar um horário para entrega da doação cadastrada por um doador. |
| **Passos** 	| <i>Contexto 1: O usuário fez o login como doador</i> <br> - Acessar solicitações de doações cadastradas por ONGs; <br> - Clicar em uma das solicitações disponíveis; <br> - Aceitar a solicitação selecionada; <br> - Escolher um dos horários disponibilizados pela ONG e concluir o agendamento. <br> <hr> <i>Contexto 2: O usuário fez o login como ONG</i> <br> - Acessar ofertas de doações cadastradas por doadores; <br> - Clicar em uma das ofertas disponíveis; <br> - Aceitar a oferta selecionada; <br> - Escolher um dos horários disponibilizados pelo doador e concluir o agendamento. |
|**Critério de Êxito** | O agendamento deve ser concluído corretamente e deve ser possível visualizá-lo na seção de gerenciamento de doações, tanto no perfil de doador quanto no perfil de ONG. |
|  	|  	|

| **Caso de Teste** 	| **CT08 - Visualizar lista de alimentos aceitos para doação** 	|
|---	|---	|
|**Requisito Associado** | RF-08 - A aplicação deve apresentar uma lista padrão de alimentos aceitos para cadastro de ofertas de doação, baseando-se na composição padrão de uma cesta básica de alimentos. |
|**Objetivo do Teste** | Verificar se a lista de alimentos não perecíveis aceitos para doação de itens avulsos é exibida corretamente para o usuário doador.  |
|**Passos** 	| <i>Contexto: O usuário fez o login como doador</i> <br> - Iniciar o cadastro de nova oferta de doação; <br> - Escolher a opção de cadastrar itens avulsos de cesta básica; <br> - Clicar no campo de seleção de itens para doação. |
|**Critério de Êxito** | Deve ser exibida uma lista suspensa com opções pré-definidas de alimentos não perecíveis aceitos em doações de itens avulsos. |
|  	|  	|

| **Caso de Teste** 	| **CT09 - Definir itens padrão da cesta básica de alimentos** 	|
|---	|---	|
|**Requisito Associado**| RF-09 - A aplicação deve permitir que organizações que recebem doações definam os itens da cesta básica de alimentos que serão aceitos para doação. |
|**Objetivo do Teste**| Verificar se ONGs conseguem definir os itens de sua cesta básica padrão corretamente. |
|**Passos**| <i>Contexto: O usuário fez o login como ONG</i> <br> - Acessar a página de configurações; <br> - Navegar até a seção de definição da cesta básica padrão; <br> - Adicionar os itens que que constituem a cesta básica de alimentos padrão solicitada pela ONG; <br> - Salvar as alterações.|
|**Critério de Êxito**| A configuração da cesta básica de alimentos da ONG é salva corretamente e é exibida como padrão na solicitação de novas doações. |
|  	|  	|

| **Caso de Teste** 	| **CT10 -** 	|
|---	|---	|
|**Requisito Associado** 	| RF-10 - A aplicação deve permitir que os usuários acompanhem o progresso das doações em que está contribuindo. |
|**Objetivo do Teste** 	|  Verificar se os usuários conseguem acompanhar o progresso das doações em que participam.|
| **Passos** 	|  Contexto: O usuário fez o login como doador 

- Acessar o painel de doador 
- Clicar em acompanhar doações 
- Selecionar doação desejada 
- Visualizar status da doação 

|
|**Critério de Êxito** |  A tela acompanhar doação deve retornar todas as doações em que o usuário participa, assim selecionada ele deve ser capaz de visualizar detalhes do status da doação. |
|  	|  	|

| **Caso de Teste** 	| **CT11 -** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-11 - A aplicação deve permitir que os usuários cancelem solicitações e ofertas de doações e justifiquem o cancelamento. |
|**Objetivo do Teste** 	|  Verificar se os usuários conseguem cancelar solicitações e ofertas de doações e justifiquem o cancelamento.|
| **Passos** 	|  Contexto 1: O usuário fez o login como doador;
- Acessar o painel do doador 
- Clicar em acompanhar doações 
- Selecionar doação desejada 
- Clicar em cancelar doação

Contexto 2: O usuário fez login como ONG;
- Acessar o painel de ONG 
- Clicar em solicitações 
- Selecionar solicitação 
- Clicar em cancelar solicitação |
|**Critério de Êxito** |  O usuário doador após realizar o cancelamento deverá receber uma confirmação, seja via push, e-mail ou alertas internos no sistema, podendo também verificar o cancelamento no status da doação. 

O usuário de ONG após realizar o cancelamento deverá receber uma confirmação, seja via push, e-mail ou alertas internos no sistema, podendo também verificar o cancelamento no status da solicitação. |
|  	|  	|

| **Caso de Teste** 	| **CT12 - Enviar notificações sobre doações** 	|
|---	|---	|
|**Requisito Associado** | RF-012 - A aplicação deve enviar notificações a respeito de agendamentos, cancelamentos, alterações e novas solicitações ou ofertas de doações cadastrados. |
|**Objetivo do Teste** | Verificar se os usuários recebem corretamente as notificações em diferentes cenários relacionados às doações. |
|**Passos** | <i>Contexto: O usuário está logado como doador ou ONG</i> <br> - Realizar o agendamento de uma doação; <br> - Cancelar um agendamento existente; <br> - Alterar a data ou horário de um agendamento; <br> - Cadastrar uma nova solicitação (ONG) ou oferta de doação (doador). |
|**Critério de Êxito** | O usuário deve receber notificações instantâneas em cada uma das ações mencionadas, seja via push, e-mail ou alertas internos no sistema. |
|  	|  	|

| **Caso de Teste** 	| **CT13 - Visualizar histórico de doações** 	|
|---	|---	|
|**Requisito Associado** | RF-013 - A aplicação deve permitir que os usuários visualizem o histórico completo de doações em que participou. |
|**Objetivo do Teste** | Verificar se os usuários conseguem acessar e visualizar corretamente o histórico completo de doações feitas ou recebidas. |
|**Passos** | <i>Contexto: O usuário está logado como doador ou ONG</i> <br> - Acessar o perfil do usuário; <br> - Navegar até a seção "Histórico de Doações"; <br> - Visualizar a lista completa de doações realizadas e recebidas. |
|**Critério de Êxito** | A lista de doações deve exibir corretamente os registros, com data, horário, tipo (oferta ou solicitação) e status (realizada, cancelada, agendada). |
|  	|  	|

| **Caso de Teste** 	| **CT14 - Exibir gráficos e estatísticas de contribuições** 	|
|---	|---	|
|**Requisito Associado** | RF-014 - A aplicação deve exibir gráficos e estatísticas sobre as contribuições realizadas. |
|**Objetivo do Teste** | Verificar se os gráficos e estatísticas são apresentados corretamente com base nos dados de doações do usuário. |
|**Passos** | <i>Contexto: O usuário está logado como doador ou ONG</i> <br> - Acessar o painel de estatísticas no perfil; <br> - Visualizar os gráficos com dados de doações feitas ou recebidas; <br> - Verificar se os dados refletem corretamente o histórico do usuário. |
|**Critério de Êxito** | Os gráficos e estatísticas devem estar visíveis, atualizados e consistentes com os dados reais de doações realizadas pelo usuário. |
|  	|  	|
