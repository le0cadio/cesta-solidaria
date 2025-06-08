# Plano de Testes de Usabilidade

O planejamento dos testes de usabilidade a serem realizados com usuários são descritos na tabela a seguir:


| **Caso de Teste** | CT17 - Compatibilidade com navegadores|  
|:---:|---|
| **Requisito Associado** | RNF - 001 - O sistema deve ser compatível com os principais navegadores do mercado: Google Chrome, Firefox e Microsoft Edge. | 
| **Objetivo do Teste** | verificar se o sistema funciona corretamente nos principais navegadores do mercado (Google Chrome, Mozilla Firefox e Microsoft Edge), garantindo compatibilidade, responsividade e usabilidade adequadas para os usuários. | 
| **Passos** | - Abrir o sistema no Google Chrome. <br>- Verificar se todas as funcionalidades são carregadas corretamente.<br>-Repetir o processo no Mozilla Firefox.<br>- Repetir o processo no Microsoft Edge. |
| **Critério de Êxito** | O sistema deve carregar corretamente em todos os navegadores, sem erros de layout ou funcionalidades quebradas. |


| **Caso de Teste** | CT18 - Implementação de banco de dados relacional. | 
|:---:|---|
| **Requisito Associado** | RNF - 002 -  O sistema deve utilizar um banco de dados relacional  |
| **Objetivo do Teste** |Verificar se a implementação do banco de dados segue o modelo relacional, garantindo a integridade, normalização e correta estruturação das tabelas e relacionamentos. | 
| **Passos** | 1. Acessar o banco de dados e validar a existência das tabelas conforme o modelo definido.<br>2. Verificar se as chaves primárias e estrangeiras estão corretamente implementadas.<br>3. Inserir registros de teste para verificar a consistência dos dados.<br>4. Realizar consultas SQL para validar a integridade e os relacionamentos entre as tabelas.<br>5. Testar restrições, como NOT NULL, UNIQUE e CASCADE DELETE, para garantir conformidade com os requisitos do sistema.<br>6. Avaliar a performance de consultas em relação ao volume esperado de dados. |
 **Critério de Êxito** | - Todas as tabelas e relacionamentos devem estar implementados conforme o modelo relacional.<br>- As chaves primárias e estrangeiras devem garantir integridade referencial.<br>- As consultas devem retornar dados consistentes, respeitando os relacionamentos definidos.<br>- O banco de dados deve impedir a inserção de dados inconsistentes ou duplicados indevidamente.<br>- O desempenho das operações deve estar dentro dos parâmetros aceitáveis para o sistema. | 

| **Caso de Teste** | CT19 - Sistema responsivo |
|:---:|---|
| **Requisito Associado** | RNF - 003 - O sistema deve ser responsivo, permitindo a visualização em dispositivos com diferentes tamanhos de tela de forma adequada. |
| **Objetivo do Teste** | Verificar se o sistema se adapta corretamente a diferentes tamanhos de tela, garantindo uma boa experiência de uso em desktops, tablets e smartphones. |
| **Passos** | 1. Abrir o sistema no Google Chrome. <br>2. Acessar a aplicação e navegar pelas principais telas.<br>3. Pressionar F12 para abrir as ferramentas de desenvolvedor.<br>4. Ativar o modo "Toggle Device Toolbar" para simular diferentes tamanhos de tela.<br>5. Testar as resoluções:<br>- Desktop (1920x1080, 1366x768)<br>- Tablet (768x1024, 800x1280)<br>- Mobile (360x640, 375x812, 414x896)<br>6. Observar se todos os elementos da interface são ajustados corretamente (botões, imagens, textos e menus).<br>7. Testar a usabilidade, verificando se a navegação e interações funcionam corretamente.|
| **Critério de Êxito** | - O conteúdo e os elementos da interface devem se ajustar corretamente às diferentes resoluções.<br>- Não devem ocorrer quebras de layout ou sobreposição de elementos.<br>- O sistema deve manter sua funcionalidade e navegabilidade em todas as resoluções testadas.|

| **Caso de Teste** | CT20 - Cadastro e login de usuários |
|:---:|---|
| **Requisito Associado** | RF-001 - A aplicação deve permitir que os usuários façam o seu cadastro. <br>RF-002 - A aplicação deve permitir que os usuários cadastrados realizem o login.  
| **Objetivo do Teste** | Validar o fluxo completo de cadastro e login para qualquer tipo de usuário. |
| **Passos** | - Acessar tela inicial. <br>- Selecionar tipo de cadastro. <br>- Preencher campos obrigatórios. <br>- Realizar login com os dados cadastrados.  |
| **Critério de Êxito** | Usuário deve conseguir cadastrar-se e acessar o sistema com sucesso. |

