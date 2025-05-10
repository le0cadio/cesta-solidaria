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


| **Caso de Teste** 	| **CT03 - Exibir funcionalidades específicas de acordo com o perfil de usuário** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-03 - A aplicação deve exibir funcionalidades específicas de acordo com o perfil cadastrado (doadores de alimentos e organizações que recebem doações de alimentos). |
|**Objetivo do Teste** 	| Verificar se a aplicação exibe corretamente as funcionalidades adequadas para cada perfil de usuário (Doador PF, Doador PJ e ONG) após o login. |
| **Passos** 	| - Acessar a tela de login da aplicação. <br>- Inserir credenciais válidas de um Doador PF e realizar login.<br>- Verificar se a interface exibe funcionalidades específicas para doadores, como "Cadastrar Doação" e "Gerenciar Minhas Doações".<br>- Deslogar e realizar login com um Doador PJ.<br>- Verificar se as funcionalidades exibidas são compatíveis com este perfil.<br>- Deslogar e realizar login com um usuário ONG.<br>- Verificar se as funcionalidades exibidas incluem a opção de "Buscar Doações", "Solicitar Doação" e "Gerenciar Entregas". |
| **Critério de Êxito** | - Cada tipo de usuário deve visualizar apenas as funcionalidades destinadas ao seu perfil. <br>- Usuários não devem ter acesso a funcionalidades que não pertencem ao seu perfil.<br>- O sistema deve garantir a navegação correta sem erros ou inconsistências ao alternar entre os perfis.  |

| **Caso de Teste** 	| **CT04 - Cadastrar ofertas de doações de cestas básicas e alimentos não perecíveis** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-01 - A aplicação deve permitir que os usuários façam o seu cadastro.<br>RF-02 - A aplicação deve permitir que os usuários cadastrados realizem o login.<br>RF-03 - A aplicação deve exibir funcionalidades específicas de acordo com o perfil cadastrado (doadores de alimentos e organizações que recebem doações de alimentos).<br>RF-04 - A aplicação deve permitir que sejam cadastradas solicitações e ofertas de doações de alimentos não perecíveis e cestas básicas completas, incluindo detalhes de localização e horários disponíveis para entrega ou retirada, e a categorização de acordo com tipo, quantidade, urgência e validade do alimento. |
|**Objetivo do Teste** 	|Verificar se a aplicação permite que usuários doadores façam o cadastro de ofertas de doações de cestas completas e de itens não perecíveis avulsos, garantindo que todos os campos obrigatórios sejam preenchidos e exibidos corretamente.|
| **Passos** 	| 1. Fazer o cadastro no sistema como Doador Pessoa Física ou Doador Pessoa Jurídica<br>2. Realizar login com um perfil de doador.<br>3. Acessar a opção "Cadastrar Doação".<br>4. Selecionar a opção de doação de cestas básicas completas<br>5. Inserir os detalhes da doação, incluindo quantidade de cestas, localização e horários disponíveis.<br>5. Confirmar o cadastro e verificar se a doação aparece na listagem.<br>6. Acessar novamente a opção "Cadastrar Doação".<br>7. Selecionar a opção de doação de itens não perecíveis<br>8. Inserir os detalhes da doação, inclusive alimentos a doar, quantidade, localização e horários disponíveis<br>9. Confirmar o cadastro e verificar se a doação aparece na listagem. |
| **Critério de Êxito** | - As doações devem ser cadastradas corretamente e aparecer na listagem de doações.<br>- Todos os campos obrigatórios devem ser preenchidos e validados corretamente.<br>- O sistema deve impedir o cadastro de ofertas de doações sem informações essenciais.<br>- O usuário deve receber uma confirmação visual ou notificação após o cadastro bem-sucedido. |

