# Registro de Testes de Software

<span style="color:red">Pré-requisitos: <a href="3-Projeto de Interface.md"> Projeto de Interface</a></span>, <a href="8-Plano de Testes de Software.md"> Plano de Testes de Software</a>

Para cada caso de teste definido no Plano de Testes de Software, realize o registro das evidências dos testes feitos na aplicação pela equipe, que comprovem que o critério de êxito foi alcançado (ou não!!!). Para isso, utilize uma ferramenta de captura de tela que mostre cada um dos casos de teste definidos (obs.: cada caso de teste deverá possuir um vídeo do tipo _screencast_ para caracterizar uma evidência do referido caso).

| **Caso de Teste** 	| **CT01 - Permitir que os usuários façam o seu cadastro** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-01 - A aplicação deve permitir que os usuários façam o seu cadastro. |
|**Objetivo do Teste** 	| verificar se a funcionalidade de cadastro de usuário está operando corretamente, garantindo que os usuários possam se registrar na aplicação com sucesso, de acordo com os requisitos especificados. |

**Registro de evidência** 

Foi possível cadastrar com sucesso os três tipos de usuário: Doador Pessoa Física, Doador Pessoa Jurídica e ONG (dados fictícios). Próximo passo para a próxima etapa: testar um caso de insucesso, no qual o sistema não permite conclusão do cadastro quando os dados são inseridos em formato inválido e/ou algum dado obrigatório não é inserido.

https://github.com/user-attachments/assets/62e9a75b-0ae7-46c7-b108-6690bdd09af7

<hr>

| **Caso de Teste** 	| **CT02 - Permitir que os usuários cadastrados realizem o login.** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-01 - A aplicação deve permitir que os usuários façam o seu cadastro.<br>RF-02 - A aplicação deve permitir que os usuários cadastrados realizem o login. |

**Registro de evidência**

Foi possível fazer o login com sucesso tanto em um perfil de doador quanto em um perfil de ONG. Além disso, o usuário consegue acessar opções de gerenciamento de sua conta: visualizar detalhes, editar e excluir. Próximo passo para a próxima etapa: testar um caso de insucesso, no qual o sistema não permite conclusão do login quando os dados são inseridos em formato inválido e/ou ainda não foram cadastrados.

https://github.com/user-attachments/assets/08685639-4db6-4313-803a-eea4f8a9f243

<hr>

| **Caso de Teste** 	| **CT03 - Exibir funcionalidades específicas de acordo com o perfil de usuário** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-03 - A aplicação deve exibir funcionalidades específicas de acordo com o perfil cadastrado (doadores de alimentos e organizações que recebem doações de alimentos). |
|Registro de evidência |  |

<hr>

| **Caso de Teste** 	| **CT04 - Cadastrar ofertas de doações de cestas básicas e alimentos não perecíveis** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-01 - A aplicação deve permitir que os usuários façam o seu cadastro.<br>RF-02 - A aplicação deve permitir que os usuários cadastrados realizem o login.<br>RF-03 - A aplicação deve exibir funcionalidades específicas de acordo com o perfil cadastrado (doadores de alimentos e organizações que recebem doações de alimentos).<br>RF-04 - A aplicação deve permitir que sejam cadastradas solicitações e ofertas de doações de alimentos não perecíveis e cestas básicas completas, incluindo detalhes de localização e horários disponíveis para entrega ou retirada, e a categorização de acordo com tipo, quantidade, urgência e validade do alimento. |

**Registro de evidência**

Foi possível fazer o cadastro de ofertas de cestas completas corretamente. Porém, ao cadastrar ofertas de itens não perecíveis, os itens selecionados não foram reconhecidos, e o sistema manteve seu valor de inicialização (0). Esse erro aconteceu porque o nome da propriedade referente ao item foi escrita de forma incorreta e não foi reconhecida. 

https://github.com/user-attachments/assets/7dcf299a-dd93-4f74-8d75-25570f4a3ecf

O erro foi corrigido e os itens foram cadastrados corretamente, como mostra a imagem a seguir:

