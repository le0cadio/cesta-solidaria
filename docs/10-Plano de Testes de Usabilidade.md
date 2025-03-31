# Plano de Testes de Usabilidade

O planejamento dos testes de usabilidade a serem realizados com usuários são descritos na tabela a seguir:


| **Caso de Teste** | CT15 - Compatibilidade com navegadores|  
|:---:|---|
| **Requisito Associado** | RNF - 001 - O sistema deve ser compatível com os principais navegadores do mercado: Google Chrome, Firefox e Microsoft Edge. | 
| **Objetivo do Teste** | verificar se o sistema funciona corretamente nos principais navegadores do mercado (Google Chrome, Mozilla Firefox e Microsoft Edge), garantindo compatibilidade, responsividade e usabilidade adequadas para os usuários. | 
| **Passos** | - Abrir o sistema no Google Chrome. <br>- Verificar se todas as funcionalidades são carregadas corretamente.<br>-Repetir o processo no Mozilla Firefox.<br>- Repetir o processo no Microsoft Edge. |
| **Critério de Êxito** | O sistema deve carregar corretamente em todos os navegadores, sem erros de layout ou funcionalidades quebradas. |


| **Caso de Teste** | CT16 - Implementação de banco de dados relacional. | 
|:---:|---|
| **Requisito Associado** | RNF - 002 -  O sistema deve utilizar um banco de dados relacional  |
| **Objetivo do Teste** |Verificar se a implementação do banco de dados segue o modelo relacional, garantindo a integridade, normalização e correta estruturação das tabelas e relacionamentos. | 
| **Passos** | 1. Acessar o banco de dados e validar a existência das tabelas conforme o modelo definido.<br>2. Verificar se as chaves primárias e estrangeiras estão corretamente implementadas.<br>3. Inserir registros de teste para verificar a consistência dos dados.<br>4. Realizar consultas SQL para validar a integridade e os relacionamentos entre as tabelas.<br>5. Testar restrições, como NOT NULL, UNIQUE e CASCADE DELETE, para garantir conformidade com os requisitos do sistema.<br>6. Avaliar a performance de consultas em relação ao volume esperado de dados. |
 **Critério de Êxito** | - Todas as tabelas e relacionamentos devem estar implementados conforme o modelo relacional.<br>- As chaves primárias e estrangeiras devem garantir integridade referencial.<br>- As consultas devem retornar dados consistentes, respeitando os relacionamentos definidos.<br>- O banco de dados deve impedir a inserção de dados inconsistentes ou duplicados indevidamente.<br>- O desempenho das operações deve estar dentro dos parâmetros aceitáveis para o sistema. | 

| **Caso de Teste** | CT17 - Sistema responsivo |
|:---:|---|
| **Requisito Associado** | RNF - 003 - O sistema deve ser responsivo, permitindo a visualização em dispositivos com diferentes tamanhos de tela de forma adequada. |
| **Objetivo do Teste** | Verificar se o sistema se adapta corretamente a diferentes tamanhos de tela, garantindo uma boa experiência de uso em desktops, tablets e smartphones. |
| **Passos** | 1. Abrir o sistema no Google Chrome. <br>2. Acessar a aplicação e navegar pelas principais telas.<br>3. Pressionar F12 para abrir as ferramentas de desenvolvedor.<br>4. Ativar o modo "Toggle Device Toolbar" para simular diferentes tamanhos de tela.<br>5. Testar as resoluções:<br>- Desktop (1920x1080, 1366x768)<br>- Tablet (768x1024, 800x1280)<br>- Mobile (360x640, 375x812, 414x896)<br>6. Observar se todos os elementos da interface são ajustados corretamente (botões, imagens, textos e menus).<br>7. Testar a usabilidade, verificando se a navegação e interações funcionam corretamente.|
| **Critério de Êxito** | - O conteúdo e os elementos da interface devem se ajustar corretamente às diferentes resoluções.<br>- Não devem ocorrer quebras de layout ou sobreposição de elementos.<br>- O sistema deve manter sua funcionalidade e navegabilidade em todas as resoluções testadas.|