| **Caso de Teste** 	| **CT05 - Cadastrar solicitações de cestas básicas e alimentos não perecíveis** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-01 - A aplicação deve permitir que os usuários façam o seu cadastro.<br>RF-02 - A aplicação deve permitir que os usuários cadastrados realizem o login.<br>RF-03 - A aplicação deve exibir funcionalidades específicas de acordo com o perfil cadastrado (doadores de alimentos e organizações que recebem doações de alimentos).<br>RF-04 - A aplicação deve permitir que sejam cadastradas solicitações e ofertas de doações de alimentos não perecíveis e cestas básicas completas, incluindo detalhes de localização e horários disponíveis para entrega ou retirada, e a categorização de acordo com tipo, quantidade, urgência e validade do alimento. |
|**Objetivo do Teste** 	|Verificar se a aplicação permite que ONGs façam o cadastro de solicitações de doações de cestas completas e de itens não perecíveis avulsos, garantindo que todos os campos obrigatórios sejam preenchidos e exibidos corretamente.|
| **Passos** 	| 1. Fazer o cadastro no sistema como ONG<br>2. Realizar login com um perfil de ONG.<br>3. Acessar a opção "Cadastrar Solicitação de Doação".<br>4. Selecionar a opção de doação de cestas básicas completas<br>5. Inserir os detalhes da doação a solicitar, incluindo quantidade de cestas, localização e horários disponíveis.<br>5. Confirmar o cadastro e verificar se a solicitação de doação aparece na listagem.<br>6. Acessar novamente a opção "Cadastrar Solicitação de Doação".<br>7. Selecionar a opção de doação de itens não perecíveis<br>8. Inserir os detalhes da doação, inclusive alimentos solicitados, quantidade, localização e horários disponíveis<br>9. Confirmar o cadastro e verificar se a solicitação de doação aparece na listagem. |
| **Critério de Êxito** | - As solicitações devem ser cadastradas corretamente e aparecer na listagem de solicitações.<br>- Todos os campos obrigatórios devem ser preenchidos e validados corretamente.<br>- O sistema deve impedir o cadastro de solicitações sem informações essenciais.<br>- O usuário deve receber uma confirmação visual ou notificação após o cadastro bem-sucedido. |

| **Caso de Teste** 	| **CT06 - Visualizar as ofertas de doações disponíveis** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-01 - A aplicação deve permitir que os usuários façam o seu cadastro.<br>RF-02 - A aplicação deve permitir que os usuários cadastrados realizem o login.<br>RF-03 - A aplicação deve exibir funcionalidades específicas de acordo com o perfil cadastrado (doadores de alimentos e organizações que recebem doações de alimentos).<br>RF-05 - A aplicação deve permitir a visualização das solicitações e ofertas de doações em aberto no momento. |
|**Objetivo do Teste**  | Verificar se os usuários doadores conseguem visualizar as solicitações de doações disponíveis. |
| **Passos** 	| - Fazer o cadastro no sistema como Doador Pessoa Física ou Doador Pessoa Jurídica<br>- Realizar login com um perfil de doador.<br> - Acessar o painel de doador <br> - Clicar em solitações de doações <br> - Visualizar as solicitações de doações disponíveis. |
|**Critério de Êxito** | O usuário doador deve conseguir fazer o login, acessar o painel e visualizar as solicitações de doações disponíveis. |
|  	|  	|

| **Caso de Teste** 	| **CT07 - Visualizar as solicitações de doações disponíveis** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-01 - A aplicação deve permitir que os usuários façam o seu cadastro.<br>RF-02 - A aplicação deve permitir que os usuários cadastrados realizem o login.<br>RF-03 - A aplicação deve exibir funcionalidades específicas de acordo com o perfil cadastrado (doadores de alimentos e organizações que recebem doações de alimentos).<br>RF-05 - A aplicação deve permitir a visualização das solicitações e ofertas de doações em aberto no momento. |
|**Objetivo do Teste**  | Verificar se os usuários de ONGs conseguem visualizar as ofertas de doações disponíveis. |
| **Passos** 	| - Fazer o cadastro no sistema como ONG<br>- Realizar login com um perfil de ONG.<br>- Acessar o painel de ONG <br> - Clicar em ofertas de doações <br> - Visualizar as ofertas de doações cadastradas. |
|**Critério de Êxito** | O usuário de ONG deve conseguir fazer o login, acessar o painel e visualizar as ofertas de doações cadastradas. |
|  	|  	|

| **Caso de Teste** 	| **CT08 - Filtrar as solicitações e ofertas de doações por localização e categorias** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-06 - A aplicação deve permitir que os usuários filtrem as solicitações e ofertas de doações exibidos de acordo com localização e categorias. |
|**Objetivo do Teste** 	| 1. Verificar se os usuários doadores conseguem filtrar as solicitações de doações por localização e categorias. <br> 2. Verificar se os usuários de ONGs conseguem filtrar as ofertas de doações por localização e categorias. |
| **Passos** 	| Contexto 1: O usuário fez o login como doador <br> - Acessar o painel de doador <br> - Clicar em solicitações de doações <br> - Clicar em filtros <br> - Selecionar o que deseja filtrar (localização e outras categorias) <br> - Aplicar filtros. <br> Contexto 2: O usuário fez login como ONG <br> - Acessar o painel de ONG <br> - Clicar em ofertas de doações <br> - Clicar em filtros <br> - Selecionar o que deseja filtrar (localização e outras categorias) <br> Aplicar filtros. |
|**Critério de Êxito** | O usuário doador deve conseguir fazer o login, acessar o painel de solicitações de doações e aplicar os filtros desejados. <br> O usuário de ONG deve conseguir fazer o login, acessar o painel de ofertas de doações e aplicar os filtros desejados. |
|  	|  	|

