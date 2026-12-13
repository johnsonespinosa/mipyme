# BACKLOG — MiPyME Cuba

> **Leyenda**
> - Prioridad MoSCoW: **M** / **S** / **C** / **W**
> - Estimación: Fibonacci (1, 2, 3, 5, 8, 13)
> - Releases: R0 = Hardening, R1 = Núcleo, R2 = Auth, R3 = Ventas+Pagos+Frontend, R4 = Refinamiento

---

## 🧭 Épicas

| ID   | Épica                                          | Release | Prioridad |
|------|------------------------------------------------|---------|-----------|
| **E0** | **Hardening y Deuda Técnica Inicial**          | R0      | **M**     |
| E1   | Dominio y Modelado                             | R1      | M         |
| E2   | Catálogo de Productos y Categorías             | R1      | M         |
| E3   | Gestión de Inventario                          | R1      | M         |
| E4   | Autenticación y Permisos Completos             | R2      | M         |
| E5   | Carrito y Pedidos                              | R3      | M         |
| E6   | Pagos con Pasarelas Cubanas                    | R3      | M         |
| E7   | Frontend Blazor (Admin/Vendedor)               | R3      | S         |
| E8   | API Pública, Swagger y Versionado              | R1–R4   | M         |
| E9   | Reportes y Notificaciones                      | R4      | S         |
| E10  | Calidad, CI/CD y Despliegue                    | R4      | S         |

## Estado de releases

| Release | Estado |
|---------|--------|
| **R0** | ✅ 100% (hardening) |
| **R1** | 🟢 16/16 funcional · deuda cosmética documentada (US-31b y US-81a cerradas; US-14, US-22, US-80/82 pendientes) |
| **R2** | 🚧 En curso — R2a (US-40, US-40b y US-40g ✅; siguiente US-40h, luego US-40a, US-41, US-42) |
| **R3** | ⏳ Pendiente |
| **R4** | ⏳ Pendiente |

---

## E0 · Hardening y Deuda Técnica Inicial (R0 — Siguiente)

> Todas estas US son bloqueantes porque tocan **seguridad** o **calidad base**.

### US-00 · Mover JWT secret a User Secrets
- **Como** operador
- **Quiero** que el `JwtSettings:Secret` no esté en `appsettings.json`
- **Para** no exponer credenciales en el repositorio
- **Prioridad:** **M** · **Estimación:** 1 · **Release:** R0
- **Criterios de aceptación:**
  - `appsettings.json` contiene `"Secret": ""` o `"REPLACE_ME"`.
  - `appsettings.Development.json` referencia vía `dotnet user-secrets`.
  - README documenta cómo configurarlo.
  - `.gitignore` incluye cualquier archivo con secretos locales.

### US-01 · Implementar `PermissionProvider.GetForUserIdAsync` ✅ **DONE**
- **Como** sistema
- **Quiero** que el provider devuelva los permisos reales del usuario
- **Para** que la autorización por permisos funcione
- **Prioridad:** **M** · **Estimación:** 5 · **Release:** R0
- **Criterios de aceptación:**
  - Consulta los permisos del usuario a través de Identity (roles → permisos).
  - Cachea resultados por request.
  - Devuelve `[]` solo si el usuario no existe, nunca por TODO.
  - Cubierto con test unitario.
- **Implementado:** `PermissionProvider`, `RolePermissions`, `Permissions`, `DevAuthEndpoints`, `DebugEndpoints`
- **Tests:** 8 tests en `RolePermissionsTests.cs` cubriendo 4 roles
- **Commit:** `4130509`

### US-02 · Completar `PermissionAuthorizationHandler` ✅ **DONE**
- **Como** sistema
- **Quiero** que rechace usuarios no autenticados y evalúe permisos correctamente
- **Para** cerrar la brecha de seguridad actual
- **Prioridad:** **M** · **Estimación:** 3 · **Release:** R0
- **Criterios de aceptación:**
  - Si `context.User.Identity.IsAuthenticated == false` → `Forbid`.
  - Si el usuario no tiene el permiso requerido → `Forbid`.
  - Test unitario de los 3 escenarios (autenticado+permiso, autenticado sin permiso, anónimo).
- **Estado actual:**
  - ✅ `PermissionAuthorizationHandler` implementado
  - ✅ 4 tests pasando en `PermissionAuthorizationHandlerTests.cs`:
    - `HandleRequirementAsync_UserNotAuthenticated_ShouldFail`
    - `HandleRequirementAsync_AuthenticatedUserWithoutPermission_ShouldFail`
    - `HandleRequirementAsync_AuthenticatedUserWithPermission_ShouldSucceed`
    - `HandleRequirementAsync_InvalidUserId_ShouldFail`
  - ✅ Semántica correcta: 401 para no autenticado, 403 para sin permiso

### US-03 · Proyectos de tests en la solución ✅ **DONE**
- **Como** desarrollador
- **Quiero** `MiPyME.Domain.Tests` y `MiPyME.Application.Tests` en `tests/`
- **Para** tener base para pruebas continuas
- **Prioridad:** **M** · **Estimación:** 3 · **Release:** R0
- **Criterios de aceptación:**
  - Proyectos xUnit + Moq + FluentAssertions.
  - Al menos 1 test placeholder que pase.
  - `dotnet test` ejecuta ambos.
- **Estado actual:** Ambos proyectos funcionales.
  - `ApplicationTests`: **76 tests** (verificar con `dotnet test --list-tests` para desglose por archivo)
  - `DomainTests`: **88 tests** (Money 6, Sku 8, Direccion 9, Category 6, Product 12, Inventory 26, InventoryMovement 10, Order 19)
  - **Total proyecto**: **164 tests** (88 Domain + 76 Application)

### US-04 · CI mínimo con GitHub Actions ✅ **DONE**
- **Como** equipo
- **Quiero** un workflow que compile y testee en cada push/PR
- **Para** detectar roturas temprano
- **Prioridad:** **M** · **Estimación:** 2 · **Release:** R0
- **Criterios de aceptación:**
  - `.github/workflows/dotnet.yml` ejecuta `dotnet restore`, `dotnet build`, `dotnet test`.
  - Bloquea merge si falla (branch protection).
- **Estado actual:** Workflow creado en `.github/workflows/dotnet.yml`. Build y tests automatizados en cada push/PR. Validado localmente en Release mode (0 warnings, 17 tests passing).

