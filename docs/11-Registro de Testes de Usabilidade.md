# Registro de Testes de Usabilidade

O registro de testes de usabilidade é um documento ou planilha onde são coletadas e organizadas as informações sobre a experiência dos usuários ao interagir com um sistema. Ele inclui dados como tempo de execução de tarefas, taxa de sucesso, dificuldades encontradas, erros cometidos e _feedback_ dos usuários. Esse registro permite identificar padrões de uso, obstáculos/dificuldades encontrados na interface e oportunidades de melhoria, fornecendo _insights_ quantitativos e qualitativos para otimizar a experiência do usuário. Além disso, serve como base para análises, correções e futuras iterações do sistema, garantindo que ele atenda às necessidades do público-alvo de forma eficiente.

## Perfil dos usuários que participaram do teste
- Usuário 1: 32 anos, nível superior completo, conhecimento médio em tecnologia, representou o papel de Doador Pessoa Física nos testes
- Usuário 2: 18 anos, nível superior incompleto, conhecimento médio em tecnologia, representou o papel de ONG nos testes
- Usuário 3: 31 anos, nível superior completo, conhecimento médio em tecnologia, representou o papel de Doador pessoa Física nos testes
- Usuário 4: 32 anos, nível superior completo, conhecimento médio em tecnologia, representou o papel de ONG nos testes
- Usuário 5: 

A facilidade de uso foi avaliada pelos usuários em uma escala de 1 a 5, sendo:
* 1 - Muito difícil (não consegui concluir a tarefa)
* 2 - Difícil (conseguir concluir, com muita dificuldade)
* 3 - Mais ou menos (consegui concluir, com alguma dificuldade)
* 4 - Fácil (consegui concluir, com quase nada de dificuldade)
* 5 - Muito fácil (consegui concluir com nenhuma dificuldade)

## Registro dos testes de usabilidade  

**Cenário 1**: O usuário deseja doar ou solicitar doação de alimentos. Para isso, ele deverá escolher o tipo de cadastro a realizar ("Doador Pessoa Física", "Doador Pessoa Jurídica" ou "ONG") se cadastrar e fazer o login na plataforma Cesta Solidária.         
| **Usuário**   | **Navegador utilizado** | **Dispositivo utilizado** | **Aspectos de responsividade** | **Tempo Total (seg)** | **Tarefa foi concluída?** (Sim/Não) | **Avaliação da facilidade de uso** | **Feedback do Usuário** |
|--------------|---------------|--------------------|-----------------------------------------------------------------|--------|-----|---|----------|
| Usuário 1 (Doador) | Google Chrome | Smartphone Android | Todos os elementos se ajustaram corretamente ao tamanho da tela | Cadastro: 115seg<br>Login: 16seg | Sim | Cadastro: 4<br>Login: 5 | Considera que a forma de escolher a data no celular prejudicou a usabilidade |     
| Usuário 2 (ONG)   | Google Chrome | Notebook Windows | Todos os elementos se ajustaram corretamente ao tamanho da tela | Cadastro: 62seg<br>Login: 6seg | Sim | Cadastro: 5<br>Login: 5 | - |     
| Usuário 3 (Doador) | Microsoft Edge | Desktop Windows | Todos os elementos se ajustaram corretamente ao tamanho da tela | Cadastro: 70seg<br>Login: 15seg | Sim | Cadastro: 5<br>Login : 5 | - | 
| Usuário 4 (ONG)   | Google Chrome | Notebook Windows | Todos os elementos se ajustaram corretamente ao tamanho da tela | Cadastro: 82seg<br>Login: 13seg  | Sim | Cadastro: 5<br>Login : 5 | - | 
| Usuário 5 (ONG)   | Mozila Firefox  | MacOS | Todos os elementos se ajustaram corretamente ao tamanho da tela  | Cadastro: 59s. Login: 10s   | Sim | Cadastro: 5 Login: 5  | Foi prático e rápido, facilidade ajuda bastante. | 

