# API de Pedidos

API REST desenvolvida em ASP.NET Core (.NET 8) para gerenciamento de pedidos.

## 🚀 Como rodar o projeto

1. **Clonar o repositório**
   ```b
   git clone https://github.com/math1614/pedidos-api-case.git
   cd pedidos-api-case
   cd API
   dotnet run

   dotnet watch run #se achar melhor

## Tecnologias
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- AutoMapper
- FluentValidation
- xUnit
- ILogger

## Funcionalidades
- Criar pedidos com itens
- Buscar pedido por ID
- Listar pedidos com filtro por status e paginação
- Cancelar pedido
- Marcar pedido como pago

## Regras de Negócio
- Pedido não pode ser criado sem itens
- Quantidade dos itens deve ser maior que zero
- Valor total é calculado automaticamente
- Pedido pago não pode ser cancelado

## Arquitetura
O projeto foi separado em camadas (API, Domain e Infrastructure) para manter o código organizado e facilitar manutenção

# Perguntas Técnicas

## Lógica / Arquitetura

**1. Você tem uma API lenta. Como investigaria o problema?** 
Começaria olhando logs e métricas para entender onde está a lentidão. Depois analisaria se o problema é banco, código ou alguma dependência externa.

**2. Endpoint muito chamado, sem parâmetros, com query pesada. Como melhorar?**  
Usaria cache para evitar consultar o banco toda vez e revisaria a query para deixá‑la mais leve.

**3. Como garantir que uma operação crítica não seja executada duas vezes?**  
Usando idempotência, validações no banco e controle de transação para evitar duplicidade.

**4. Como lidar com concorrência em atualização de dados?**  
Usando controle de versão dos dados ou transações, dependendo da criticidade da operação.

**5. O que faria se um endpoint começasse a receber 10x mais tráfego?**  
Monitoraria, aplicaria cache, paginação e, se necessário, escalaria a aplicação.

**6. Endpoint funciona no Postman mas dá erro de CORS no browser. Por quê?**  
Porque o navegador aplica regras de CORS e o Postman não. Normalmente é falta de configuração de CORS na API.

## .NET / C#

**1. Diferença entre Task, ValueTask e async void?**  
Task é o mais comum para async. ValueTask é usado em casos específicos para evitar alocação. async void só deve ser usado em eventos.

**2. O que é Dependency Injection no .NET?**  
É uma forma de organizar dependências para deixar o código menos acoplado e mais fácil de testar.  
Transient cria sempre uma nova instância, Scoped uma por request e Singleton uma para toda a aplicação.

**3. O que é Middleware?**  
São componentes que fazem parte do pipeline da requisição, como autenticação, logging e tratamento de erros.

## Dapper

**1. Quando escolheria Dapper ao invés de EF Core?**  
Quando preciso de mais controle sobre SQL e performance em consultas específicas.

**2. Como evitar SQL Injection no Dapper?**  
Sempre usando parâmetros e nunca concatenando strings com dados do usuário.

## REST API

**1. Diferença entre PUT e PATCH?**  
PUT atualiza o recurso inteiro, PATCH atualiza apenas parte dele.

**2. Como versionar uma API?**  
Normalmente pela URL ou por header. Versão na URL é a mais simples.

**3. Códigos HTTP mais comuns?**  
200 sucesso, 201 criado, 400 erro de requisição, 401 não autenticado, 403 sem permissão, 404 não encontrado, 500 erro interno.

## Banco de Dados

**1. Diferença entre INNER JOIN e LEFT JOIN?**  
INNER JOIN retorna apenas registros com correspondência. LEFT JOIN retorna todos da tabela principal.

**2. O que é índice e quando pode atrapalhar?**  
Índice melhora leitura, mas pode deixar escrita mais lenta se usado em excesso.

**3. Diferença entre banco relacional e não relacional?**  
Relacional usa tabelas e relacionamentos. Não relacional é mais flexível e focado em escala.

## Observações
Validações de entrada foram feitas com FluentValidation, regras de negócio ficam no domínio e a paginação foi implementada para simular um cenário real.