### US-XX · Refactor: English permission strings + endpoints use constants ✅ **DONE**
- **Como** dev
- **Quiero** permisos y endpoints consistentes en inglés
- **Para** evitar typos, mejorar DX, y resistir cambios futuros
- **Prioridad:** M · **Estimación:** 3 · **Release:** R0
- **Estado actual:**
  - ✅ `Permissions.cs` — 15 constantes en inglés (`ProductsRead` → `"products:read"`)
  - ✅ Sin `UsersAccess` (orphan eliminado)
  - ✅ `PagosRead`/`PagosWrite` → `PaymentsRead`/`PaymentsWrite`
  - ✅ 7 endpoints con `.RequireAuthorization(Permissions.Xxx)` (antes strings hardcodeados)
  - ✅ **Bugfix seguridad**: `Categories/Create.cs` tenía `.RequireAuthorization()` sin policy → cualquier autenticado (incl. `Cliente`) podía crear. Fix: `Permissions.CategoriesWrite` (cliente → 403)
  - ✅ `Users/GetById.cs`: `Permissions.UsersAccess` → `Permissions.UsersRead`
  - ✅ `PermissionAuthorizationHandlerTests`: 7 asserts a constantes
  - ✅ BACKLOG + README con strings en inglés
- **Breaking change**: NO (permisos se computan por rol, no van en JWT)
- **Nueva US creada**: US-43a (revisar `Users/GetById` prematuro)
- **Commit**: `refactor(auth): translate permissions to English and use constants in endpoints`

---

## E1 · Dominio y Modelado (R1)

### US-10 · Value Objects base ✅ **DONE**
- **Como** desarrollador
- **Quiero** `Dinero`, `SKU`, `Direccion` como VOs en Domain
- **Para** encapsular invariantes del negocio
- **Prioridad:** M · **Estimación:** 3 · **Release:** R1
- **Estado actual:**
  - ✅ `Money` (`src/Domain/ValueObjects/Money.cs`) — completo con validación
  - ✅ `Sku` (`src/Domain/ValueObjects/Sku.cs`) — completo con validación (incluye validación de whitespace/empty)
  - ✅ `Direccion` (`src/Domain/ValueObjects/Direccion.cs`) — implementado con validaciones de campos requeridos
- **Tests:** `tests/DomainTests/ValueObjects/` — 6 tests `MoneyTests`, 8 tests `SkuTests`, 9 tests `DireccionTests` = **23 tests unitarios** cubriendo casos válidos e inválidos.

### US-11 · Entidades del catálogo ✅ **DONE**
- **Como** desarrollador
- **Quiero** entidades `Producto` y `Categoria`
- **Para** modelar el catálogo
- **Prioridad:** M · **Estimación:** 5 · **Release:** R1
- **Estado actual:**
  - ✅ `Category` (`src/Domain/Entities/Category.cs`) — hereda `Entity`, domain events, navegación a Products, factory method `Create`
  - ✅ `Product` (`src/Domain/Entities/Product.cs`) — hereda `Entity`, usa `Money` y `Sku`, método de dominio (`Update`), factory method `Create`
  - ✅ Constructores privados — forzando uso de factory methods
  - ✅ **US-31a:** `Product.Stock`, `AssignStock`, `RemoveStock` migrados a `Inventory` (ver US-31a)
  - ✅ Tests unitarios en `tests/DomainTests/Entities/`:
    - `CategoryTests.cs` — 6 tests (creación válida, validaciones nombre, trim)
    - `ProductTests.cs` — 12 tests (creación válida, validaciones precio, método dominio `Update`; métodos de stock migrados a Inventory en US-31a)

### US-12 · Entidades de inventario ✅ **DONE**
- **Como** desarrollador
- **Quiero** `Inventario` y `MovimientoInventario`
- **Para** modelar el control de stock
- **Prioridad:** M · **Estimación:** 5 · **Release:** R1
- **Estado actual:**
  - ✅ `InventoryMovementType` enum (`src/Domain/Enums/InventoryMovementType.cs`) — `Entry`, `Exit`, `Adjustment`
  - ✅ `Inventory` (`src/Domain/Entities/Inventory.cs`) — hereda `Entity`, `ProductId`, `Available`, `Reserved`, `Minimum`, factory method `Create`, métodos de dominio:
    - `RegisterEntry(cantidad, motivo, userId)` — valida cantidad > 0, motivo obligatorio
    - `RegisterExit(cantidad, motivo, userId)` — valida stock suficiente, lanza excepción si `Available - cantidad < 0`
    - `RegisterAdjustment(cantidad, motivo, userId)` — permite ajustes positivos/negativos, valida no dejar stock negativo
    - `Reserve(cantidad)` / `ReleaseReservation(cantidad)` — maneja stock reservado
    - `IsBelowMinimum` property — alerta de stock bajo
  - ✅ `InventoryMovement` (`src/Domain/Entities/InventoryMovement.cs`) — hereda `Entity`, `InventoryId`, `ProductId`, `Type`, `Quantity`, `Reason`, `UserId`, `CreatedAt`, factory method `Create` con validaciones
  - ✅ Tests unitarios en `tests/DomainTests/Entities/`:
    - `InventoryTests.cs` — **26 tests** (creación válida/inválida, entrada/salida/ajuste válidos e inválidos, reserva/liberación, stock mínimo)
    - `InventoryMovementTests.cs` — **10 tests** (creación Entry/Exit/Adjustment válidas, cantidad cero, cantidades negativas por tipo, motivo vacío/whitespace, trim de motivo)

