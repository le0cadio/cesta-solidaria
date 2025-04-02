
# Metodologia

Para garantir uma abordagem estruturada e eficiente no desenvolvimento do projeto, adotamos o framework ágil SCRUM. Essa metodologia organiza o trabalho em ciclos curtos, chamados sprints, permitindo entregas frequentes e adaptação contínua às necessidades do projeto. O SCRUM promove a colaboração entre os membros da equipe, garantindo alinhamento em relação às metas e prioridades. Além disso, por meio de cerimônias como Daily Scrum, Sprint Planning, Sprint Review e Retrospective, o processo se mantém dinâmico e transparente, proporcionando maior controle sobre o progresso e aprimorando a qualidade do produto final.

## Controle de Versão

A ferramenta de controle de versão adotada no projeto foi o
[Git](https://git-scm.com/), sendo que o [Github](https://github.com)
foi utilizado para hospedagem do repositório.

O projeto segue a seguinte convenção para o nome de branches:

- `main`: versão estável já testada do software
- `unstable`: versão já testada do software, porém instável
- `testing`: versão em testes do software
- `dev`: versão de desenvolvimento do software

Quanto à gerência de issues, o projeto adota a seguinte convenção para
etiquetas:

- `documentation`: melhorias ou acréscimos à documentação
- `bug`: uma funcionalidade encontra-se com problemas
- `enhancement`: uma funcionalidade precisa ser melhorada
- `feature`: uma nova funcionalidade precisa ser introduzida

Discuta como a configuração do projeto foi feita na ferramenta de versionamento escolhida. Exponha como a gerência de tags, merges, commits e branchs é realizada. Discuta como a gerência de issues foi realizada.

## Gerenciamento de Projeto
A metodologia ágil escolhida para o desenvolvimento deste projeto foi o SCRUM, pois como citam Amaral, Fleury e Isoni (2019, p. 68), seus benefícios são a

“visão clara dos resultados a entregar; ritmo e disciplina necessários à execução; definição de papéis e responsabilidades dos integrantes do projeto (Scrum Owner, Scrum Master e Team); empoderamento dos membros da equipe de projetos para atingir o desafio; conhecimento distribuído e compartilhado de forma colaborativa; ambiência favorável para crítica às ideias e não às pessoas.”

### Divisão de Papéis
A equipe utiliza o Scrum com base:

- Scrum Master: Isabela.
- Product Owner: Michelle.
- Equipe de Desenvolvimento: Agamenon, Guilherme,  Harrison,  Isabela,  Marcelo e  Michelle.
- Equipe de Design: Harrison e Guilherme.

### Processo
Utilizando o Github Project como ferramenta de apoio, o processo é estruturado da seguinte maneira:

- Backlog: Recebe as tarefas a serem trabalhadas e representa o Product Backlog. Todas as tividades devem ser incorporadas a esta lista.

- ToDo: Representa atividades que devemos trabalhar.

- Doing: Quando uma tarefa for iniciada, ela deve ser movida para essa lista.

- Done: Aqui ficam as tarefas finalizadas por todo o processo.

### Ferramentas

As ferramentas empregadas no projeto são:

- Editor de código.
- Ferramentas de comunicação
- Ferramentas de desenho de tela (_wireframing_)

O editor de código foi escolhido porque ele possui uma integração com o
sistema de versão. As ferramentas de comunicação utilizadas possuem
integração semelhante e por isso foram selecionadas. Por fim, para criar
diagramas utilizamos essa ferramenta por melhor captar as
necessidades da nossa solução.

As ferramentas empregadas no projeto são:
| AMBIENTE                            | PLATAFORMA                         | LINK DE ACESSO                         |
|-------------------------------------|------------------------------------|----------------------------------------|
| Repositório de código fonte         | GitHub                             | https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-1-e2-proj-int-t1-cesta-solidaria |
| Documentos do projeto               | GitHub                             | http://....                            |
| Projeto de Interface                | Figma                              | https://www.figma.com/files/team/1472257228900137019/project/356507321/Cesta-Solidária?fuid=1485711008903072748                           |
| Gerenciamento do Projeto            | GitHub Projects                    | https://github.com/ICEI-PUC-Minas-PMV-ADS/pmv-ads-2025-1-e2-proj-int-t1-cesta-solidaria/projects?query=is%3Aopen     |
| Hospedagem                          | Azure                        | http://....                            |
| Arquitetura de solução                          | Lucid                        | https://lucid.app/lucidchart/25fce9dc-fb48-42d8-9f4e-ae2c3e715541/edit?invitationId=inv_a54c3498-1980-4343-b432-723e62eac170
| Fluxo do Usuário                          | Miro                        | https://miro.com/app/board/uXjVIPTU9mI=/?share_link_id=351773942226

                             

### Organização de código

Todos os artefatos relacionados a implementação e visualização dos conteúdos do projeto do site deverão ser inseridos na pasta src.