**Cenário 2**: O usuário deseja oferecer (caso seja um doador) ou solicitar (caso seja uma ONG) uma ou mais doações de alimentos. Para isso, ele deverá escolher o tipo de doação (Cesta Completa ou Itens Avulsos) e preencher as informações solicitadas.         
| **Usuário**   | **Navegador utilizado** | **Dispositivo utilizado** | **Aspectos de responsividade** | **Tempo Total (seg)** | **Tarefa foi concluída?** (Sim/Não) | **Avaliação da facilidade de uso** | **Feedback do Usuário** |
|--------------|---------------|--------------------|-----------------------------------------------------------------|--------|-----|---|----------|
| Usuário 1 (Doador) | Google Chrome | Smartphone Android | Todos os elementos se ajustaram corretamente ao tamanho da tela | Cestas: 39.8seg <br>Itens: 72seg | Sim | Cestas: 5<br>Itens: 4 | As opções de arroz na lista de itens não seguem a ordem alfabética e isso dificuldade encontrar |     
| Usuário 2 (ONG)   | Google Chrome | Notebook Windows | Todos os elementos se ajustaram corretamente ao tamanho da tela | Cestas: 18seg<br>Itens: 15seg | Sim | Cestas: 5<br>Itens: 5 | - |     
| Usuário 3 (Doador) | Microsoft Edge | Desktop Windows | Todos os elementos se ajustaram corretamente ao tamanho da tela | Cestas: 25seg<br>Itens: 70seg | Sim | Cestas: 5<br>Itens: 3 | No cadastro de itens o botão "Remover" nas opções de Agendamento não funcionava | 
| Usuário 4 (ONG)   | Google Chrome | Notebook Windows | Todos os elementos se ajustaram corretamente ao tamanho da tela  | Cestas: 56seg<br>Itens: 66seg | Sim | Cestas: 5<br>Itens: 5 | Após concluir a solicitação, ao clicar em "Voltar", o sistema redirecionou para a página de gerenciamento de solicitações, em vez da página inicial. | 
| Usuário 5  (ONG)  | Mozila Firefox  | MacOS | Todos os elementos se ajustaram corretamente ao tamanho da tela.  | Cestas: 34s Itens: 40s   | Sim | Cestas: 3 Itens: 5 | - | 

**Cenário 3**: O usuário deseja gerenciar uma oferta (caso seja um doador) ou uma solicitação (caso seja uma ONG) que cadastrou. Para isso, ele deverá acessar a tela de gerenciamento de doações e selecionar as opções de ver detalhes, editar e/ou cancelar.         
| **Usuário**   | **Navegador utilizado** | **Dispositivo utilizado** | **Aspectos de responsividade** | **Tempo Total (seg)** | **Tarefa foi concluída?** (Sim/Não) | **Avaliação da facilidade de uso** | **Feedback do Usuário** |
|--------------|---------------|--------------------|-----------------------------------------------------------------|--------|-----|---|----------|
| Usuário 1 (Doador) | Google Chrome | Smartphone Android | Não há espaçamento entre os botões "Voltar" e "Confirmar Cancelamento"  | 59.8seg | Sim | 5 | Não percebeu que haviam abas na lista de ofertas cadaastradas |     
| Usuário 2 (ONG)   | Google Chrome | Notebook Windows | Todos os elementos se ajustaram corretamente ao tamanho da tela | 33seg | Sim | 5 | - |     
| Usuário 3 (Doador) | Microsoft Edge | Desktop Windows | Todos os elementos se ajustaram corretamente ao tamanho da tela | 60seg | Sim | 3 | Na hora de editar ou adicionar um item, o horário de agendamento mudava para 00:00 e o dia mudava para domingo, podendo editar e funcionando em seguida, porém piorando a usabilidade. | 
| Usuário 4 (ONG)   | Google Chrome | Notebook Windows | Todos os elementos se ajustaram corretamente ao tamanho da tela | 30seg | Sim  | 5  | Ao tentar reagendar a solicitação, a alteração de horário não foi salva corretamente, e o sistema manteve o horário anterior. Além disso, na tela de gerenciamento das minhas solicitações, foram exibidos pedidos de outras ONGs, em vez de mostrar apenas os meus. | 
| Usuário 5 (ONG)   | Mozila Firefox | MacOS | Todos os elementos se ajustaram corretamente ao tamanho da tela.  | 45seg  | Sim  |4  | - | 