### US-13 · Entidades de pedido ✅ **DONE**
- **Como** desarrollador
- **Quiero** `Pedido`, `ItemPedido`, enum `EstadoPedido`
- **Para** modelar el flujo de venta
- **Prioridad:** M · **Estimación:** 8 · **Release:** R1
- **Estado actual:**
  - ✅ `Order` (`src/Domain/Entities/Order.cs`) — hereda `Entity`, `OrderStatus` enum, `AddItem`, `ChangeStatus` validando transiciones, `Cancel` que lanza `OrderCancelledDomainEvent`, `CanBeModified`, calcula `Total`
  - ✅ `OrderItem` (`src/Domain/Entities/OrderItem.cs`) — hereda `Entity`, `Quantity`, `UnitPrice`, `Total`
  - ✅ `OrderStatus` enum (`src/Domain/Enums/OrderStatus.cs`) — `Pending`, `Paid`, `Dispatched`, `Delivered`, `Canceled`
  - ✅ `OrderCancelledDomainEvent` (`src/Domain/Events/OrderEvents.cs`) — evento de dominio con `OrderId` e `Items` para devolución de stock
  - ✅ Tests unitarios en `tests/DomainTests/Entities/OrderTests.cs` — **19 tests** cubriendo:
    - Creación válida
    - Transiciones de estado válidas (Pending→Paid, Pending→Canceled, Paid→Dispatched, Paid→Canceled, Dispatched→Delivered)
    - Transiciones inválidas (Pending→Delivered, Pending→Dispatched, Delivered→Canceled, Canceled→Paid) lanzan `InvalidOperationException`
    - `Cancel()` cambia a Canceled y registra domain event
    - `Cancel()` desde Paid funciona; desde Dispatched lanza excepción
    - `AddItem` lanza excepción si no está Pending
    - `CanBeModified` retorna true solo en Pending
    - Cálculo correcto de `Total`
    - `OrderCancelledDomainEvent` contiene datos correctos (OrderId, Items, Quantity, ProductId)

### US-14 · Entidades de auth y permisos
- **Como** desarrollador
- **Quiero** entidad `Permiso` y `RolePermission`
- **Para** soportar autorización granular
- **Prioridad:** M · **Estimación:** 3 · **Release:** R1
- **Estado:** **No iniciado** (actualmente permisos estáticos en `RolePermissions.cs`).

### US-15 · Configuraciones EF Core ✅ **DONE**
- **Como** desarrollador
- **Quiero** `IEntityTypeConfiguration` para cada entidad
- **Para** mapear el dominio a PostgreSQL con `snake_case`
- **Prioridad:** M · **Estimación:** 5 · **Release:** R1
- **Estado actual:**
  - ✅ `CategoryConfiguration` — mapea Id, Name, Description, relación 1-N con Products (FK `category_id`)
  - ✅ `ProductConfiguration` — mapea Id, Name, Description, Owned Entities: `Sku` (columna `sku`, único), `Money`/`Price` (columna `price`, precision 18,2), FK `category_id`, navegación 1-1 opcional con `Inventory` (FK `product_id` en tabla `inventories`)
  - ✅ `InventoryConfiguration` — tabla `inventories`, snake_case, unique index en `product_id`, FK restrict
  - ✅ `InventoryMovementConfiguration` — tabla `inventory_movements`, snake_case, Type→string (max 20), Reason (max 500), UserId sin FK, índices en `product_id` y `created_at`
  - ✅ `OrderConfiguration` — mapea Id, CustomerId, Date, Status (conversión string), ignora Total (computed), relación 1-N con OrderItems (cascade delete)
  - ✅ `OrderItemConfiguration` — mapea Id, OrderId, ProductId, Quantity, UnitPrice (precision 18,2), ignora Total (computed), índices en OrderId y ProductId
  - ✅ `OrderItem` actualizado con propiedad `OrderId` y constructor privado
  - ✅ Convención `snake_case` global vía `UseSnakeCaseNamingConvention()` en DbContext
  - ✅ `UserConfiguration` — tabla `users`, snake_case, índice único en email

### US-16 · Migración inicial ✅ **DONE**
- **Como** desarrollador
- **Quiero** una migración `InitialCreate`
- **Para** crear el esquema en PostgreSQL
- **Prioridad:** M · **Estimación:** 2 · **Release:** R1
- **Bloqueada por:** US-15 completado.
- **Estado actual:** Migración `20261122150732_InitialCreate` generada exitosamente.
  - Tablas: `categories`, `products`, `orders`, `order_items`, `users` (US-17), `inventories`, `inventory_movements` (US-31a) (schema `public`, snake_case)
  - Columnas Owned Entities: `products.sku` (unique), `products.price` (numeric(18,2)), `order_items.unit_price` (numeric(18,2))
  - FKs: `products.category_id` (Restrict), `order_items.order_id` (Cascade), `order_items.product_id` (No Action)
  - Índices: `ix_products_sku` (unique), `ix_products_category_id`, `ix_order_items_order_id`, `ix_order_items_product_id`, `ix_inventories_product_id` (unique), `ix_inventory_movements_product_id`, `ix_inventory_movements_created_at`
  - Migraciones adicionales: `AddUserEntity` (US-17), `AddInventoryTables` (US-31a). Total 3 migraciones aplicadas al cierre de US-XX.

### US-17 · Seeder de roles, permisos y admin ✅ **DONE**
- **Como** desarrollador
- **Quiero** un seeder idempotente
- **Para** garantizar datos base al iniciar
- **Prioridad:** M · **Estimación:** 3 · **Release:** R1
- **Estado actual:**
  - ✅ `User` entity en `src/Domain/Entities/User.cs` con factory method `Create`, hash de contraseña PBKDF2
  - ✅ `UserConfiguration` en `src/Infrastructure/Data/Configurations/UserConfiguration.cs` con índice único en email
  - ✅ Migración `20261122151846_AddUserEntity` crea tabla `users` con columnas snake_case
  - ✅ `DataSeeder` en `src/Infrastructure/Data/DataSeeder.cs`:
    - Idempotente: verifica existencia antes de crear
    - Crea usuario `admin@mipyme.cu` con rol `Administrador` y contraseña `Admin123!`
    - Log de advertencia para cambiar contraseña en producción
  - ✅ Integrado en `Program.cs` para ejecutarse automáticamente en Development
  - ✅ Registrado en DI container como Transient

---

## E2 · Catálogo de Productos y Categorías (R1)

### US-20 · CRUD de Categorías (Minimal API) ✅ **DONE**
- **Como** Administrador
- **Quiero** CRUD de categorías vía `IEndpoint`
- **Para** organizar el catálogo
- **Prioridad:** M · **Estimación:** 5 · **Release:** R1
- **Estado actual:**
  - ✅ `Category.Update(name, description)` method added to `src/Domain/Entities/Category.cs`
  - ✅ `UpdateCategoryCommand` + `UpdateCategoryCommandHandler` + `UpdateCategoryCommandValidator` in `src/Application/Features/Categories/Commands/UpdateCategoryCommand.cs`
  - ✅ `DeleteCategoryCommand` + `DeleteCategoryCommandHandler` in `src/Application/Features/Categories/Commands/DeleteCategoryCommand.cs` — prevents deletion if category has products (409 Conflict)
  - ✅ `GetCategoriesQuery` + `GetCategoriesQueryHandler` in `src/Application/Features/Categories/Queries/CategoryQueries.cs`
  - ✅ `GetCategoryByIdQuery` + `GetCategoryByIdQueryHandler` in `src/Application/Features/Categories/Queries/CategoryQueries.cs`
  - ✅ `CategoryErrors` in `src/Application/Features/Categories/Errors/CategoryErrors.cs` (NotFound, Conflict)
  - ✅ `CategoryDto` updated to include `Description` property in `src/Application/Common/DTOs/CategoryDto.cs`
