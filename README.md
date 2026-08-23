# StockAPI

API REST para gerenciamento de estoque de produtos, desenvolvida em C# (.NET 8) com EF Core e MySQL — criada como projeto de estudo para consolidar conceitos de **Entity Framework Core (Code First)**.

## Objetivo

Este projeto foi desenvolvido com foco em aprendizado, isolando o fluxo completo do EF Core em um escopo enxuto (uma única tabela, sem relacionamentos), aplicando na prática:

- **EF Core Code First** — Model → DbContext → Migrations → Database
- **REST** — Verbos HTTP semanticamente corretos (GET, POST, PUT, PATCH, DELETE) e status codes apropriados
- **DTOs** — Separação entre a entidade de domínio e os contratos de entrada/saída da API
- **Migrations** — Versionamento de schema, incluindo ajuste fino de tipos de coluna (precisão de `decimal`)

Mais do que um simples CRUD, o StockAPI foi pensado para fixar decisões que também aparecem em APIs profissionais: uso de DTOs em vez de expor a entidade diretamente e tratamento de erros com status codes corretos.

## Tecnologias

- **C# / .NET 8** — ASP.NET Core Web API
- **Entity Framework Core** — ORM, abordagem Code First
- **Pomelo.EntityFrameworkCore.MySql** — Provider EF Core para MySQL
- **MySQL** — Banco de dados relacional
- **Swagger (Swashbuckle)** — Documentação e testes interativos dos endpoints

## Arquitetura

Projeto enxuto, sem camadas de Service/Repository — o Controller acessa o `AppDbContext` diretamente, já que o escopo não tem regras de negócio além de validação de existência do recurso:

```
StockAPI/
├── Controllers/
│   └── ProdutosController.cs   # endpoints da API
├── Models/
│   └── Produto.cs              # entidade mapeada para o banco
├── DTOs/
│   ├── ProdutoCreateDto.cs     # contrato de criação
│   ├── ProdutoUpdateDto.cs     # contrato de atualização completa
│   └── ProdutoPatchDto.cs      # contrato de atualização parcial
├── Data/
│   └── AppDbContext.cs         # contexto do EF Core
├── Migrations/                 # histórico de migrations
├── Docs/
│   └── testing.md              # documentação de testes manuais
├── appsettings.example.json    # modelo de configuração (sem credenciais)
└── Program.cs                  # composição de serviços e ponto de entrada
```

**Fluxo de dependências:** `Controller → AppDbContext → Database`

## Modelo de dados

Uma única tabela, sem relacionamentos:

**Produto**
| Campo               | Tipo           | Observação                  |
|---------------------|----------------|------------------------------|
| Id                  | int (PK)       | Gerado pelo banco            |
| Nome                | string         | Obrigatório                  |
| Descricao           | string?        | Opcional                     |
| Preco               | decimal(10,2)  | Precisão ajustada via migration |
| QuantidadeEstoque   | int            | Obrigatório                  |

## Funcionalidades

### Produtos
- Listar todos os produtos
- Buscar produto por id
- Cadastrar produto
- Atualizar produto (completo — todos os campos obrigatórios no corpo)
- Atualizar produto (parcial — apenas os campos enviados são alterados)
- Excluir produto

### Endpoints

Base route: `/api/v1/produtos`

| Verbo  | Rota                    | Descrição                              |
|--------|--------------------------|------------------------------------------|
| GET    | `/api/v1/produtos`      | Lista todos os produtos                  |
| GET    | `/api/v1/produtos/{id}` | Busca um produto por id                  |
| POST   | `/api/v1/produtos`      | Cria um novo produto                     |
| PUT    | `/api/v1/produtos/{id}` | Atualiza um produto (todos os campos)    |
| PATCH  | `/api/v1/produtos/{id}` | Atualiza um produto (campos opcionais)   |
| DELETE | `/api/v1/produtos/{id}` | Remove um produto                        |

O `PATCH` usa um DTO simplificado com campos opcionais (`ProdutoPatchDto`), sem uso de `JsonPatchDocument`, verificando `!= null` (tipos de referência) e `.HasValue` (tipos de valor nullable) para aplicar apenas as alterações enviadas.

## Como rodar o projeto

### Pré-requisitos
- .NET 8 SDK
- MySQL instalado e rodando
- `dotnet-ef` instalado globalmente:
  ```bash
  dotnet tool install --global dotnet-ef
  ```

### Passo a passo

1. Clone o repositório:
   ```bash
   git clone <url-do-repo>
   cd StockAPI
   ```

2. Configure a conexão com o banco:
   - Copie `appsettings.example.json` para `appsettings.json`
   - Preencha com suas credenciais do MySQL

3. Restaure os pacotes:
   ```bash
   dotnet restore
   ```

4. Aplique as migrations (cria o banco e a tabela `Produtos` automaticamente):
   ```bash
   dotnet ef database update
   ```

5. Rode o projeto:
   ```bash
   dotnet run
   ```

6. Acesse o Swagger em `https://localhost:{porta}/swagger` para explorar e testar os endpoints.

## Testes

Foram realizados testes manuais (smoke tests) via Swagger, cobrindo o fluxo completo de cada endpoint em cenários de sucesso e erro. Documentação completa em [`docs/testing.md`](docs/testing.md).

## Notas de desenvolvimento

- O campo `Preco` foi configurado explicitamente como `decimal(10,2)` via Data Annotation (`[Column(TypeName = "decimal(10,2)")]`), corrigindo a precisão excessiva (`decimal(65,30)`) gerada por padrão pelo Pomelo/EF Core. Ajuste aplicado via migration dedicada.
- `appsettings.json` está no `.gitignore` para não versionar credenciais locais; `appsettings.example.json` serve como modelo de referência.

## Possíveis melhorias futuras

- Testes automatizados (unitários e de integração)
- Validações mais robustas nos DTOs (ex: `[Required]`, `[MaxLength]`, `[Range]`)
- Tratamento global de exceções (middleware)
- Paginação no `GET /api/v1/produtos`
- Camada de Service/Repository, caso o escopo cresça além de um CRUD simples
