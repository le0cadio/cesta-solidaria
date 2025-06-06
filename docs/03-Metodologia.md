
# Metodologia

Para garantir uma abordagem estruturada e eficiente no desenvolvimento do projeto, adotamos o framework ágil SCRUM. Essa metodologia organiza o trabalho em ciclos curtos, chamados sprints, permitindo entregas frequentes e adaptação contínua às necessidades do projeto. O SCRUM promove a colaboração entre os membros da equipe, garantindo alinhamento em relação às metas e prioridades. Além disso, por meio de cerimônias como Daily Scrum, Sprint Planning, Sprint Review e Retrospective, o processo se mantém dinâmico e transparente, proporcionando maior controle sobre o progresso e aprimorando a qualidade do produto final.

## Controle de Versão

A ferramenta de controle de versão adotada no projeto foi o
[Git](https://git-scm.com/), sendo que o [Github](https://github.com)
foi utilizado para hospedagem do repositório.

O projeto segue a seguinte convenção para o nome de branches:

- `main`: versão estável já testada do software
- `develop`: versão de desenvolvimento do software
- `feat/[nome-da-funcionalidade]` : versão de desenvolvimento de uma funcionalidade especifica 

Quanto à gerência de issues, o projeto adota a seguinte convenção para
etiquetas:

- `documentation`: melhorias ou acréscimos à documentação
- `feature`: uma nova funcionalidade precisa ser introduzida
 
No início de cada nova sprint, foram criadas as issues relativas ao backlog da respectiva sprint e essas issues foram atribuídas a um ou mais membros da equipe. Para desenvolver novas funcionalidades, foram criadas branches específicas para cada funcionalidade desenvolvida a partir da branch develop. Depois que cada funcionalidade foi completamente desenvolvida e testada, foi realizado o merge com a branch develop. Ao fim de cada sprint, foi realizado o merge da branch develop com a branch main.

## Gerenciamento de Projeto
A metodologia ágil escolhida para o desenvolvimento deste projeto foi o SCRUM, pois como citam Amaral, Fleury e Isoni (2019, p. 68), seus benefícios são a

“visão clara dos resultados a entregar; ritmo e disciplina necessários à execução; definição de papéis e responsabilidades dos integrantes do projeto (Scrum Owner, Scrum Master e Team); empoderamento dos membros da equipe de projetos para atingir o desafio; conhecimento distribuído e compartilhado de forma colaborativa; ambiência favorável para crítica às ideias e não às pessoas.”

### Divisão de Papéis
A equipe utiliza o Scrum com base:

- Scrum Master: Isabela.
- Product Owner: Michelle.
- Equipe de Desenvolvimento: Agamenon, Guilherme,  Harrison,  Isabela,  Marcelo e  Michelle.
- Equipe de Design: Harrison, Isabela e Guilherme.

### Processo
Utilizando o Github Project como ferramenta de apoio, o processo é estruturado da seguinte maneira:

- Backlog: Recebe as tarefas a serem trabalhadas e representa o Product Backlog. Todas as tividades devem ser incorporadas a esta lista.

- ToDo: Representa atividades que devemos trabalhar.

- Doing: Quando uma tarefa for iniciada, ela deve ser movida para essa lista.

- Done: Aqui ficam as tarefas finalizadas por todo o processo.

### Ferramentas

As ferramentas empregadas no projeto são:

- GitHub: plataforma utilizada para armazenar o repositório de código-fonte e de documentação. 
- GitHub Project: utilizado como ferramenta para organizar e acompanhar as tarefas do projeto, por meio de um quadro Kanban.
- Microsoft Teams: utilizado como ferramenta de comunicação para realização das reuniões em grupo semanais.
- WhatsApp: utilizado como ferramenta para comunicar de forma rápida e imediata as informações necessárias entre as reuniões de equipe.
- Figma: utilizado para o design da interface, prototipagem de telas e construção do template padrão da aplicação.
- Miro: utilizado para construção do fluxo do usuário.
- Lucid: utilizado para construção dos diagramas da arquitetura da solução.
- Visual Studio: utilizado como ferramenta de edição de código.
- Azure: utilizado como plataforma de hospedagem da aplicação.

As ferramentas descritas foram escolhidos por permitirem boa integração entre si e com as tecnologias utilizadas para desenvolvimento da aplicação, além de estarem disponíveis para uso gratuito ou por meio da licença de estudante oferecida pela PUC Minas.

| FUNÇÃO                              | PLATAFORMA                         | LINK DE ACESSO                         |
|-------------------------------------|------------------------------------|----------------------------------------|
| Repositório de código fonte         | GitHub                             | https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-1-e2-proj-int-t1-cesta-solidaria |
| Documentos do projeto               | GitHub                             | https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-1-e2-proj-int-t1-cesta-solidaria/tree/main/docs                           |
| Projeto de Interface                | Figma                              | https://www.figma.com/design/D9RoQdCIQ07Mcm7xII9Pcq/Plataforma-Cesta-Solid%C3%A1ria?node-id=0-1&t=kogHHAMPRvDzwDqs-1                           |
| Gerenciamento do Projeto            | GitHub Projects                    | https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-1-e2-proj-int-t1-cesta-solidaria/projects?query=is%3Aopen     |
| Hospedagem                          | Azure                        | https://cestasolidaria-hvdkhqg4a4enghc3.brazilsouth-01.azurewebsites.net/                           |
| Arquitetura de solução              | Lucid                        | https://lucid.app/lucidchart/25fce9dc-fb48-42d8-9f4e-ae2c3e715541/edit?viewport_loc=-747%2C-548%2C2032%2C945%2C3iag3E.Wdzv.&invitationId=inv_a54c3498-1980-4343-b432-723e62eac170
| Fluxo do Usuário                    | Miro                        | https://miro.com/app/board/uXjVIPTU9mI=/?share_link_id=351773942226

                             

### Organização de código

Todos os artefatos relacionados a implementação e visualização dos conteúdos do projeto do site deverão ser inseridos na pasta src.