- ✅ `Update.cs` endpoint — `PUT categories/{id}` with `categories:write` authorization, XML comments, ProducesResponseType (200, 400, 401, 403, 404)
- ✅ `Delete.cs` endpoint — `DELETE categories/{id}` with `categories:write` authorization, XML comments, ProducesResponseType (204, 401, 403, 404, 409)
- ✅ `GetAll.cs` endpoint — `GET categories` with public access, XML comments, ProducesResponseType (200, 401, 403)
- ✅ `GetById.cs` endpoint — `GET categories/{id}` with public access, XML comments, ProducesResponseType (200, 401, 403, 404)
- ✅ All endpoints registered via `IEndpoint` interface, auto-discovered by `AddEndpoints()`

### US-21 · CRUD de Productos (Minimal API) ✅ **DONE**
- **Como** Vendedor
- **Quiero** CRUD de productos vía `IEndpoint`
- **Para** gestionar el catálogo
- **Prioridad:** M · **Estimación:** 8 · **Release:** R1
- **Estado actual:**
  - ✅ `CreateProductCommand` + `CreateProductCommandHandler` + `CreateProductCommandValidator`
  - ✅ `UpdateProductCommand` + `UpdateProductCommandHandler` + `UpdateProductCommandValidator` (decimal Price, sin SKU)
  - ✅ `DeleteProductCommand` + `DeleteProductCommandHandler` (409 si tiene OrderItems)
  - ✅ `GetProductByIdQuery` + `GetProductByIdQueryHandler`
  - ✅ `GetProductsQuery` paginado (Page=1, PageSize=20 max 100 → PagedResult<ProductDto>)
  - ✅ `UpdateStockCommand` + `UpdateStockCommandHandler` + `UpdateStockCommandValidator`
- ✅ `Products/Create.cs` → `products:write`
- ✅ `Products/Update.cs` (nuevo) → `PUT /products/{id}`, `products:write`
- ✅ `Products/Delete.cs` (nuevo) → `DELETE /products/{id}`, `products:write`
- ✅ `Products/GetById.cs` (nuevo) → `GET /products/{id}`, `AllowAnonymous`
- ✅ `Products/Get.cs` → `AllowAnonymous` + paginación (page, pageSize)
- ✅ `Products/UpdateStock.cs` → `inventory:write` + TODO para US-31a
  - ✅ `PagedResult<T>` DTO en `src/Application/Common/DTOs/PagedResult.cs`
  - ✅ `ProductErrors.HasOrders` (código "Product.HasOrders")
  - ✅ `Product.Update()` sin parámetro SKU (SKU inmutable)
  - ✅ `InternalsVisibleTo` para `ApplicationTests` en `Application.csproj`
  - ✅ Documentado en Swagger (auto-generado)
- **Tests:**
  - ✅ `UpdateProductCommandHandlerTests` (3 casos: éxito, producto no encontrado, categoría no encontrada)
  - ✅ `DeleteProductCommandHandlerTests` (3 casos: éxito sin órdenes, producto no encontrado, con órdenes→409)
  - ✅ `GetProductByIdQueryHandlerTests` (2 casos: éxito, no encontrado)
  - ✅ `GetProductsQueryHandlerTests` (2 casos: vacío, paginado)
  - ✅ `ProductTests.cs` actualizado (SKU removido de Update, aserción de SKU inmutable)
- **Build:** 0 warnings, 0 errors

### US-22 · Búsqueda y paginación de productos
- **Como** cliente
- **Quiero** filtrar productos
- **Para** encontrar lo que necesito
- **Prioridad:** S · **Estimación:** 5 · **Release:** R1
- **Criterios:** `?page=&pageSize=&search=&categoriaId=&minPrecio=&maxPrecio=`; respuesta paginada; solo activos en público.
- **Estado:** `GetProductsQuery` existe con parámetros básicos; handler y paginación **pendientes**.

---

## E3 · Gestión de Inventario (R1)

### US-30 · Consultar stock por producto ✅ **DONE**
- **Como** Almacenero
- **Quiero** `GET /api/v1/inventory/{productId}` con disponible/reservado/mínimo/alerta
- **Para** tomar decisiones de reposición
- **Prioridad:** M · **Estimación:** 3 · **Release:** R1
- **Estado actual:**
  - ✅ `Inventory.Available`, `Reserved`, `Minimum`, `IsBelowMinimum` (property) existen
  - ✅ Tabla `inventories` con datos migrados desde `products.stock`
  - ✅ `InventoryDto` + `GetInventoryByProductIdQuery` + handler + endpoint `GET /api/v1/inventory/{productId}` + tests
  - ✅ Path confirmado: `/api/v1/inventory/{productId}` (singular, consistente con `inventory:read`)
- **Tests:**
  - ✅ `Handle_ExistingInventory_ReturnsDto`
  - ✅ `Handle_ExistingInventoryBelowMinimum_ReturnsIsBelowMinimumTrue`
  - ✅ `Handle_NonExistingInventory_ReturnsNotFound`
  - ✅ `Handle_ProductExistsButNoInventory_ReturnsNotFound`
- **E2E:** Escenarios A–F verificados contra HTTP real + psql

### US-31 · Registrar movimiento de inventario ✅ **DONE**
- **Como** Almacenero
- **Quiero** registrar entradas, salidas y ajustes
- **Para** mantener stock actualizado
- **Prioridad:** M · **Estimación:** 5 · **Release:** R1
- **Criterios:** `POST /api/v1/inventory/movements`; valida no dejar stock negativo; audita usuario y motivo.
- **Estado actual:**
  - ✅ `CreateInventoryMovementCommand` + handler con `switch` por tipo (reutiliza `RegisterEntry/Exit/Adjustment`)
  - ✅ `CreateInventoryMovementResponse` (`Quantity` signed para Adjustment)
  - ✅ `CreateInventoryMovementCommandValidator` (tipo case-insensitive, rechaza numéricos como `1` desde US-31b, cantidad estricta por tipo)
  - ✅ `InventoryErrors`: `NotFound`, `ProductNotFound`, `InsufficientStock`, `InvalidQuantity`, `InvalidMovementType`
  - ✅ Endpoint `POST /api/v1/inventory/movements` con `inventory:write`; 201 con `Location: /api/v1/inventory/movements/{id}` (fix US-32)
  - ✅ Auditoría de usuario vía `IUserContext` (sub del JWT); motivo persistido en `InventoryMovement.Reason`
  - ✅ 10 tests handler
