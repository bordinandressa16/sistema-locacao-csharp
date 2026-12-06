# Sistema de Locação de Veículos

Projeto acadêmico desenvolvido individualmente no Instituto Federal de São Paulo (IFSP), utilizando C# e Windows Forms para gerenciar o processo de locação de veículos.

## Sobre o projeto

O Sistema de Locação de Veículos é uma aplicação desktop que permite cadastrar clientes e veículos, registrar locações e acompanhar as informações relacionadas às operações realizadas.

O sistema integra recursos de gerenciamento de dados, consulta de disponibilidade de veículos, cálculo de valores de locação e geração de relatórios.

## Funcionalidades

- Cadastro, consulta, alteração e remoção de clientes;
- Cadastro, consulta, alteração e remoção de veículos;
- Registro de locações com datas de início e término;
- Verificação da disponibilidade de veículos no período selecionado;
- Cálculo do valor total da locação com base no valor diário;
- Envio de e-mail com informações da locação;
- Geração de gráficos com a quantidade de locações por modelo de veículo;
- Visualização e impressão de relatórios.

## Tecnologias utilizadas

- C#
- Windows Forms
- .NET Framework 4.6.1
- Entity Framework 6
- SQL Server

## Configuração

O projeto utiliza SQL Server com autenticação integrada do Windows e uma base de dados local chamada `LPA`. A configuração da conexão está no arquivo `App.config`. Para executar a aplicação, é necessário configurar o SQL Server e disponibilizar a estrutura do banco de dados esperada pelo projeto.

O envio de e-mail utiliza credenciais informadas pelo usuário durante a execução. Não inclua senhas ou credenciais pessoais no repositório.

## Autoria

Projeto desenvolvido individualmente por **Andressa Bordin**.

## Contexto acadêmico

Trabalho desenvolvido no Instituto Federal de São Paulo (IFSP), como atividade acadêmica do quarto bimestre.