| **Caso de Teste** | CT21 - Solicitar ou oferecer doação |
|:---:|---|
| **Requisito Associado** | RF-003 - A aplicação deve permitir que doadores ofereçam doações de alimentos não perecíveis e cestas básicas completas. <br>RF-004 - A aplicação deve permitir que ONGs solicitem doações de alimentos não perecíveis e cestas básicas completas.   |
| **Objetivo do Teste** | Validar a criação de solicitações e ofertas com preenchimento de dados e agendamento.   |
| **Passos** | - Selecionar “Solicitar” ou “Oferecer” doação. <br>- Escolher tipo de doação (cesta ou itens). <br>- Preencher campos e salvar. |
| **Critério de Êxito** | Dados devem ser salvos corretamente e redirecionamento confirmado. |

| **Caso de Teste** | CT22 - Gerenciar solicitações e ofertas |
|:---:|---|
| **Requisito Associado** | RF-005 - A aplicação deve permitir que doadores visualizem e gerenciem todas as ofertas de doação que cadastraram. <br>RF-006 - A aplicação deve permitir que ONGs visualizem e gerenciem todas as solicitações de doação que cadastraram.   |
| **Objetivo do Teste** | Validar a funcionalidade de visualização, edição e cancelamento de doações. |
| **Passos** | - Acessar tela de gerenciamento. <br>- Clicar em detalhar, editar e cancelar. |
| **Critério de Êxito** | Apenas os dados do usuário logado devem aparecer e as alterações devem ser salvas corretamente. |

| **Caso de Teste** | CT23 - Agendamento de doação  |
|:---:|---|
| **Requisito Associado** | RF-011 - A aplicação deve permitir que doadores aceitem uma solicitação de doação disponível e agendem um dos horários disponibilizados para retirada ou entrega. <br>RF-012 - A aplicação deve permitir que ONGs aceitem uma oferta de doação disponível e agendem um dos horários disponibilizados para retirada ou entrega. |
| **Objetivo do Teste** | Verificar se a ONG ou doador consegue aceitar e agendar uma doação.   |
| **Passos** | - Acessar lista de solicitações ou ofertas. <br>- Clicar em “Aceitar”. <br>- Escolher e salvar um horário. |
| **Critério de Êxito** | O horário deve ser registrado e exibido corretamente nas áreas de gerenciamento. |

| **Caso de Teste** | CT24 - Gerenciar agendamentos |
|:---:|---|
| **Requisito Associado** | RF-013 - A aplicação deve permitir que os usuários visualizem e gerenciem todos os seus agendamentos de entrega de doações.   |
| **Objetivo do Teste** | Testar funcionalidades de reagendar, cancelar ou concluir um agendamento. |
| **Passos** | - Acessar tela de agendamentos. <br>- Clicar em “Reagendar”, “Cancelar” ou “Concluir”. |
| **Critério de Êxito** | Todas as ações devem ser possíveis e os dados devem refletir corretamente no sistema. |

| **Caso de Teste** | CT25 - Interface simples e intuitiva| 
|:---:|---|
| **Requisito Associado** | RNF - 005 - O sistema deve possuir uma interface simples e intuitiva para facilitar o uso. | 
| **Objetivo do Teste** |  Verificar se a interface do sistema é simples, intuitiva e facilita o uso, atendendo ao requisito de usabilidade.|
| **Passos** |  -Acessar a interface inicial do sistema.<br>-Navegar pelas principais funcionalidades sem a utilização de manual ou instruções externas.<br>-Tentar realizar as ações mais comuns, como login, navegação entre telas, e execução de tarefas principais do sistema (ex: realizar cadastro, consulta de informações, etc).<br>-Observar se os elementos da interface (botões, menus, campos de entrada) estão organizados de maneira clara e de fácil entendimento.<br>-Verificar se as mensagens de erro ou instruções estão apresentadas de forma clara e concisa.|
| **Critério de Êxito** |  A interface é considerada simples e intuitiva se o usuário conseguir realizar as tarefas principais do sistema sem dificuldades, sem a necessidade de instruções externas, e se todos os elementos de navegação são facilmente compreendidos e acessíveis. Caso o sistema apresente dificuldades significativas de navegação ou não seja possível realizar as tarefas principais, o teste será considerado falho.|


| **Caso de Teste** | CT26 - Avaliação de estabilidade e desempenho com base em boas práticas de código | 
|:---:|---|
| **Requisito Associado** | RNF - 006 - O sistema deve ser desenvolvido com código bem estruturado, seguindo as melhores práticas. | 
| **Objetivo do Teste** | Verificar se o sistema apresenta comportamento estável, desempenho adequado e consistência visual/interativa, como reflexo de um código bem estruturado. | 
|**Passos** | <i>Contexto: Usuário logado como doador ou ONG</i> <br> - Navegar por diferentes seções da aplicação (dashboard, histórico, agendamentos, etc.); <br> - Realizar ações comuns (cadastro de doação, agendamento, edição de perfil); <br> - Observar a consistência nos elementos visuais e ausência de bugs visuais ou travamentos; <br> - Avaliar o tempo de resposta nas interações. |
| **Critério de Êxito** |  O sistema deve manter estabilidade, apresentar respostas rápidas e fluídas, e demonstrar consistência visual e funcional durante toda a navegação, sem apresentar erros ou lentidão. |