- **E2E:** Escenarios A–M verificados contra HTTP real + psql (producto nuevo stock 0 → 19; 5 movimientos; `user_id` = sub del almacenero)

### US-31b · Fix validator consistency for movement type ✅ **DONE**
- **Prioridad:** S · **Estimación:** 1 · **Release:** R1 (hotfix)
- **Contexto:** `POST /api/v1/inventory/movements` aceptaba `type=1` (mapeado a `Entry`); `GET /api/v1/inventory/movements?type=1` lo rechazaba con 400. `Enum.IsDefined` solo **no** basta: `Enum.TryParse("1")` devuelve `Entry` y `Enum.IsDefined(Entry)` es `true`.
- **Fix:** parser compartido `InventoryMovementTypeParser` (nombre exacto + `Enum.IsDefined`), usado por el validator, el handler y el query GET.
- **Criterios:**
  - POST con `type=1` → `400` `Inventory.InvalidMovementType`
  - Test unitario que verifica el rechazo
  - `GetInventoryMovementsQueryHandler` sigue rechazando numéricos
- **Estado actual:**
  - ✅ `InventoryMovementTypeParser` (trim + `Enum.TryParse` + `Enum.IsDefined` + comparación exacta con el nombre)
  - ✅ `CreateInventoryMovementCommandValidator`, `CreateInventoryMovementCommandHandler` y `GetInventoryMovementsQueryHandler` usan el parser
  - ✅ `CreateInventoryMovementCommandValidatorTests`: 3 casos válidos + 5 inválidos (`1`, `2`, `3`, `Entry,Exit`, `Invalid`)
  - ✅ Tests: **147** (88 Domain + 59 Application)

### US-31a · Migrar UpdateStockCommand a modelo Inventory ✅ **DONE**
- **Como** dev
- **Quiero** que `UpdateStockCommand` use `Inventory` + `InventoryMovement` con auditoría
- **Para** eliminar dualidad `Product.Stock` ↔ `Inventory.Available`
- **Prioridad:** M · **Estimación:** 8 · **Release:** R1
- **Estado actual:**
  - ✅ `Product.Stock`, `AssignStock`, `RemoveStock` eliminados de Domain
  - ✅ Navegación 1-1 `Product.Inventory` añadida
  - ✅ `InventoryConfiguration` (tabla `inventories`, unique FK `product_id`)
  - ✅ `InventoryMovementConfiguration` (tabla `inventory_movements`, Type→string, UserId sin FK)
  - ✅ `ApplicationDbContext` con `DbSet<Inventory>` y `DbSet<InventoryMovement>`
  - ✅ Migración `AddInventoryTables` con data migration SQL:
    ```sql
    INSERT INTO inventories (...) SELECT gen_random_uuid(), id, stock, 0, 0, NOW(), NOW() FROM products;
    ```
    antes de `DROP COLUMN products.stock`
  - ✅ `UpdateStockCommandHandler` crea `InventoryMovement` manualmente (Entry/Exit) junto a `RegisterEntry`/`RegisterExit`
  - ✅ `CreateProductCommandHandler` crea `Inventory` con `available: 0`, `minimum: 0`
  - ✅ `ProductDto.Stock` ahora proyección desde `Inventory.Available`
  - ✅ `ProductUpdatedStockDomainEvent` eliminado (sin consumidores)
  - ✅ 22 referencias a `Product.Stock` eliminadas en `ProductTests.cs` y `DomainSmokeTests.cs`
  - ✅ 10 escenarios E2E verificados (HTTP + psql)
- **Tests:** 117 passing (88 Domain + 29 Application) al cierre de US-31a; **actualizado a 121** (88 Domain + 33 Application) tras US-30
- **Bloqueante que desbloqueó:** US-30, US-31, US-32

### US-32 · Historial de movimientos ✅ **DONE**
- **Como** Administrador/Almacenero
- **Quiero** `GET /api/v1/inventory/movements` con filtros y `GET /api/v1/inventory/movements/{id}`
- **Para** auditar el historial de movimientos de inventario
- **Prioridad:** S · **Estimación:** 5 (3 historial + 2 get-by-id + Location) · **Release:** R1
- **Estado actual:**
  - ✅ `InventoryMovementDto` (`Id`, `ProductId`, `ProductName`, `Type`, `Quantity`, `Reason`, `UserId`, `CreatedAt`)
  - ✅ `GetInventoryMovementsQuery` + handler con filtros `productId`, `type` (case-insensitive, rechaza numéricos como `1`), `from`, `to`; paginación (`page`, `pageSize` máx 100); orden `created_at DESC, id DESC`; JOIN a `products` para `productName`
  - ✅ `GetInventoryMovementByIdQuery` + handler con 404 `Inventory.MovementNotFound`
  - ✅ `InventoryErrors`: `MovementNotFound`, `InvalidDateRange`
  - ✅ Endpoints `GET /api/v1/inventory/movements` y `GET /api/v1/inventory/movements/{id}` con `inventory:read`
  - ✅ `POST /api/v1/inventory/movements` devuelve `Location: /api/v1/inventory/movements/{id}` (TODO US-32 eliminado)
  - ✅ 8 tests nuevos (6 listado + 2 by-id)
- **Tests:** 139 passing (88 Domain + 51 Application)
- **E2E:** Escenarios A–M verificados contra HTTP real; sin conflicto de rutas con `GET /api/v1/inventory/{productId:guid}`

### US-32a · Considerar LEFT JOIN en movements list
- **Como** dev
- **Quiero** evaluar LEFT JOIN para `ProductName` en el historial
- **Para** no perder movimientos si un producto es eliminado
- **Prioridad:** C · **Release:** R2
- **Contexto:** `GetInventoryMovementsQuery` usa INNER JOIN a `products`. Si un producto es eliminado (soft-delete o hard-delete), sus movimientos desaparecen del historial.
- **Criterios:** LEFT JOIN con `ProductName?` nullable en `InventoryMovementDto` o `"[deleted]"`.

