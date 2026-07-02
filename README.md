# Sistema de Gerenciamento de Estoque

API REST em .NET 8 (Clean Architecture) para cadastro de usuários, produtos e controle de estoque
(entradas, saídas, reservas, ajustes) com autenticação JWT e autorização por papéis.

Stack: C# / .NET 8, PostgreSQL, Entity Framework Core, JWT, Docker / Docker Compose.

## Como rodar

```bash
docker compose up -d --build
```

A API sobe em `http://localhost:5000`, o Postgres em `localhost:5434` (host) / `db:5432` (rede
interna do compose). As migrations do EF Core rodam automaticamente no startup.

## Regras de negócio

### Usuário

| RN | Regra |
|---|---|
| RN01 | Email é obrigatório e único. |
| RN02 | Senha deve ter no mínimo 8 caracteres; nunca é retornada em nenhum DTO de resposta. |
| RN03 | Login inválido (email ou senha incorretos) retorna sempre a mesma mensagem genérica ("Invalid email or password"), sem indicar qual campo falhou. |

### Produto

| RN | Regra |
|---|---|
| RN04 | `Name` deve ter entre 2 e 200 caracteres. |
| RN05 | `Code` é obrigatório e único, comparado de forma case-insensitive. |
| RN06 | `Price` deve ser >= 0. |
| RN07 | `MinimumStock` deve ser >= 0. |
| RN08 | Todo produto é criado com `QuantityInStock = 0` — estoque só é alterado pelo módulo de Estoque. |
| RN09 | `Update` nunca altera `QuantityInStock`/`ReservedQuantity`, mesmo que enviados no corpo da requisição. |
| RN10 | `Delete` é soft delete (`IsActive = false`); bloqueado se `QuantityInStock > 0` ou `ReservedQuantity > 0` (é preciso zerar o estoque e cancelar reservas antes). |
| RN11 | `Get` retorna o produto mesmo se inativo (auditoria histórica). `List` retorna apenas produtos ativos e aceita busca opcional por `Name` ou `Code`. |
| RN12 | Concorrência otimista via coluna de sistema `xmin` nativa do Postgres (não é um `RowVersion` manual estilo SQL Server). |

### Movimentação de estoque

| RN | Regra |
|---|---|
| RN13 | Toda movimentação é bloqueada se o produto estiver inativo (`IsActive = false`). |
| RN14 | Entrada (`Entry`): `Quantity > 0`; soma em `QuantityInStock`. |
| RN15 | Saída (`Exit`): `Quantity > 0` e `<= AvailableQuantity`; subtrai de `QuantityInStock`. |
| RN16 | Reserva (`Reservation`): `Quantity > 0` e `<= AvailableQuantity`; soma em `ReservedQuantity` (não mexe em `QuantityInStock`). |
| RN17 | Cancelamento de reserva (`ReservationCancellation`): `Quantity > 0` e `<= ReservedQuantity` atual; subtrai de `ReservedQuantity`. |
| RN18 | Ajuste manual (`ManualAdjustment`): `NewQuantity >= 0` e `>= ReservedQuantity` (não pode deixar reservado > estoque); `Reason` é **obrigatório** (diferente das demais operações, onde é opcional). |
| RN19 | Toda movimentação grava `PerformedByUserId`/`PerformedByUserName` extraídos das claims do JWT — nunca do corpo da requisição. |
| RN20 | `Product` + `StockMovement` são gravados na mesma transação via `IUnitOfWork.doCommit()`. |
| RN21 | `StockMovement` é um log de auditoria imutável — nunca é atualizado ou apagado. |

### Geral

| RN | Regra |
|---|---|
| RN22 | Toda listagem paginada aceita no máximo 100 itens por página (`pageSize` é limitado no servidor, independentemente do que for enviado). |

## Endpoints x Roles

| Método | Rota | Ação | Roles permitidas |
|---|---|---|---|
| POST | `/api/auth/login` | Autenticar | Público |
| POST | `/api/users` | Criar usuário | Administrator |
| GET | `/api/users` | Listar usuários | Administrator |
| GET | `/api/users/{id}` | Buscar usuário | Administrator |
| PUT | `/api/users/{id}` | Atualizar usuário | Administrator |
| DELETE | `/api/users/{id}` | Remover usuário | Administrator |
| POST | `/api/products` | Criar produto | Administrator |
| GET | `/api/products` | Listar produtos (ativos) | Administrator, Operator, Consultant |
| GET | `/api/products/{id}` | Buscar produto (mesmo inativo) | Administrator, Operator, Consultant |
| PUT | `/api/products/{id}` | Atualizar produto | Administrator |
| DELETE | `/api/products/{id}` | Remover produto (soft delete) | Administrator |
| POST | `/api/stock/entry` | Entrada de estoque | Administrator, Operator |
| POST | `/api/stock/exit` | Saída de estoque | Administrator, Operator |
| POST | `/api/stock/reservation` | Reservar estoque | Administrator, Operator |
| POST | `/api/stock/reservation/cancel` | Cancelar reserva | Administrator, Operator |
| POST | `/api/stock/adjustment` | Ajuste manual de estoque | Administrator |
| GET | `/api/stock/history` | Histórico de movimentações | Administrator, Operator, Consultant |

## Referência das rotas