| **Caso de Teste** 	| **CT09 - Agendar a entrega da doação** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-07 - A aplicação deve permitir que os usuários agendem um dos horários disponibilizados para retirada ou entrega. |
| **Objetivo do Teste** 	| 1. Verificar se os doadores conseguem agendar um horário para entrega da doação solicitada por uma ONG; <br> 2. Verificar se ONGs conseguem agendar um horário para entrega da doação cadastrada por um doador. |
| **Passos** 	| <i>Contexto 1: O usuário fez o login como doador</i> <br> - Acessar solicitações de doações cadastradas por ONGs; <br> - Clicar em uma das solicitações disponíveis; <br> - Aceitar a solicitação selecionada; <br> - Escolher um dos horários disponibilizados pela ONG e concluir o agendamento. <br> <hr> <i>Contexto 2: O usuário fez o login como ONG</i> <br> - Acessar ofertas de doações cadastradas por doadores; <br> - Clicar em uma das ofertas disponíveis; <br> - Aceitar a oferta selecionada; <br> - Escolher um dos horários disponibilizados pelo doador e concluir o agendamento. |
|**Critério de Êxito** | O agendamento deve ser concluído corretamente e deve ser possível visualizá-lo na seção de gerenciamento de doações, tanto no perfil de doador quanto no perfil de ONG. |
|  	|  	|

| **Caso de Teste** 	| **CT10 - Visualizar lista de alimentos aceitos para doação** 	|
|---	|---	|
|**Requisito Associado** | RF-01 - A aplicação deve permitir que os usuários façam o seu cadastro.<br>RF-02 - A aplicação deve permitir que os usuários cadastrados realizem o login.<br>RF-03 - A aplicação deve exibir funcionalidades específicas de acordo com o perfil cadastrado (doadores de alimentos e organizações que recebem doações de alimentos).<br>RF-08 - A aplicação deve apresentar uma lista padrão de alimentos aceitos para cadastro de ofertas de doação, baseando-se na composição padrão de uma cesta básica de alimentos. |
|**Objetivo do Teste** | Verificar se a lista de alimentos não perecíveis aceitos para doação de itens avulsos é exibida corretamente para o usuário doador.  |
|**Passos** 	| - Fazer o cadastro no sistema como Doador Pessoa Física ou Doador Pessoa Jurídica<br>- Realizar login com um perfil de doador.<br> - Iniciar o cadastro de nova oferta de doação; <br> - Escolher a opção de cadastrar itens não perecíveis avulsos; <br> - Clicar no campo de seleção de itens para doação. |
|**Critério de Êxito** | Deve ser exibida uma lista suspensa com opções pré-definidas de alimentos não perecíveis aceitos em doações de itens avulsos. |
|  	|  	|

| **Caso de Teste** 	| **CT11 - Definir itens padrão da cesta básica de alimentos** 	|
|---	|---	|
|**Requisito Associado**| RF-09 - A aplicação deve permitir que organizações que recebem doações definam os itens da cesta básica de alimentos que serão aceitos para doação. |
|**Objetivo do Teste**| Verificar se ONGs conseguem definir os itens de sua cesta básica padrão corretamente. |
|**Passos**| <i>Contexto: O usuário fez o login como ONG</i> <br> - Acessar a página de configurações; <br> - Navegar até a seção de definição da cesta básica padrão; <br> - Adicionar os itens que que constituem a cesta básica de alimentos padrão solicitada pela ONG; <br> - Salvar as alterações.|
|**Critério de Êxito**| A configuração da cesta básica de alimentos da ONG é salva corretamente e é exibida como padrão na solicitação de novas doações. |
|  	|  	|

| **Caso de Teste** 	| **CT12 - Acompanhar progresso das doações** 	|
|---	|---	|
|**Requisito Associado** 	| RF-10 - A aplicação deve permitir que os usuários acompanhem o progresso das doações em que está contribuindo. |
|**Objetivo do Teste** 	|  Verificar se os usuários conseguem acompanhar o progresso das doações em que participam.|
| **Passos** 	|  Contexto: O usuário fez o login como doador <br>- Acessar o painel de doador<br>- Clicar em acompanhar doações<br>- Selecionar doação desejada<br>- Visualizar status da doação |
|**Critério de Êxito** |  A tela acompanhar doação deve retornar todas as doações em que o usuário participa, assim selecionada ele deve ser capaz de visualizar detalhes do status da doação. |
|  	|  	|

