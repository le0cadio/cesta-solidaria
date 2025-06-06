# Plano de Testes de Software

Os testes funcionais a serem realizados no aplicativo são descritos a seguir:

| **Caso de Teste** 	| **CT01 - Permitir que os usuários façam o seu cadastro** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-01 - A aplicação deve permitir que os usuários façam o seu cadastro. |
|**Objetivo do Teste** 	| verificar se a funcionalidade de cadastro de usuário está operando corretamente, garantindo que os usuários possam se registrar na aplicação com sucesso, de acordo com os requisitos especificados. |
| **Passos** 	|- Acessar a tela de cadastro.<br> - Preencher todos os campos obrigatórios corretamente (Nome,CPF ou CNPJ), E-mail, Senha, Confirmação de Senha, etc.).<br>- Clicar no botão "Cadastrar".<br>- Verificar se o sistema exibe uma mensagem de sucesso e redireciona o usuário para a tela de login ou página inicial. |
|**Critério de Êxito**|O usuário é cadastrado com sucesso e recebe uma confirmação adequada. |

| **Caso de Teste** 	| **CT02 - Permitir que os usuários cadastrados realizem o login.** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-01 - A aplicação deve permitir que os usuários façam o seu cadastro.<br>F-02 - A aplicação deve permitir que os usuários cadastrados realizem o login. |
|**Objetivo do Teste** 	| verificar se a funcionalidade de login de usuário está operando corretamente, garantindo que os usuários cadastrados possam acessar a aplicação com sucesso, de acordo com os requisitos especificados.|
| **Passos** 	| - Acessar a tela de login.<br> <br>- Inserir um Email, CPF ou CNPJ e senha que sejam válidos.<br>- Clicar no botão "Entrar".<br>- Verificar se o sistema permite o acesso e redireciona o usuário para a página inicial.<br> |
|**criterio de exito:**| O usuário é autenticado com sucesso e tem acesso ao sistema.|


| **Caso de Teste** 	| **CT03 - Oferecer uma doação de itens não perecíveis** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-03 - A aplicação deve permitir que doadores ofereçam doações de alimentos não perecíveis e cestas básicas completas. |
|**Objetivo do Teste** 	| Verificar se o doador consegue cadastrar uma nova oferta de doação de itens não perecíveis com sucesso. |
| **Passos** 	| - Fazer o login como doador. <br>- Clicar na opção de oferecer uma doação.<br>-Selecionar a opção de oferecer itens não perecíveis<br>- Preencher todos os campos do formulário.<br>- Clicar na opção de cadastrar a oferta. |
| **Critério de Êxito** | - O usuário é redirecionado para a página de detalhes da doação cadastrada e recebe uma mensagem de sucesso.  |


| **Caso de Teste** 	| **CT04 - Oferecer uma doação de cesta básica completa** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-03 - A aplicação deve permitir que doadores ofereçam doações de alimentos não perecíveis e cestas básicas completas. |
|**Objetivo do Teste** 	| Verificar se o doador consegue cadastrar uma nova oferta de doação de cesta básica de alimentos completa com sucesso. |
| **Passos** 	| - Fazer o login como doador. <br>- Clicar na opção de oferecer uma doação.<br>-Selecionar a opção de oferecer cestas completas<br>- Preencher todos os campos do formulário.<br>- Clicar na opção de cadastrar a oferta. |
| **Critério de Êxito** | - O usuário é redirecionado para a página de detalhes da doação cadastrada e recebe uma mensagem de sucesso.  |


| **Caso de Teste** 	| **CT05 - Solicitar uma doação de itens não perecíveis** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-04 - A aplicação deve permitir que ONGs solicitem doações de alimentos não perecíveis e cestas básicas completas. |
|**Objetivo do Teste** 	| Verificar se a ONG consegue cadastrar uma nova solicitação de doação de itens não perecíveis com sucesso. |
| **Passos** 	| - Fazer o login como ONG. <br>- Clicar na opção de solicitar uma doação.<br>-Selecionar a opção de solicitar itens não perecíveis<br>- Preencher todos os campos do formulário.<br>- Clicar na opção de cadastrar a solicitação. |
| **Critério de Êxito** | - O usuário é redirecionado para a página de detalhes da doação cadastrada e recebe uma mensagem de sucesso.  |


| **Caso de Teste** 	| **CT06 - Solicitar uma doação de cesta básica completa** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-04 - A aplicação deve permitir que ONGs solicitem doações de alimentos não perecíveis e cestas básicas completas. |
|**Objetivo do Teste** 	| Verificar se a ONG consegue cadastrar uma nova solicitação de doação de cesta básica de alimentos completa com sucesso. |
| **Passos** 	| - Fazer o login como ONG. <br>- Clicar na opção de solicitar uma doação.<br>-Selecionar a opção de solicitar cestas completas<br>- Preencher todos os campos do formulário.<br>- Clicar na opção de cadastrar a solicitação. |
| **Critério de Êxito** | - O usuário é redirecionado para a página de detalhes da doação cadastrada e recebe uma mensagem de sucesso.  |


