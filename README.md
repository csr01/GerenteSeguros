# GerenteSeguros - Instruções de Execução

## Pré-requisitos
- .NET 8 SDK instalado
- SQL Server disponível (local ou remoto)
- Visual Studio recomendado para desenvolvimento e execução dos testes

## 1. Configuração do Banco de Dados

1. Crie o banco de dados e as tabelas executando o script do arquivo: SQLQuery_1.sql que se encontra na psata SQL
2. Ajuste a string de conexão em `ContratacaoService/appsettings.json` se necessário.

## 2. Executando PropostaService

1. Abra o projeto `PropostaService` no Visual Studio.
2. Execute o comando __Debug > Start Debugging__ ou pressione F5.
3. O serviço estará disponível em `http://localhost:5025`.

## 3. Executando ContratacaoService

1. Abra o projeto `ContratacaoService` no Visual Studio.
2. Execute o comando __Debug > Start Debugging__ ou pressione F5.
3. O serviço irá consumir o `PropostaService` via HTTP conforme configurado em `appsettings.json`.

## 4. Executando Testes

1. Abra o projeto de testes no Visual Studio.
2. Execute os testes usando __Test > Run All Tests__ ou pressione Ctrl+R, A.
3. Os testes unitários utilizam mocks, não exigindo dependências externas ativas.

## 5. Observações

- Certifique-se de que o SQL Server está rodando e acessível.
- Para dúvidas sobre endpoints, consulte os controllers de cada serviço.