| **Caso de Teste** 	| **CT13 - Cancelar ofertas de doações** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-11 - A aplicação deve permitir que os usuários cancelem solicitações e ofertas de doações e justifiquem o cancelamento. |
|**Objetivo do Teste** 	|  Verificar se os usuários conseguem cancelar ofertas de doações e justifiquem o cancelamento.|
| **Passos** 	|  Contexto: O usuário fez o login como doador;<br>- Acessar o painel do doador<br>- Clicar em gerenciar ofertas<br>- Selecionar a oferta de doação desejada<br>- Clicar em cancelar doação. |
|**Critério de Êxito** |  O usuário doador após realizar o cancelamento deverá receber uma confirmação, seja via push, e-mail ou alertas internos no sistema, podendo também verificar o cancelamento no status da doação. |
|  	|  	|

| **Caso de Teste** 	| **CT14 - Cancelar solicitações de doações** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-11 - A aplicação deve permitir que os usuários cancelem solicitações e ofertas de doações e justifiquem o cancelamento. |
|**Objetivo do Teste** 	|  Verificar se os usuários conseguem cancelar solicitações de doações e justifiquem o cancelamento.|
| **Passos** 	|  Contexto: O usuário fez login como ONG;<br>- Acessar o painel de ONG<br>- Clicar em solicitações<br>- Selecionar solicitação<br>- Clicar em cancelar solicitação |
|**Critério de Êxito** |  O usuário de ONG após realizar o cancelamento deverá receber uma confirmação, seja via push, e-mail ou alertas internos no sistema, podendo também verificar o cancelamento no status da solicitação. |
|  	|  	|

| **Caso de Teste** 	| **CT15 - Enviar notificações sobre doações** 	|
|---	|---	|
|**Requisito Associado** | RF-012 - A aplicação deve enviar notificações a respeito de agendamentos, cancelamentos, alterações e novas solicitações ou ofertas de doações cadastrados. |
|**Objetivo do Teste** | Verificar se os usuários recebem corretamente as notificações em diferentes cenários relacionados às doações. |
|**Passos** | <i>Contexto: O usuário está logado como doador ou ONG</i> <br> - Realizar o agendamento de uma doação; <br> - Cancelar um agendamento existente; <br> - Alterar a data ou horário de um agendamento; <br> - Cadastrar uma nova solicitação (ONG) ou oferta de doação (doador). |
|**Critério de Êxito** | O usuário deve receber notificações instantâneas em cada uma das ações mencionadas, seja via push, e-mail ou alertas internos no sistema. |
|  	|  	|

| **Caso de Teste** 	| **CT16 - Visualizar histórico de doações** 	|
|---	|---	|
|**Requisito Associado** | RF-013 - A aplicação deve permitir que os usuários visualizem o histórico completo de doações em que participou. |
|**Objetivo do Teste** | Verificar se os usuários conseguem acessar e visualizar corretamente o histórico completo de doações feitas ou recebidas. |
|**Passos** | <i>Contexto: O usuário está logado como doador ou ONG</i> <br> - Acessar o perfil do usuário; <br> - Navegar até a seção "Histórico de Doações"; <br> - Visualizar a lista completa de doações realizadas e recebidas. |
|**Critério de Êxito** | A lista de doações deve exibir corretamente os registros, com data, horário, tipo (oferta ou solicitação) e status (realizada, cancelada, agendada). |
|  	|  	|

| **Caso de Teste** 	| **CT17 - Exibir gráficos e estatísticas de contribuições** 	|
|---	|---	|
|**Requisito Associado** | RF-014 - A aplicação deve exibir gráficos e estatísticas sobre as contribuições realizadas. |
|**Objetivo do Teste** | Verificar se os gráficos e estatísticas são apresentados corretamente com base nos dados de doações do usuário. |
|**Passos** | <i>Contexto: O usuário está logado como doador ou ONG</i> <br> - Acessar o painel de estatísticas no perfil; <br> - Visualizar os gráficos com dados de doações feitas ou recebidas; <br> - Verificar se os dados refletem corretamente o histórico do usuário. |
|**Critério de Êxito** | Os gráficos e estatísticas devem estar visíveis, atualizados e consistentes com os dados reais de doações realizadas pelo usuário. |
|  	|  	|