| **Caso de Teste** 	| **CT07 - Gerenciar ofertas de doação cadastradas** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-05 - A aplicação deve permitir que doadores visualizem e gerenciem todas as ofertas de doação que cadastraram. |
|**Objetivo do Teste** 	| Verificar se a aplicação permite que usuários doadores gerenciem as ofertas de doações que cadastraram.|
| **Passos** 	| - Fazer o login como doador. <br>- Clicar na opção de gerenciar ofertas de doação.<br>- Navegar entre as abas e visualizar a lista de ofertas. <br>- Clicar em detalhes de uma oferta e visualizar as informações. <br> - Clicar no botão de editar a oferta, alterar pelo menos um dos campos e clicar em salvar as alterações. |
| **Critério de Êxito** | - O usuário consegue visualizar a lista de ofertas já cadastradas; <br> - O usuário consegue visualizar as informações da oferta corretamente; <br> - As informações editadas pelo usuário são salvas corretamente e ele recebe uma mensagem de confirmação. |


| **Caso de Teste** 	| **CT08 - Gerenciar solicitações de doação cadastradas** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-06 - A aplicação deve permitir que ONGs visualizem e gerenciem todas as solicitações de doação que cadastraram. |
|**Objetivo do Teste** 	| Verificar se a aplicação permite que ONGs gerenciem as solicitações de doações que cadastraram.|
| **Passos** 	| - Fazer o login como ONG. <br>- Clicar na opção de gerenciar solicitações de doação.<br>- Navegar entre as abas e visualizar a lista de solicitações. <br>- Clicar em detalhes de uma solicitação e visualizar as informações. <br> - Clicar no botão de editar a solicitação, alterar pelo menos um dos campos e clicar em salvar as alterações. |
| **Critério de Êxito** | - O usuário consegue visualizar a lista de solicitações já cadastradas; <br> - O usuário consegue visualizar as informações da solicitação corretamente; <br> - As informações editadas pelo usuário são salvas corretamente e ele recebe uma mensagem de confirmação. |

| **Caso de Teste** 	| **CT09 - Cancelar ofertas de doações** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-07 - A aplicação deve permitir que doadores cancelem ofertas de doações que cadastraram e justifiquem o cancelamento. |
|**Objetivo do Teste** 	|  Verificar se os usuários conseguem cancelar ofertas de doações e justifiquem o cancelamento.|
| **Passos** 	|  -Fazer login como doador;<br>- Acessar o painel do doador<br>- Clicar em gerenciar ofertas<br>- Selecionar a oferta de doação desejada<br>- Clicar em cancelar doação. |
|**Critério de Êxito** |  O usuário doador após realizar o cancelamento deverá receber uma confirmação, seja via push, e-mail ou alertas internos no sistema, podendo também verificar o cancelamento no status da doação. |
|  	|  	|

| **Caso de Teste** 	| **CT10 - Cancelar solicitações de doações** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-08 - A aplicação deve permitir que ONGs cancelem solicitações de doações que cadastraram e justifiquem o cancelamento. |
|**Objetivo do Teste** 	|  Verificar se os usuários conseguem cancelar solicitações de doações e justifiquem o cancelamento.|
| **Passos** 	|  -Fazer login como ONG;<br>- Acessar o painel de ONG<br>- Clicar em solicitações<br>- Selecionar solicitação<br>- Clicar em cancelar solicitação |
|**Critério de Êxito** |  O usuário de ONG após realizar o cancelamento deverá receber uma confirmação, seja via push, e-mail ou alertas internos no sistema, podendo também verificar o cancelamento no status da solicitação. |
|  	|  	|

| **Caso de Teste** 	| **CT11 - Visualizar as solicitações de doações disponíveis** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-09 - A aplicação deve permitir que doadores visualizem as doações solicitadas por ONGs em aberto no momento em seu estado. |
|**Objetivo do Teste**  | Verificar se os usuários doadores conseguem visualizar as solicitações de doações disponíveis. |
| **Passos** 	| - Fazer o cadastro no sistema como Doador Pessoa Física ou Doador Pessoa Jurídica<br>- Realizar login com um perfil de doador.<br> - Acessar o painel de doador <br> - Clicar em solitações de doações <br> - Visualizar as solicitações de doações disponíveis. |
|**Critério de Êxito** | O usuário doador deve conseguir fazer o login, acessar o painel e visualizar as solicitações de doações disponíveis. |
|  	|  	|

| **Caso de Teste** 	| **CT12 - Visualizar as ofertas de doações disponíveis** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-10 - A aplicação deve permitir que ONGs visualizem as doações oferecidas por doadores em aberto no momento em seu estado. |
|**Objetivo do Teste**  | Verificar se os usuários de ONGs conseguem visualizar as ofertas de doações disponíveis. |
| **Passos** 	| - Fazer o cadastro no sistema como ONG<br>- Realizar login com um perfil de ONG.<br>- Acessar o painel de ONG <br> - Clicar em ofertas de doações <br> - Visualizar as ofertas de doações cadastradas. |
|**Critério de Êxito** | O usuário de ONG deve conseguir fazer o login, acessar o painel e visualizar as ofertas de doações cadastradas. |
|  	|  	|