Todas as rotas (exceto `POST /api/auth/login`) exigem o header `Authorization: Bearer {token}`,
obtido no login. Toda resposta segue o envelope `ApiResponse<T>` (sucesso ou erro) ou
`PagedResponse<T>` para listagens paginadas.

### Autenticação

**`POST /api/auth/login`** — Público. Autentica e retorna o token JWT.

```json
// Request
{ "email": "admin@empresa.com", "password": "senha1234" }

// Response 200
{
  "success": true,
  "data": {
    "token": "eyJhbGciOi...",
    "expiresAt": "2026-07-02T02:21:48Z",
    "user": { "id": "...", "firstName": "Maria", "lastName": "Silva", "email": "...", "accessType": "Administrator" }
  }
}
```

### Usuários (`/api/users`) — restrito a Administrator

| Rota | Descrição |
|---|---|
| `POST /api/users` | Cria usuário. Body: `firstName`, `lastName`, `email`, `password` (mín. 8 chars), `accessType` (`Administrator`\|`Operator`\|`Consultant`). |
| `GET /api/users?pageNumber=&pageSize=` | Lista paginada (máx. 100 por página). |
| `GET /api/users/{id}` | Busca por id. |
| `PUT /api/users/{id}` | Atualiza `firstName`, `lastName`, `email`, `accessType`. |
| `DELETE /api/users/{id}` | Remove o usuário. |

### Produtos (`/api/products`)

| Rota | Roles | Descrição |
|---|---|---|
| `POST /api/products` | Administrator | Cria produto. Body: `name` (2-200 chars), `code` (único, case-insensitive), `description?`, `price` (>= 0), `minimumStock` (>= 0). Sempre criado com `quantityInStock = 0`. |
| `GET /api/products?pageNumber=&pageSize=&search=` | Administrator, Operator, Consultant | Lista paginada de produtos ativos; `search` filtra por `name` ou `code`. |
| `GET /api/products/{id}` | Administrator, Operator, Consultant | Busca por id — retorna mesmo se inativo (auditoria). |
| `PUT /api/products/{id}` | Administrator | Atualiza `name`, `code`, `description?`, `price`, `minimumStock`. Nunca altera estoque. |
| `DELETE /api/products/{id}` | Administrator | Soft delete (`isActive = false`). Bloqueado se houver `quantityInStock` ou `reservedQuantity` > 0. |

```json
// GET /api/products/{id} — Response 200
{
  "success": true,
  "data": {
    "id": "...", "name": "Mouse Gamer", "code": "MOUSE-001", "description": "Mouse RGB",
    "price": 199.90, "quantityInStock": 20, "reservedQuantity": 5, "availableQuantity": 15,
    "minimumStock": 5, "isActive": true, "createdAt": "...", "updatedAt": "..."
  }
}
```

### Estoque (`/api/stock`)

Todas as rotas de movimentação recebem `productId` + `quantity` (exceto o ajuste, que usa
`newQuantity`) e um `reason` opcional (obrigatório apenas no ajuste). `performedByUserId` e
`performedByUserName` **nunca** vêm do body — são extraídos do token JWT de quem chama.

| Rota | Roles | Body | Regra principal |
|---|---|---|---|
| `POST /api/stock/entry` | Administrator, Operator | `productId`, `quantity` (> 0), `reason?` | Soma em `quantityInStock`. |
| `POST /api/stock/exit` | Administrator, Operator | `productId`, `quantity` (> 0), `reason?` | Subtrai de `quantityInStock`; bloqueia se `quantity > availableQuantity`. |
| `POST /api/stock/reservation` | Administrator, Operator | `productId`, `quantity` (> 0), `reason?` | Soma em `reservedQuantity`; bloqueia se `quantity > availableQuantity`. |
| `POST /api/stock/reservation/cancel` | Administrator, Operator | `productId`, `quantity` (> 0), `reason?` | Subtrai de `reservedQuantity`; bloqueia se `quantity > reservedQuantity`. |
| `POST /api/stock/adjustment` | Administrator | `productId`, `newQuantity` (>= 0 e >= `reservedQuantity`), `reason` (**obrigatório**) | Define `quantityInStock = newQuantity` diretamente. |
| `GET /api/stock/history?pageNumber=&pageSize=&productId=` | Administrator, Operator, Consultant | — | Lista paginada de `StockMovement`; `productId` filtra o histórico de um produto. |

Todas as rotas de movimentação (exceto `history`) retornam o mesmo formato:

```json
// Response 200
{
  "success": true,
  "data": {
    "movement": {
      "id": "...", "productId": "...", "type": "Entry", "quantity": 20,
      "previousQuantity": 0, "newQuantity": 20, "reason": "Initial stock",
      "performedByUserId": "...", "performedByUserName": "Operator One", "createdAt": "..."
    },
    "product": { "id": "...", "quantityInStock": 20, "reservedQuantity": 0, "availableQuantity": 20, "...": "..." }
  }
}
```

`type` é um dos valores de `StockMovementType`: `Entry`, `Exit`, `Reservation`,
`ReservationCancellation`, `ManualAdjustment`.

## Testes

```bash
dotnet test
```

Cobre entidades de Domain e regras de negócio das UseCases de Application (User, Product e Stock),
incluindo os cenários mais sensíveis: saída sem estoque suficiente, ajuste manual sem `Reason`,
exclusão de produto com estoque/reserva pendente, reserva excedendo disponibilidade e bloqueio de
movimentação em produto inativo.