---

## E4 · Autenticación y Permisos Completos (R2)

### US-40 · Login JWT ✅ **DONE**
- **Como** usuario
- **Quiero** login con email/password
- **Para** obtener JWT
- **Prioridad:** M · **Estimación:** 3 · **Release:** R2
- **Criterios:** `POST /api/v1/auth/login`; 401 genérico si falla; JWT con `sub`, `email`, `permisos`.
- **Implementado:**
  - `POST /api/v1/auth/login` → `{ accessToken, expiresIn, tokenType: "Bearer" }` (`expiresIn` en segundos).
  - Email normalizado (trim + minúsculas); `IsActive=false` y credenciales inválidas devuelven el mismo 401 `Auth.InvalidCredentials` (sin filtrar si el email existe).
  - JWT con `sub`, `email`, `ClaimTypes.Role` (URI exacta `http://schemas.microsoft.com/ws/2008/06/identity/claims/role`), `jti` e `iat`; los permisos se derivan del rol vía `PermissionProvider`.
  - `ErrorType.Unauthorized`/`Forbidden` + `Error.Unauthorized/Forbidden`; `CustomResults` mapea 401/403.
  - `ITokenProvider.Create` devuelve `AccessTokenResult(Token, ExpiresAt)`.
  - `POST /api/v1/users/login` queda deprecado con **410 Gone** (se elimina en US-40a).
  - Comentario Camino B en `PermissionProvider` (roles desde `ClaimTypes.Role`; Identity solo si se adopta en el futuro).
  - Camino B confirmado: se mantienen `User`, `IPasswordHasher` PBKDF2 y `ITokenProvider` custom.
- **Tests:** 5 handler + 2 `PasswordHasher` + 3 `TokenProvider` + 2 integración (`WebApplicationFactory` + EF InMemory) = **12 nuevos**.
- **E2E:** Escenarios A–I contra HTTP real + psql, 0 fallos. D detectó que `POST /api/v1/products` devolvía **200**; corregido después en **US-40b**.

### US-40b · 201 + Location on products/categories create ✅ **DONE**
- **Release:** R2a · **Estimación:** 2
- **Criterios cumplidos:**
  - `POST /api/v1/products` → **201 Created** + `Location: /api/v1/products/{id}` + body `"id"`.
  - `POST /api/v1/categories` → **201 Created** + `Location: /api/v1/categories/{id}` + body `"id"`.
  - `.Produces<Guid>(201)` y `.ProducesProblem(400/401/403)` en ambos.
  - 4 tests de integración: 201 + Location + round-trip y 403 para rol Cliente.
- **E2E:** A–I, 0 fallos (Location exacto y navegable en A/B y C/D).
- **Nota:** validación de `categoryId` (404) → US-40g; SKU único (409) → US-40h.

### US-40g · Validate categoryId in CreateProductCommand ✅ **DONE**
- **Release:** R2a · **Estimación:** 1
- **Criterios cumplidos:**
  - `CreateProductCommandHandler` valida `Categories.AnyAsync` **antes** de `Product.Create` (fail fast).
  - Categoría inexistente → **404 `Categories.NotFound`** (mismo código que `UpdateProductCommand`).
  - `.ProducesProblem(404)` en `POST /api/v1/products` (solo para `categoryId` inexistente).
  - Test handler: `Handle_MissingCategory_ReturnsNotFound_NoProductCreated` (asserts `Products.Count == 0` y `Inventories.Count == 0`).
  - **E2E I:** 500 → **404**.

### US-40h · Validate SKU uniqueness in CreateProductCommand ✅ **DONE**
- **Prioridad:** S · **Estimación:** 1 · **Release:** R2a
- **Contexto:** `Product.Sku` es único en DB (`ix_products_sku`). `ProductErrors.SkuAlreadyExists` **no existe** (verificado). POST con SKU existente → 500 por unique violation.
- **Criterios cumplidos:**
  - ✅ Crear `ProductErrors.SkuAlreadyExists` (`Error.Conflict`, 409) — factory method en inglés con `string sku`.
  - ✅ `CreateProductCommandHandler` valida `Products.AnyAsync(p => p.Sku.Value == command.Sku)` tras `categoryId` check.
  - ✅ `.ProducesProblem(409)` en `Products/Create.cs` para OpenAPI/Swagger.
  - ✅ Test handler: `Handle_DuplicateSku_ReturnsConflict_NoProductOrInventoryCreated` con paridad antes/después.
  - ✅ E2E: `CreateProduct_DuplicateSku_Returns409`, `CreateProduct_EmptySku_Returns400`, Swagger verifica 409.
  - ✅ Commit atómico: `feat(US-40h)` + `test(US-40h)`.
  - **Backlog:** US-40j (Sku non-nullable), US-40k (ProductErrors English normalization).

### US-40i · Validate category name uniqueness (evaluar)
- **Prioridad:** C · **Release:** R3
- **Contexto:** verificar si `categories.name` tiene unique index. Si sí, mismo patrón que US-40h.

### US-40j · Make Sku non-nullable in CreateProductCommand
- **Prioridad:** S · **Estimación:** 1 · **Release:** R2a
- **Contexto:** `CreateProductCommand.Sku` es `string?` pero el validator exige `NotEmpty()`. El constructor de `Sku` VO lanza si es null/empty. Cambiar a `string` (non-nullable) elimina el `!` en el handler y alinea comando/validación/VO.
- **Criterios:**
  - `CreateProductCommand.Sku` → `string` (non-nullable).
  - `CreateProductCommandValidator`: `RuleFor(x => x.Sku).NotEmpty()` se mantiene.
  - Handler: `new Sku(command.Sku)` sin null-forgiving.
  - Tests actualizados.
- **Bloqueante:** Ninguno, refactor interno.

### US-40k · Normalize ProductErrors messages to English
- **Prioridad:** C · **Estimación:** 2 · **Release:** R3
- **Contexto:** `ProductErrors` mezcla inglés (`Products.NotFound`) y español (`Product.HasOrders`, `Product.InvalidQuantity`, `Product.InsufficientStock`, `Product.InventoryNotFound`). Nuevo `Product.SkuAlreadyExists` está en inglés (consistente con US-40, US-40g, US-40h).
- **Fix:** unificar todos los `detail` a inglés. Códigos de error **sin cambio** (breaking).
- **Criterios:**
  - `Product.HasOrders` → "The product with Id = '{productId}' has associated orders and cannot be deleted."
  - `Product.InvalidQuantity` → "Quantity cannot be zero."
  - `Product.InsufficientStock` → "Insufficient stock. Available: {available}, Requested: {requested}."
  - `Product.InventoryNotFound` → "The product with Id = '{productId}' has no associated inventory."
  - Tests que assertean sobre `detail` actualizados.