| **Caso de Teste** 	| **CT13 - Agendar a entrega da solicitação de doação** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-11 - A aplicação deve permitir que doadores aceitem uma solicitação de doação disponível e agendem um dos horários disponibilizados para retirada ou entrega. |
| **Objetivo do Teste** 	| Verificar se os doadores conseguem agendar um horário para entrega da doação solicitada por uma ONG |
| **Passos** 	| -Fazer login como doador</i> <br> - Acessar solicitações de doações cadastradas por ONGs; <br> - Clicar em uma das solicitações disponíveis; <br> - Aceitar a solicitação selecionada; <br> - Escolher um dos horários disponibilizados pela ONG e concluir o agendamento. |
|**Critério de Êxito** | O agendamento deve ser concluído corretamente e deve ser possível visualizá-lo na seção de gerenciamento de agendamentos da ONG e do doador envolvidos na transação. |
|  	|  	|

| **Caso de Teste** 	| **CT14 - Agendar a entrega da oferta doação** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-12 - A aplicação deve permitir que ONGs aceitem uma oferta de doação disponível e agendem um dos horários disponibilizados para retirada ou entrega. |
| **Objetivo do Teste** 	| Verificar se ONGs conseguem agendar um horário para entrega da doação cadastrada por um doador. |
| **Passos** 	| - Fazer login como ONG</i> <br> - Acessar ofertas de doações cadastradas por doadores; <br> - Clicar em uma das ofertas disponíveis; <br> - Aceitar a oferta selecionada; <br> - Escolher um dos horários disponibilizados pelo doador e concluir o agendamento. |
|**Critério de Êxito** | O agendamento deve ser concluído corretamente e deve ser possível visualizá-lo na seção de gerenciamento de agendamentos e do doador envolvidos na transação. |
|  	|  	|

| **Caso de Teste** 	| **CT15 - Gerenciar agendamentos** 	|
|---	|---	|
|**Requisito Associado** 	| RF-13 - A aplicação deve permitir que os usuários visualizem e gerenciem todos os seus agendamentos de entrega de doações. |
|**Objetivo do Teste** 	|  Verificar se os usuários conseguem gerenciar os seus agendamentos com sucesso.|
| **Passos** 	|  - Fazer login no sistema com qualquer tipo de perfil. <br> - Clicar na seção de gerenciar agendamentos. <br>- Navegar entre as abas e visualizar a lista de agendamentos. <br>- Clicar em gerenciar de um agendamento e visualizar as informações. <br> - Clicar no botão de reagendar, escolher uma opção de data diferente e concluir o reagendamento. <br> - Clicar no botão de cancelar agendamento, fornecer uma justificativa e confirmar cancelamento. |
|**Critério de Êxito** |  - - O usuário consegue visualizar a lista de agendamentos; <br> - O usuário consegue visualizar as informações do agendamento corretamente; <br> - A nova data selecionada é alterada corretamente; <br> - O agendamento é cancelado com sucesso. |
|  	|  	|


| **Caso de Teste** 	| **CT16 - Concluir uma doação** 	|
|---	|---	|
|**Requisito Associado** 	| RF-13 - A aplicação deve permitir que os usuários visualizem e gerenciem todos os seus agendamentos de entrega de doações. |
|**Objetivo do Teste** 	|  Verificar se os usuários conseguem concluir uma doação com sucesso.|
| **Passos** 	|  - Fazer login no sistema com qualquer tipo de perfil. <br> - Clicar na seção de gerenciar agendamentos. <br>- Clicar em gerenciar de um agendamento pendente e visualizar as informações. <br> - Clicar no botão de marcar como concluída;<br> - Registrar a data de conclusão e confirmar. |
|**Critério de Êxito** |  - A doação é concluída com sucesso e a data de conclusão é registrada nos detalhes do agendamento. |
|  	|  	|

| **Caso de Teste** 	| **CT17 - Enviar notificações sobre doações** 	|
|---	|---	|
|**Requisito Associado** | RF-14 - A aplicação deve enviar notificações a respeito de agendamentos, reagendamentos e cancelamentos de agendamentos de suas transações de doações. |
|**Objetivo do Teste** | Verificar se os usuários recebem corretamente as notificações em diferentes cenários relacionados às doações. |
|**Passos** | - Fazer login no sistema com qualquer tipo de perfil. <br> - Clicar no ícone de notificações no canto superior direito da página |
|**Critério de Êxito** | - Caso existam notificações, elas serão exibidas em um menu dropdown, com a data em que foi gerada, opção de marcar como lida ou excluir, e link para acessar as transações. <br> - Caso não exista notificação, uma mensagem de que não há novas notificações será exibida no dropdown. |
|  	|  	|