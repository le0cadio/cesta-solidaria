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
|**Objetivo do Teste** 	|  |
| **Passos** 	|  |
|**Critério de Êxito** |  |
|  	|  	|

| **Caso de Teste** 	| **CT02 -** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-02 - A aplicação deve permitir que os usuários cadastrados realizem o login. |
|**Objetivo do Teste** 	|  |
| **Passos** 	|  |
|**Critério de Êxito** |  |
|  	|  	|

| **Caso de Teste** 	| **CT03 -** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-03 - A aplicação deve exibir funcionalidades específicas de acordo com o perfil cadastrado (doadores de alimentos e organizações que recebem doações de alimentos). |
|**Objetivo do Teste** 	|  |
| **Passos** 	|  |
|**Critério de Êxito** |  |
|  	|  	|

| **Caso de Teste** 	| **CT04 -** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-04 - A aplicação deve permitir que sejam cadastradas solicitações e ofertas de doações de alimentos não perecíveis e cestas básicas completas, incluindo detalhes de localização e horários disponíveis para entrega ou retirada, e a categorização de acordo com tipo, quantidade, urgência e validade do alimento. |
|**Objetivo do Teste** 	|  |
| **Passos** 	|  |
|**Critério de Êxito** |  |
|  	|  	|

| **Caso de Teste** 	| **CT05 -** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-05 - A aplicação deve permitir a visualização das solicitações e ofertas de doações em aberto no momento. |
|**Objetivo do Teste** 	|  |
| **Passos** 	|  |
|**Critério de Êxito** |  |
|  	|  	|

| **Caso de Teste** 	| **CT06 -** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-06 - A aplicação deve permitir que os usuários filtrem as solicitações e ofertas de doações exibidos de acordo com localização e categorias. |
|**Objetivo do Teste** 	|  |
| **Passos** 	|  |
|**Critério de Êxito** |  |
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
|**Objetivo do Teste** 	|  |
| **Passos** 	|  |
|**Critério de Êxito** |  |
|  	|  	|

| **Caso de Teste** 	| **CT11 -** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-11 - A aplicação deve permitir que os usuários cancelem solicitações e ofertas de doações e justifiquem o cancelamento. |
|**Objetivo do Teste** 	|  |
| **Passos** 	|  |
|**Critério de Êxito** |  |
|  	|  	|

| **Caso de Teste** 	| **CT12 -** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-12 - A aplicação deve enviar notificações a respeito de agendamentos, cancelamentos, alterações e novas solicitações ou ofertas de doações cadastrados. |
|**Objetivo do Teste** 	|  |
| **Passos** 	|  |
|**Critério de Êxito** |  |
|  	|  	|

| **Caso de Teste** 	| **CT13 -** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-13 - A aplicação deve permitir que os usuários visualizem o histórico completo de doações em que participou. |
|**Objetivo do Teste** 	|  |
| **Passos** 	|  |
|**Critério de Êxito** |  |
|  	|  	|

| **Caso de Teste** 	| **CT14 -** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-14 - A aplicação deve exibir gráficos e estatísticas sobre as contribuições realizadas. |
|**Objetivo do Teste** 	|  |
| **Passos** 	|  |
|**Critério de Êxito** |  |
|  	|  	|