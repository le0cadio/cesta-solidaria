# Registro de Testes de Software

<span style="color:red">Pré-requisitos: <a href="3-Projeto de Interface.md"> Projeto de Interface</a></span>, <a href="8-Plano de Testes de Software.md"> Plano de Testes de Software</a>

| **Caso de Teste** 	| **CT01 - Permitir que os usuários façam o seu cadastro** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-01 - A aplicação deve permitir que os usuários façam o seu cadastro. |
|**Objetivo do Teste** 	| verificar se a funcionalidade de cadastro de usuário está operando corretamente, garantindo que os usuários possam se registrar na aplicação com sucesso, de acordo com os requisitos especificados. |

**Registro de evidência**

Cadastro de usuário do tipo Doador: 

https://github.com/user-attachments/assets/4334cf1f-6bd0-4b6b-a77c-bba0a78b262b

Cadastro de usuário do tipo ONG:

https://github.com/user-attachments/assets/ead81ed1-99ef-4a2d-a677-67077ae0582e

<hr>

| **Caso de Teste** 	| **CT02 - Permitir que os usuários cadastrados realizem o login.** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-01 - A aplicação deve permitir que os usuários façam o seu cadastro.<br>F-02 - A aplicação deve permitir que os usuários cadastrados realizem o login. |
|**Objetivo do Teste** 	| verificar se a funcionalidade de login de usuário está operando corretamente, garantindo que os usuários cadastrados possam acessar a aplicação com sucesso, de acordo com os requisitos especificados.|

**Registro de evidência**

Login do doador:

https://github.com/user-attachments/assets/fed009a0-7441-484a-a837-c924e38ac6d8


Login da ONG:

https://github.com/user-attachments/assets/c71ee702-e890-49ad-9ff2-121147aed335

<hr>

| **Caso de Teste** 	| **CT03 - Oferecer uma doação de itens não perecíveis** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-03 - A aplicação deve permitir que doadores ofereçam doações de alimentos não perecíveis e cestas básicas completas. |
|**Objetivo do Teste** 	| Verificar se o doador consegue cadastrar uma nova oferta de doação de itens não perecíveis com sucesso. |

**Registro de evidência**

https://github.com/user-attachments/assets/10b5b606-9352-4994-805e-13e04548968e

<hr>

| **Caso de Teste** 	| **CT04 - Oferecer uma doação de cesta básica completa** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-03 - A aplicação deve permitir que doadores ofereçam doações de alimentos não perecíveis e cestas básicas completas. |
|**Objetivo do Teste** 	| Verificar se o doador consegue cadastrar uma nova oferta de doação de cesta básica de alimentos completa com sucesso. |

**Registro de evidência**

https://github.com/user-attachments/assets/3c48fd6b-a36c-4f99-94de-fec539a5c5d1

<hr>

| **Caso de Teste** 	| **CT05 - Solicitar uma doação de itens não perecíveis** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-04 - A aplicação deve permitir que ONGs solicitem doações de alimentos não perecíveis e cestas básicas completas. |
|**Objetivo do Teste** 	| Verificar se a ONG consegue cadastrar uma nova solicitação de doação de itens não perecíveis com sucesso. |

**Registro de evidência**

https://github.com/user-attachments/assets/79cf7f0f-2c22-48a8-928c-20c3408e577c

<hr>

| **Caso de Teste** 	| **CT06 - Solicitar uma doação de cesta básica completa** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-04 - A aplicação deve permitir que ONGs solicitem doações de alimentos não perecíveis e cestas básicas completas. |
|**Objetivo do Teste** 	| Verificar se a ONG consegue cadastrar uma nova solicitação de doação de cesta básica de alimentos completa com sucesso. |

**Registro de evidência**

https://github.com/user-attachments/assets/343e6285-d4a0-42d3-84f6-dce8057ddc0d

<hr>

| **Caso de Teste** 	| **CT07 - Gerenciar ofertas de doação cadastradas** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-05 - A aplicação deve permitir que doadores visualizem e gerenciem todas as ofertas de doação que cadastraram. |
|**Objetivo do Teste** 	| Verificar se a aplicação permite que usuários doadores gerenciem as ofertas de doações que cadastraram.|

**Registro de evidência**

https://github.com/user-attachments/assets/4f008237-c6e4-4518-a672-a47f06e13884

<hr>

