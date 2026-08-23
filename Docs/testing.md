# Testes Manuais — StockAPI

Testes manuais realizados via Swagger UI, validando o fluxo completo da API (Controller → AppDbContext → Banco MySQL) com dados reais.

Data: 23/08/2026

## Produtos

- [x] Listar produtos com banco vazio — `GET /api/v1/produtos` retornou 200 com lista vazia
- [x] Buscar produto por id inexistente — `GET /api/v1/produtos/1` retornou 404 (`ProblemDetails` padrão do ASP.NET Core)
- [x] Cadastrar produto — `POST /api/v1/produtos` retornou 201; produto confirmado no banco via SELECT direto
- [x] Buscar produto por id existente — `GET /api/v1/produtos/1` retornou 200 com os dados corretos
- [x] Listar produtos com 1 item cadastrado — `GET /api/v1/produtos` retornou 200 com a lista refletindo o produto criado
- [x] Atualizar produto (completo) — `PUT /api/v1/produtos/1` retornou 204; alteração de todos os campos confirmada via GET by id
- [x] Atualizar produto inexistente — `PUT /api/v1/produtos/999` retornou 404 com mensagem "Produto não encontrado."
- [x] Atualizar produto (parcial) — `PATCH /api/v1/produtos/1` enviando apenas `quantidadeEstoque` retornou 204; apenas o campo enviado foi alterado, demais campos permaneceram intactos
- [x] Atualizar (parcial) produto inexistente — `PATCH /api/v1/produtos/999` retornou 404 com mensagem "Produto não encontrado."
- [x] Excluir produto — `DELETE /api/v1/produtos/1` retornou 204; confirmado via GET by id retornando 404 em seguida
- [x] Excluir produto já excluído/inexistente — `DELETE /api/v1/produtos/1` (segunda tentativa) retornou 404 (`ProblemDetails` padrão)

## Observações

- O campo `Preco` (decimal) foi persistido no MySQL com precisão excessiva (`decimal(65,30)` por padrão do Pomelo/EF Core), ex: `250.900000000000000000000000000000`. Não afeta o funcionamento nem a serialização JSON (retorna limpo, ex: `250.9`), mas é uma melhoria futura: configurar precisão explícita (`decimal(10,2)`) via Fluent API ou Data Annotation.