# Arquitetura da Solução

<span style="color:red">Pré-requisitos: <a href="3-Projeto de Interface.md"> Projeto de Interface</a></span>

Definição de como o software é estruturado em termos dos componentes que fazem parte da solução e do ambiente de hospedagem da aplicação.

## Diagrama de Classes

<img src="img/diagrama-classes.png" alt="Diagrama de Classes">

## Modelo ER (Projeto Conceitual)

<img src="img/diagrama-er.png" alt="Diagrama Entidade-Relacionamento">


## Projeto da Base de Dados

<img src="img/bd-relacional.png" alt="Projeto da Base de Dados">


## Tecnologias Utilizadas

As tecnologias utilizadas para desenvolvimento e implementação da aplicação foram:

* HTML: utilizado no front-end para definição da estrutura e conteúdo das telas. 
* CSS: utilizado no front-end para definição do estilo e responsividade das telas.
* Bootstrap: utilizado no front-end para facilitar a estilização e responsividade.
* JavaScript: linguagem de programação utilizada para permitir a interatividade, manipulação dinâmica de elementos e validações de dados no lado do cliente.
* C#: linguagem de programação para implementar o back-end da aplicação.
* ASPNET Core 8.0: framework de desenvolvimento web utilizado.
* Entity Framework Core: utilizado como  ORM (Object-Relational Mapping).
* SQL Server: banco de dados relacional utilizado.
* Visual Studio: IDE utilizada para desenvolvimento da aplicação.
* Git e Git Hub: utilizados para versionamento do código e para armazenamento do repositório.

## Hospedagem

A aplicação foi hospedada na plataforma Microsoft Azure. Para isso, foram seguidos os seguintes passos:

* Criação de um novo grupo de recursos, que irá conter a aplicação e o banco de dados;
* Criação de novo recurso de Serviço de Aplicativo a partir do GitHub Actions; 
* Configuração do workflow no GitHub Actions;
* Criação de novo recurso SQL Server;
* Conexão do Serviço de Aplicativo com o SQL Server criado.

### Link da hospedagem

https://cestasolidaria-hvdkhqg4a4enghc3.brazilsouth-01.azurewebsites.net/