| **Caso de Teste** 	| **CT08 - Gerenciar solicitações de doação cadastradas** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-06 - A aplicação deve permitir que ONGs visualizem e gerenciem todas as solicitações de doação que cadastraram. |
|**Objetivo do Teste** 	| Verificar se a aplicação permite que ONGs gerenciem as solicitações de doações que cadastraram.|

**Registro de evidência**

Foi possível acessar a lista e editar solicitações. Porém, o usuário conseguiu visualizar e editar todas as solicitações cadastradas por qualquer usuário. É necessário restringir o acesso apenas a solicitações cadastradas pelo próprio usuário.

https://github.com/user-attachments/assets/156797a6-4d31-4870-9739-4f839f71faa4

<hr>


| **Caso de Teste** 	| **CT09 - Cancelar ofertas de doações** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-07 - A aplicação deve permitir que doadores cancelem ofertas de doações que cadastraram e justifiquem o cancelamento. |
|**Objetivo do Teste** 	|  Verificar se os usuários conseguem cancelar ofertas de doações e justifiquem o cancelamento.|

**Registro de evidência**

https://github.com/user-attachments/assets/7cc17650-1185-439a-b895-a144c0d90ac1

<hr>

| **Caso de Teste** 	| **CT10 - Cancelar solicitações de doações** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-08 - A aplicação deve permitir que ONGs cancelem solicitações de doações que cadastraram e justifiquem o cancelamento. |
|**Objetivo do Teste** 	|  Verificar se os usuários conseguem cancelar solicitações de doações e justifiquem o cancelamento.|

**Registro de evidência**

https://github.com/user-attachments/assets/03beaae1-826f-4970-9317-786195ba0dd4

<hr>

| **Caso de Teste** 	| **CT11 - Visualizar as solicitações de doações disponíveis** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-09 - A aplicação deve permitir que doadores visualizem as doações solicitadas por ONGs em aberto no momento em seu estado. |
|**Objetivo do Teste**  | Verificar se os usuários doadores conseguem visualizar as solicitações de doações disponíveis. |

**Registro de evidência**