**Cenário 4**: O usuário deseja agendar a entrega ou retirada de uma doação. Para isso, ele deverá acessar a seção de ofertas ou solicitações disponíveis, escolher uma doação, aceitá-la e escolher um dos horários disponíveis para agendamento.         
| **Usuário**   | **Navegador utilizado** | **Dispositivo utilizado** | **Aspectos de responsividade** | **Tempo Total (seg)** | **Tarefa foi concluída?** (Sim/Não) | **Avaliação da facilidade de uso** | **Feedback do Usuário** |
|--------------|---------------|--------------------|-----------------------------------------------------------------|--------|-----|---|----------|
| Usuário 1 (Doador)  | Google Chrome | Smartphone Android | Todos os elementos se ajustaram corretamente ao tamanho da tela  | 41seg | Sim | 5 | - |     
| Usuário 2 (ONG)  | Google Chrome | Notebook Windows | Todos os elementos se ajustaram corretamente ao tamanho da tela | 17seg | Sim | 5 | - |     
| Usuário 3 (Doador) | Microsoft Edge | Desktop Windows | Todos os elementos se ajustaram corretamente ao tamanho da tela | 30seg  | Sim | 4 | Agendamento funciona, porém na hora de reagendar não exibe as opções de horário.| 
| Usuário 4 (ONG)  | Google Chrome | Notebook Windows | Todos os elementos se ajustaram corretamente ao tamanho da tela | 33seg | Sim | 5 | Seria interessante permitir que a ONG selecionasse uma quantidade menor de cestas do que o total oferecido, possibilitando que outras ONGs também possam aproveitar a mesma oferta. |  
| Usuário 5 (ONG)   | Mozila Firefox  | MacOS | Todos os elementos se ajustaram corretamente ao tamanho da tela  | 24seg  | Sim  | 5 | - | 

**Cenário 5**: O usuário deseja gerenciar um agendamento. Para isso, ele deverá acessar a seção de gerenciamento de agendamentos, escolher um agendamento para gerenciar, e reagendar, cancelar e/ou marcar como concluído.          
| **Usuário**   | **Navegador utilizado** | **Dispositivo utilizado** | **Aspectos de responsividade** | **Tempo Total (seg)** | **Tarefa foi concluída?** (Sim/Não) | **Avaliação da facilidade de uso** | **Feedback do Usuário** |
|--------------|---------------|--------------------|-----------------------------------------------------------------|--------|-----|---|----------|
| Usuário 1 (Doador)  | Google Chrome | Smartphone Android | A tabela não está responsiva e excedeu limites da página  | 61seg | Não | 1 | As opções para reagendamento não foram exibidas e não foi possível concluir o reagendamento. |     
| Usuário 2 (ONG)  | Google Chrome | Notebook Windows | Todos os elementos se ajustaram corretamente ao tamanho da tela | 18seg | Sim | 5 | - |     
| Usuário 3 (Doador) | Microsoft Edge | Desktop Windows | Todos os elementos se ajustaram corretamente ao tamanho da tela | 60seg | Sim | 1 | Gerenciar funciona parcialmente conseguindo marcar como concluído e cancelar, porém da erro na parte de reagendar pois não exibe as opções de horários.  | 
| Usuário 4 (ONG)  | Google Chrome | Notebook Windows | Todos os elementos se ajustaram corretamente ao tamanho da tela | 26seg | Sim | 5 | - | 
| Usuário 5 (ONG)   | Mozila Firefox | MacOS | Todos os elementos se ajustaram corretamente ao tamanho da tela  | 40seg  | Sim  | 2 | Dificuldade de reagendar, opções de horários não aparecendo. | 

## Relatório dos testes de usabilidade 

O relatório de testes de usabilidade deve ser um documento claro e estruturado, contendo análises dos testes realizados, identificação de problemas, propostas de correção, melhorias e sugestões para a evolução do sistema. 
Ele servirá como base para refinamentos no sistema e futuras iterações de testes.
Deve incluir: 
- Taxa de sucesso por cenário
- Tempo médio para completar cada cenário
- Número médio de erros cometidos por tarefa
- Taxa de abandono (usuários que não conseguiram concluir a tarefa do cenário)
- Feedback qualitativo
  
A partir disso, organize os resultados e identifique padrões:
- Principais dificuldades enfrentadas pelos usuários.
- Quais tarefas foram concluídas sem problemas e quais apresentaram falhas.
- Sugestões de melhorias para interface, navegação e acessibilidade.

Dica: Agrupe problemas em níveis de prioridade:
- Crítico: Impede o uso do sistema.
- Moderado: Dificulta a experiência, mas não impede o uso.
- Leve: Pode ser melhorado, mas não compromete a usabilidade.

Apresente propostas de ações para corrigir os problemas críticos e recorrentes identificados e proponha melhorias incrementais para otimizar a experiência do usuário.

As referências abaixo irão auxiliá-lo na geração do artefato “Registro de Testes de Usabilidade”.

> **Links Úteis**:
> - [Ferramentas de Testes de Usabilidade](https://www.usability.gov/how-to-and-tools/resources/templates.html)