| **Caso de Teste** | CT18 - Suporte a múltiplos acessos simultâneos | 
|:---:|---|
| **Requisito Associado** | RNF - 004 - O sistema deve permitir múltiplos acessos simultâneos.  | 
| **Objetivo do Teste** | Verificar se o sistema permanece disponível e funcional diante do aumento do tráfego de usuários. | 
| **Passos** | - Fazer login no portal do Microsoft Azure;<br>- Acessar a página inicial e clicar em "Criar um recurso";<br>- Pesquisar e selecionar "Teste de Carga do Azure";<br>- Clicar em "Criar um recurso de teste de carga" e preencher os campos com as informações do recurso;<br>- Acessar a página do recurso criado;<br>- Acessar guia "Overview" e clicar em Adicionar solicitações HTTP > Criar;<br>- Inserir detalhes sobre o teste de carga: nome exclusivo, URL de teste, quantidade de usuários virtuais a serem simulados, duração do teste e tempo de aumento da carga;<br>- Clicar em "Criar" para iniciar o teste de carga;<br>- Visualizar os resultados no painel de execução do teste. |
| **Critério de Êxito** | Quando o status do teste for "Done", todos os critérios do teste devem ser atendidos e o resultado geral do teste exibido no painel deve ser "Passed".  |


| **Caso de Teste** | CT19 - Interface simples e intuitiva| 
|:---:|---|
| **Requisito Associado** | RNF - 005 - O sistema deve possuir uma interface simples e intuitiva para facilitar o uso. | 
| **Objetivo do Teste** |  Verificar se a interface do sistema é simples, intuitiva e facilita o uso, atendendo ao requisito de usabilidade.|
| **Passos** |  -Acessar a interface inicial do sistema.<br>-Navegar pelas principais funcionalidades sem a utilização de manual ou instruções externas.<br>
-Tentar realizar as ações mais comuns, como login, navegação entre telas, e execução de tarefas principais do sistema (ex: realizar cadastro, consulta de informações, etc).<br>-Observar se os elementos da interface (botões, menus, campos de entrada) estão organizados de maneira clara e de fácil entendimento.<br>-Verificar se as mensagens de erro ou instruções estão apresentadas de forma clara e concisa.|
| **Critério de Êxito** |  A interface é considerada simples e intuitiva se o usuário conseguir realizar as tarefas principais do sistema sem dificuldades, sem a necessidade de instruções externas, e se todos os elementos de navegação são facilmente compreendidos e acessíveis. Caso o sistema apresente dificuldades significativas de navegação ou não seja possível realizar as tarefas principais, o teste será considerado falho.|


| **Caso de Teste** | CT20 - Avaliação de estabilidade e desempenho com base em boas práticas de código | 
|:---:|---|
| **Requisito Associado** | RNF - 006 - O sistema deve ser desenvolvido com código bem estruturado, seguindo as melhores práticas. | 
| **Objetivo do Teste** | Verificar se o sistema apresenta comportamento estável, desempenho adequado e consistência visual/interativa, como reflexo de um código bem estruturado. | 
|**Passos** | <i>Contexto: Usuário logado como doador ou ONG</i> <br> - Navegar por diferentes seções da aplicação (dashboard, histórico, agendamentos, etc.); <br> - Realizar ações comuns (cadastro de doação, agendamento, edição de perfil); <br> - Observar a consistência nos elementos visuais e ausência de bugs visuais ou travamentos; <br> - Avaliar o tempo de resposta nas interações. |
| **Critério de Êxito** |  O sistema deve manter estabilidade, apresentar respostas rápidas e fluídas, e demonstrar consistência visual e funcional durante toda a navegação, sem apresentar erros ou lentidão. |