![image](https://github.com/user-attachments/assets/bcdb7e33-2d0a-4bfd-98f4-e7a90956e81a)

<hr>

| **Caso de Teste** 	| **CT12 - Visualizar as ofertas de doações disponíveis** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-10 - A aplicação deve permitir que ONGs visualizem as doações oferecidas por doadores em aberto no momento em seu estado. |
|**Objetivo do Teste**  | Verificar se os usuários de ONGs conseguem visualizar as ofertas de doações disponíveis. |

**Registro de evidência**

![image](https://github.com/user-attachments/assets/9510db20-df9b-4ce7-a500-696185e0ece1)

<hr>

| **Caso de Teste** 	| **CT13 - Agendar a entrega da solicitação de doação** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-11 - A aplicação deve permitir que doadores aceitem uma solicitação de doação disponível e agendem um dos horários disponibilizados para retirada ou entrega. |
| **Objetivo do Teste** 	| Verificar se os doadores conseguem agendar um horário para entrega da doação solicitada por uma ONG |

**Registro de evidência**

https://github.com/user-attachments/assets/27d12076-67a5-41ec-a63c-693b48838ba2

<hr>

| **Caso de Teste** 	| **CT14 - Agendar a entrega da oferta doação** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-12 - A aplicação deve permitir que ONGs aceitem uma oferta de doação disponível e agendem um dos horários disponibilizados para retirada ou entrega. |
| **Objetivo do Teste** 	| Verificar se ONGs conseguem agendar um horário para entrega da doação cadastrada por um doador. |

**Registro de evidência**

https://github.com/user-attachments/assets/87b91ff5-33d3-44f3-b0ae-c4e3c282bcdd

<hr>

| **Caso de Teste** 	| **CT15 - Gerenciar agendamentos** 	|
|---	|---	|
|**Requisito Associado** 	| RF-13 - A aplicação deve permitir que os usuários visualizem e gerenciem todos os seus agendamentos de entrega de doações. |
|**Objetivo do Teste** 	|  Verificar se os usuários conseguem gerenciar os seus agendamentos com sucesso.|

**Registro de evidência**

Gerenciamento de agendamentos no perfil do doador:

https://github.com/user-attachments/assets/8e4834aa-6d7e-4847-81c1-989facda690a


Gerenciamento de agendamentos no perfil da ONG:

https://github.com/user-attachments/assets/78b6fe9b-56b0-441f-873b-ae023cf21112

<hr>

| **Caso de Teste** 	| **CT16 - Concluir uma doação** 	|
|---	|---	|
|**Requisito Associado** 	| RF-13 - A aplicação deve permitir que os usuários visualizem e gerenciem todos os seus agendamentos de entrega de doações. |
|**Objetivo do Teste** 	|  Verificar se os usuários conseguem concluir uma doação com sucesso.|

**Registro de evidência**

https://github.com/user-attachments/assets/a36b2ab9-4de4-4c55-a0e0-39c4545d2af4

<hr>

| **Caso de Teste** 	| **CT17 - Enviar notificações sobre doações** 	|
|---	|---	|
|**Requisito Associado** | RF-14 - A aplicação deve enviar notificações a respeito de agendamentos, reagendamentos e cancelamentos de agendamentos de suas transações de doações. |
|**Objetivo do Teste** | Verificar se os usuários recebem corretamente as notificações em diferentes cenários relacionados às doações. |

**Registro de evidência**

https://github.com/user-attachments/assets/6f85050a-cca8-44df-8e23-b1cfedd5bbb6

<hr>

## Registros realizados na etapa anterior

A seguir estão testes e registros preliminares realizados na etapa anterior do projeto, utilizando o Local Host. Para a próxima etapa, foram corrigidos os erros identificados e atualizados os requisitos necessários.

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

| **Caso de Teste** 	| **CT10 - Visualizar lista de alimentos aceitos para doação** 	|
|---	|---	|
|**Requisito Associado** | RF-01 - A aplicação deve permitir que os usuários façam o seu cadastro.<br>RF-02 - A aplicação deve permitir que os usuários cadastrados realizem o login.<br>RF-03 - A aplicação deve exibir funcionalidades específicas de acordo com o perfil cadastrado (doadores de alimentos e organizações que recebem doações de alimentos).<br>RF-08 - A aplicação deve apresentar uma lista padrão de alimentos aceitos para cadastro de ofertas de doação, baseando-se na composição padrão de uma cesta básica de alimentos. |

**Registro de evidência**

A lista de itens não perecíveis é exibida corretamente ao adicionar uma oferta de doação de itens não perecíveis. A lista utilizada foi baseada na Portaria MDS Nº 966 (2024), que define alimentos que podem compor a Cesta Básica de Alimentos de acordo com os grupos alimentares. Apenas itens não perecíveis foram selecionados, para atender aos requisitos e restrições da aplicação.

![Lista_Itens](https://github.com/user-attachments/assets/bb92250f-293f-4036-8404-9df6dae4e8e4)

<hr>

| **Caso de Teste** 	| **CT13 - Cancelar ofertas de doações** 	|
|---	|---	|
|	**Requisito Associado** 	| RF-11 - A aplicação deve permitir que os usuários cancelem solicitações e ofertas de doações e justifiquem o cancelamento. |

**Registro de evidência**

O usuário criou uma nova oferta de doação e, em seguida, realizou o cancelamento com sucesso. Durante o processo, foi informada a justificativa do cancelamento, que ficou devidamente registrada e visível na listagem de ofertas canceladas.


https://github.com/user-attachments/assets/a6504cb5-2ac1-4821-8807-b4646d1a59d0

## Relatório de testes de software

Fizemos os testes com base no nosso plano de testes e nas funcionalidades da aplicação desenvolvida para conectar doadores e ONGs. O foco foi validar o que já estava funcionando, identificar problemas e ajustar o que fosse necessário para garantir uma boa experiência de uso.

Durante os testes, conseguimos executar normalmente os cadastros, login, criação de ofertas e solicitações, além do agendamento e cancelamento de doações. Tudo ocorreu dentro do esperado nessas funcionalidades.

Um problema que tínhamos identificado antes, onde a ONG conseguia acessar e editar solicitações que não eram dela, já foi corrigido. Agora, cada ONG só consegue visualizar e modificar suas próprias solicitações, o que garante mais segurança e privacidade.

Além disso, também resolvemos os erros de usabilidade que tinham surgido, como botões desalinhados, textos confusos e dificuldade de navegação em algumas páginas. Depois dos ajustes, a interface ficou mais clara e intuitiva, facilitando o uso tanto para doadores quanto para ONGs.

No geral, os testes mostraram que a aplicação está funcionando bem e pronta para ser usada. Ainda podemos seguir com melhorias pontuais, mas as principais falhas já foram tratadas.