- **Riesgo:** Bajo (solo mensajes, códigos estables).
- **Prioridad:** C · **Release:** R3
- **Contexto:** verificar si `categories.name` tiene unique index. Si sí, mismo patrón que US-40h.

### US-40a · Eliminar endpoint dev-login al implementar login real
- **Como** desarrollador
- **Quiero** borrar el endpoint temporal `POST /api/v1/auth/dev-login`
- **Para** que no exista código de prueba en producción
- **Prioridad:** M · **Estimación:** 1 · **Release:** R2
- **Criterios de aceptación:**
  - Borrar `src/Presentation.Api/Endpoints/Auth/DevAuthEndpoints.cs`.
  - Borrar `src/Presentation.Api/Endpoints/Users/LoginDeprecated.cs` (410 temporal de `/api/v1/users/login`).
  - Verificar que no queda referencia al endpoint en el código.
  - Mover tests de permisos a usar `/api/v1/auth/login` real.

### US-41 · Registro de clientes
- **Como** cliente nuevo
- **Quiero** registrarme
- **Para** comprar
- **Prioridad:** M · **Estimación:** 3 · **Release:** R2
- **Criterios:** valida email único y password fuerte; asigna rol `Cliente`.

### US-42 · Refresh token con rotación
- **Como** cliente autenticado
- **Quiero** renovar mi token
- **Para** mantener sesión
- **Prioridad:** S · **Estimación:** 3 · **Release:** R2

### US-43 · CRUD de usuarios
- **Como** Administrador
- **Quiero** gestionar usuarios
- **Para** controlar accesos
- **Prioridad:** S · **Estimación:** 5 · **Release:** R2
- **Criterios:** deshabilitar (no borrar) usuarios con pedidos; cambio de rol auditado.

### US-44 · CRUD de permisos y asignación a roles
- **Como** Administrador
- **Quiero** gestionar permisos y asignarlos a roles
- **Para** tener autorización granular
- **Prioridad:** S · **Estimación:** 5 · **Release:** R2

---

### 📋 Permisos diferidos (planificados para R2/R3/R4)

Los siguientes permisos están definidos en `Permissions.cs` pero **no asignados a ningún rol** porque sus módulos aún no existen. Se activarán cuando se implementen las US correspondientes.

| Permiso | Descripción | US que lo introduce | Release | Módulo |
|---------|-------------|---------------------|---------|--------|
| `permissions:read`, `permissions:write` | Gestión de permisos y asignación a roles | **US-44** | R2 | Auth/Permisos |
| `payments:read`, `payments:write` | Integración con pasarelas de pago (EnZona, Transfermóvil, TropiPay) | **US-60, US-61, US-64** | R3 | Pagos |
| `reports:read` | Reportes de ventas, stock, productos top | **US-90, US-91, US-92** | R4 | Reportes |

> **Nota:** Al implementar esas US, añadir las constantes a `Permissions.cs` (ya presentes) y actualizar el mapeo de roles en `RolePermissions.cs` según la matriz de autorización de cada módulo.

---

## E5 · Carrito y Pedidos (R3)

### US-50 · Carrito persistido
- **Como** Cliente
- **Quiero** gestionar un carrito
- **Para** preparar mi compra
- **Prioridad:** M · **Estimación:** 5 · **Release:** R3
- **Criterios:** no permite agregar más cantidad que el stock disponible.

### US-51 · Crear pedido desde el carrito
- **Como** Cliente
- **Quiero** confirmar el carrito
- **Para** iniciar el pago
- **Prioridad:** M · **Estimación:** 8 · **Release:** R3
- **Criterios:** congela precio; reserva stock; estado `Pendiente`.

### US-52 · Transiciones de estado del pedido
- **Como** Vendedor/Administrador
- **Quiero** cambiar estado
- **Para** reflejar avance
- **Prioridad:** M · **Estimación:** 5 · **Release:** R3
- **Criterios:** transiciones válidas; inválidas → 400.

### US-53 · Descuento transaccional al pasar a Pagado
- **Como** sistema
- **Quiero** descontar stock transaccionalmente
- **Para** evitar sobreventas
- **Prioridad:** M · **Estimación:** 8 · **Release:** R3
- **Criterios:** transacción de BD; test de concurrencia con 2 pedidos simultáneos del mismo producto.

### US-54 · Cancelar pedido y devolver stock
- **Como** Cliente/Administrador
- **Quiero** cancelar
- **Para** recuperar stock
- **Prioridad:** M · **Estimación:** 3 · **Release:** R3

### US-55 · Ver mis pedidos
- **Como** Cliente
- **Quiero** ver historial
- **Para** seguimiento
- **Prioridad:** M · **Estimación:** 3 · **Release:** R3

---

## E6 · Pagos con Pasarelas Cubanas (R3)

### US-60 · `IPasarelaPagoService` en Application
- **Como** desarrollador
- **Quiero** una abstracción de pasarelas
- **Para** intercambiarlas sin tocar el núcleo
- **Prioridad:** M · **Estimación:** 3 · **Release:** R3

### US-61 · Integración con EnZona
- **Como** Cliente
- **Quiero** pagar con EnZona
- **Para** completar la compra
- **Prioridad:** M · **Estimación:** 8 · **Release:** R3

### US-62 · Webhook de confirmación
- **Como** sistema
- **Quiero** recibir confirmación asíncrona
- **Para** actualizar el pedido
- **Prioridad:** M · **Estimación:** 5 · **Release:** R3
- **Criterios:** valida firma; **idempotente**; si exitoso → pedido `Pagado` + descuento stock.

### US-63 · Resiliencia con Polly
- **Como** sistema
- **Quiero** reintentos en pasarelas
- **Para** tolerar red intermitente
- **Prioridad:** M · **Estimación:** 3 · **Release:** R3

### US-64 · Transfermóvil y TropiPay
- **Como** Cliente
- **Quiero** más opciones de pago
- **Para** elegir la disponible
- **Prioridad:** S · **Estimación:** 13 · **Release:** R3

---

## E7 · Frontend Blazor (R3)