![Itens_Corrigidos](https://github.com/user-attachments/assets/157d3147-334a-4368-83ee-70218a8a8c98)

Mesmo que o erro de cadastro dos itens tenha sido corrigido, é importante enfatizar que o sistema não impediu o cadastro da oferta de doação com erro. Sendo assim, o próximo passo para a próxima etapa é inserir mais mecanismos de validação para garantir que ofertas sem informações essenciais não possam ser cadastradas. 

<hr>

| **Caso de Teste** 	| **CT05 - Cadastrar solicitações de cestas básicas e alimentos não perecíveis** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-01 - A aplicação deve permitir que os usuários façam o seu cadastro.<br>RF-02 - A aplicação deve permitir que os usuários cadastrados realizem o login.<br>RF-03 - A aplicação deve exibir funcionalidades específicas de acordo com o perfil cadastrado (doadores de alimentos e organizações que recebem doações de alimentos).<br>RF-04 - A aplicação deve permitir que sejam cadastradas solicitações e ofertas de doações de alimentos não perecíveis e cestas básicas completas, incluindo detalhes de localização e horários disponíveis para entrega ou retirada, e a categorização de acordo com tipo, quantidade, urgência e validade do alimento. |

**Registro de evidência** 

Foi possível realizar o cadastro de solicitações de doações com sucesso, tanto de cestas básicas completas quanto de itens avulsos (não perecíveis), com suas respectivas quantidades.

Durante o teste, a aplicação permitiu a seleção correta do tipo de transporte (entrega, retirada ou ambos), bem como a definição dos dias da semana e horários disponíveis para agendamento. Ao submeter o formulário, a solicitação foi devidamente registrada e redirecionada para a página de listagem das solicitações.

Além disso, foram testadas as funcionalidades de edição e exclusão de solicitações já cadastradas. Todas as alterações feitas, como ajuste de itens, horários e tipo de transporte, foram salvas corretamente, e a exclusão removeu o registro da base conforme esperado. 

https://github.com/user-attachments/assets/5c0089b0-68dc-46d0-940d-d81e6bc131b2

<hr>

| **Caso de Teste** 	| **CT06 - Visualizar as ofertas de doações disponíveis** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-01 - A aplicação deve permitir que os usuários façam o seu cadastro.<br>RF-02 - A aplicação deve permitir que os usuários cadastrados realizem o login.<br>RF-03 - A aplicação deve exibir funcionalidades específicas de acordo com o perfil cadastrado (doadores de alimentos e organizações que recebem doações de alimentos).<br>RF-05 - A aplicação deve permitir a visualização das solicitações e ofertas de doações em aberto no momento. |
|Registro de evidência |  |

<hr>

| **Caso de Teste** 	| **CT07 - Visualizar as solicitações de doações disponíveis** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-01 - A aplicação deve permitir que os usuários façam o seu cadastro.<br>RF-02 - A aplicação deve permitir que os usuários cadastrados realizem o login.<br>RF-03 - A aplicação deve exibir funcionalidades específicas de acordo com o perfil cadastrado (doadores de alimentos e organizações que recebem doações de alimentos).<br>RF-05 - A aplicação deve permitir a visualização das solicitações e ofertas de doações em aberto no momento. |
|Registro de evidência |  |

<hr>

| **Caso de Teste** 	| **CT08 - Filtrar as solicitações e ofertas de doações por localização e categorias** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-06 - A aplicação deve permitir que os usuários filtrem as solicitações e ofertas de doações exibidos de acordo com localização e categorias. |
|Registro de evidência |  |

<hr>

| **Caso de Teste** 	| **CT09 - Agendar a entrega da doação** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-07 - A aplicação deve permitir que os usuários agendem um dos horários disponibilizados para retirada ou entrega. |
|Registro de evidência |  |

<hr>

| **Caso de Teste** 	| **CT10 - Visualizar lista de alimentos aceitos para doação** 	|
|---	|---	|
|**Requisito Associado** | RF-01 - A aplicação deve permitir que os usuários façam o seu cadastro.<br>RF-02 - A aplicação deve permitir que os usuários cadastrados realizem o login.<br>RF-03 - A aplicação deve exibir funcionalidades específicas de acordo com o perfil cadastrado (doadores de alimentos e organizações que recebem doações de alimentos).<br>RF-08 - A aplicação deve apresentar uma lista padrão de alimentos aceitos para cadastro de ofertas de doação, baseando-se na composição padrão de uma cesta básica de alimentos. |

**Registro de evidência**

A lista de itens não perecíveis é exibida corretamente ao adicionar uma oferta de doação de itens não perecíveis. A lista utilizada foi baseada na Portaria MDS Nº 966 (2024), que define alimentos que podem compor a Cesta Básica de Alimentos de acordo com os grupos alimentares. Apenas itens não perecíveis foram selecionados, para atender aos requisitos e restrições da aplicação.

![Lista_Itens](https://github.com/user-attachments/assets/bb92250f-293f-4036-8404-9df6dae4e8e4)

<hr>

| **Caso de Teste** 	| **CT11 - Definir itens padrão da cesta básica de alimentos** 	|
|---	|---	|
|**Requisito Associado**| RF-09 - A aplicação deve permitir que organizações que recebem doações definam os itens da cesta básica de alimentos que serão aceitos para doação. |
|Registro de evidência |  |

<hr>

| **Caso de Teste** 	| **CT12 - Acompanhar progresso das doações** 	|
|---	|---	|
|**Requisito Associado** 	| RF-10 - A aplicação deve permitir que os usuários acompanhem o progresso das doações em que está contribuindo. |
|Registro de evidência |  |

<hr>

| **Caso de Teste** 	| **CT13 - Cancelar ofertas de doações** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-11 - A aplicação deve permitir que os usuários cancelem solicitações e ofertas de doações e justifiquem o cancelamento. |

**Registro de evidência**

O usuário criou uma nova oferta de doação e, em seguida, realizou o cancelamento com sucesso. Durante o processo, foi informada a justificativa do cancelamento, que ficou devidamente registrada e visível na listagem de ofertas canceladas.


https://github.com/user-attachments/assets/a6504cb5-2ac1-4821-8807-b4646d1a59d0


<hr>

| **Caso de Teste** 	| **CT14 - Cancelar solicitações de doações** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-11 - A aplicação deve permitir que os usuários cancelem solicitações e ofertas de doações e justifiquem o cancelamento. |
|Registro de evidência |  |

<hr>

| **Caso de Teste** 	| **CT15 - Enviar notificações sobre doações** 	|
|---	|---	|
|**Requisito Associado** | RF-012 - A aplicação deve enviar notificações a respeito de agendamentos, cancelamentos, alterações e novas solicitações ou ofertas de doações cadastrados. |
|Registro de evidência |  |

<hr>

| **Caso de Teste** 	| **CT16 - Visualizar histórico de doações** 	|
|---	|---	|
|**Requisito Associado** | RF-013 - A aplicação deve permitir que os usuários visualizem o histórico completo de doações em que participou. |
|Registro de evidência |  |

<hr>

| **Caso de Teste** 	| **CT17 - Exibir gráficos e estatísticas de contribuições** 	|
|---	|---	|
|**Requisito Associado** | RF-014 - A aplicação deve exibir gráficos e estatísticas sobre as contribuições realizadas. |
|Registro de evidência |  |


## Relatório de testes de software

Apresente e discuta detalhadamente os resultados obtidos nos testes realizados, destacando tanto os pontos fortes quanto as fragilidades identificadas na solução. Explique como os aspectos positivos contribuem para o desempenho e a usabilidade do sistema, e como os pontos fracos impactam sua eficácia.

Descreva as principais falhas detectadas durante os testes, fornecendo exemplos concretos e evidências que sustentem essas observações. Explicite os impactos dessas falhas na experiência do usuário, na funcionalidade do sistema e nos objetivos do projeto.

Com base nessas análises, detalhe as estratégias que o grupo pretende adotar para corrigir as deficiências e aprimorar a solução nas próximas iterações. Inclua ações específicas, como ajustes no código, modificações na interface, otimizações de desempenho ou melhorias na acessibilidade e usabilidade.

Por fim, apresente e/ou proponha as melhorias a partir dos testes realizados, destacando os ganhos obtidos e como essas alterações contribuem para a evolução do projeto.

> **Links Úteis**:
> - [Ferramentas de Test para Java Script](https://geekflare.com/javascript-unit-testing/)
