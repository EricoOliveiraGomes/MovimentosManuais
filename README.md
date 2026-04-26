# Movimentos Manuais

Solucao ASP.NET Core MVC em camadas para inclusao e consulta de movimentos manuais, utilizando ADO.NET e SQL Server.

## Estrutura

- `Script.sql`: cria login, banco, usuario, tabelas, constraints, descricoes, stored procedure e carga inicial.
- `MovimentosManuais.slnx`: solution para abrir no Visual Studio 2026 com .NET 10.
- `src/MovimentosManuais.CrossCutting`: entidades anemicas e modelos compartilhados.
- `src/MovimentosManuais.Domain`: contratos de repositorio, regras e servico de dominio.
- `src/MovimentosManuais.Application`: servicos de aplicacao e modelos usados pela UI.
- `src/MovimentosManuais.Infrastructure`: implementacoes ADO.NET e acesso a dados.
- `src/MovimentosManuais.Web`: interface MVC para manutencao e consulta da tabela `MOVIMENTO_MANUAL`.

## Como executar

1. Execute o `Script.sql` na instancia `.\SQLEXPRESS`.
2. Abra `MovimentosManuais.slnx` no Visual Studio 2026 com .NET 10.
3. Defina `src/MovimentosManuais.Web` como projeto de inicializacao.
4. Execute a aplicacao.

## Conexao utilizada pela aplicacao

- Servidor: `.\SQLEXPRESS`
- Banco: `MovimentosManuais`
- Usuario: `candidato`
- Senha: `candidato123`