### US-70 · Login Blazor + guard de rutas
- **Como** Administrador
- **Quiero** iniciar sesión en el panel
- **Para** acceder a funciones administrativas
- **Prioridad:** S · **Estimación:** 5 · **Release:** R3
- **Criterios:** JWT en storage; guard por permisos.

### US-71 · CRUD de productos en Blazor
- **Como** Vendedor
- **Quiero** gestionar productos desde la UI
- **Para** no depender de Swagger
- **Prioridad:** S · **Estimación:** 8 · **Release:** R3

### US-72 · Movimientos de inventario en Blazor
- **Como** Almacenero
- **Quiero** registrar movimientos desde la UI
- **Para** operar sin API manual
- **Prioridad:** S · **Estimación:** 5 · **Release:** R3

### US-73 · Listado de pedidos con filtros
- **Como** Vendedor
- **Quiero** ver pedidos y su estado
- **Para** gestionarlos
- **Prioridad:** S · **Estimación:** 5 · **Release:** R3

---

## E8 · API Pública, Swagger y Versionado (transversal)

### US-80 · Swagger completo con `Authorize` funcional
- **Prioridad:** M · **Estimación:** 5 · **Release:** R1
- **Criterios:** XML comments, `ProducesResponseType` en todos los endpoints, botón Authorize probado.

### US-81 · Versionado `/api/v1/`
- **Prioridad:** M · **Estimación:** 3 · **Release:** R1
- **Estado:** US-81a cerrada (prefijo unificado). `Asp.Versioning.Mvc` (versión real por header/segmento) queda pendiente.
- **Criterios:** `Asp.Versioning.Mvc` configurado.

### US-81a · Unificar prefijo `/api/v1` en endpoints ✅ **DONE**
- **Prioridad:** S · **Estimación:** 2 · **Release:** R1 (housekeeping)
- **Contexto:** inventory y auth usan `/api/v1/*`; categories, products y users usaban `/categories`, `/products` y `/users/*` sin prefijo.
- **Fix:**
  - Categories → `/api/v1/categories`
  - Products → `/api/v1/products`
  - Users → `/api/v1/users/*`
- **Criterios:**
  - Todos los endpoints de negocio bajo `/api/v1/`
  - Swagger refleja `/api/v1/`
  - `health` y `swagger` quedan fuera (infraestructura)
- **Verificación:** Swagger con 13 paths, todos los de negocio bajo `/api/v1/`; rutas viejas `/categories`, `/products`, `/users/{id}` → 404; nuevas → 200/401.
- **Breaking change:** SÍ (pre-producción).

### US-82 · Middleware `ProblemDetails` global
- **Prioridad:** M · **Estimación:** 3 · **Release:** R1
- **Criterios:** excepciones de dominio → 400/409; `ValidationException` → 400 con `errors` por campo.

### US-83 · Rate limiting
- **Prioridad:** S · **Estimación:** 3 · **Release:** R4

---

## E9 · Reportes y Notificaciones (R4)

### US-90 · Reporte de ventas por rango de fechas
- **Prioridad:** S · **Estimación:** 5 · **Release:** R4

### US-91 · Reporte de productos más vendidos
- **Prioridad:** S · **Estimación:** 3 · **Release:** R4

### US-92 · Reporte de stock bajo
- **Prioridad:** S · **Estimación:** 2 · **Release:** R4

### US-93 · Email de confirmación de pedido
- **Prioridad:** S · **Estimación:** 3 · **Release:** R4

### US-94 · Email de alerta de stock bajo
- **Prioridad:** C · **Estimación:** 3 · **Release:** R4

---

## E10 · Calidad, CI/CD y Despliegue (R4)

### US-100 · Tests unitarios de Domain
- **Prioridad:** M · **Estimación:** 8 · **Release:** R4
- **Criterios:** cobertura ≥ 70%.

### US-101 · Tests unitarios de Application
- **Prioridad:** M · **Estimación:** 8 · **Release:** R4

### US-102 · Tests de integración (WebApplicationFactory + Testcontainers)
- **Prioridad:** S · **Estimación:** 8 · **Release:** R4

### US-103 · Dockerización (Dockerfile + docker-compose)
- **Prioridad:** S · **Estimación:** 5 · **Release:** R4

### US-104 · Serilog + Seq + correlation-id
- **Estado:** ✅ ya implementado
- **Prioridad:** M · **Release:** R0 (hecho)

### US-105 · Hardening final (vulnerabilidades, HSTS, CORS)
- **Prioridad:** M · **Estimación:** 3 · **Release:** R4

---

## 📊 Resumen por Release

| Release | Épicas incluidas | Nº US | Story Points (aprox.) | Foco |
|---------|------------------|-------|-----------------------|------|
| **R0** | E0 | 6 | ~17 | Hardening + CI + tests base + permisos funcionales |
| **R1** | E1, E2, E3, E8 | 16 | ~60 | Dominio + CRUD + Inventario + Swagger |
| **R2** | E4 | 6 | ~24 | Auth completa + permisos |
| **R3** | E5, E6, E7 | 15 | ~90 | Pedidos + Pagos + Frontend |
| **R4** | E9, E10 | 16 | ~55 | Reportes + Calidad + Ops |
| **TOTAL** | 11 épicas | **57** | **~243** | |

---

## 🎯 Sprint 0 (arranque — sugerido)

Objetivo: **cerrar la deuda técnica bloqueante antes de tocar el dominio**.

| Orden | Historia | Estimación |
|-------|----------|------------|
| 1 | **US-00** · JWT secret a User Secrets | 1 |
| 2 | **US-01** · `PermissionProvider` funcional | 5 |
| 3 | **US-02** · Handler de autorización completo | 3 |
| 4 | **US-03** · Proyectos de tests en la solución | 3 |
| 5 | **US-04** · CI mínimo con GitHub Actions | 2 |
| 6 | **US-XX** · Refactor: English permission strings + endpoints use constants | 3 |
| **Total Sprint 0** | | **17** |

**Al terminar Sprint 0:** el proyecto tiene auth seguro, tests base y CI verde. Puede empezar R1 con el modelado del dominio sin deuda técnica arrastrada.

## ✅ Deuda técnica cerrada

Todas las deudas críticas de R0 están resueltas:
- US-00: JWT secret + DB password en User Secrets, historial purgado
- US-01, US-02: Autorización por permisos funcional (401/403 correctos)
- US-03, US-04: 121 tests + CI verde
- US-XX: Permisos en inglés, `Categories/Create` bugfix de seguridad
