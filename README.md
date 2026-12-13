# mipyme

MiPyME Cuba â€” Plataforma de comercio electrÃ³nico para MiPyMES cubanas.

Stack: .NET 8 Â· Clean Architecture Â· ASP.NET Core Minimal APIs Â· EF Core 8 Â· PostgreSQL Â· Blazor WASM.

## ConfiguraciÃ³n inicial

### 1. Base de datos

La soluciÃ³n usa PostgreSQL. La cadena de conexiÃ³n **no estÃ¡ versionada** en el repositorio (estÃ¡ en User Secrets). Debes configurarla en cada entorno:

#### Desarrollo (User Secrets)

```bash
dotnet user-secrets set "ConnectionStrings:Database" "Host=localhost;Port=5432;Database=mipyme;Username=postgres;Password=<TU_CONTRASEÃ‘A>;" --project src/Presentation.Api/Presentation.Api.csproj
```

#### ProducciÃ³n (variable de entorno)

```bash
export ConnectionStrings__Database="Host=<host>;Port=5432;Database=mipyme;Username=postgres;Password=<TU_CONTRASEÃ‘A>;"
```

> âš ï¸ **Advertencia de seguridad:** La contraseÃ±a anterior (`***REMOVED-DB-PASSWORD-OLD***`) estuvo expuesta en el historial de git pÃºblico. Debe considerarse **comprometida e invÃ¡lida**. RÃ³tala inmediatamente en todos los entornos donde se haya desplegado.
>
> ðŸ—‘ï¸ **Purga del historial de git:** El secreto fue purgado del historial de git el 2026-11-21 mediante git filter-repo. Consulta la secciÃ³n "Purga del historial" mÃ¡s abajo.

### 2. GestiÃ³n de secretos (US-00)

El secreto JWT **no estÃ¡ versionado** en el repositorio. Debes configurarlo en cada entorno:

#### Desarrollo (User Secrets)

Desde la raÃ­z del repositorio, ejecuta:

```bash
dotnet user-secrets init --project src/Presentation.Api/Presentation.Api.csproj
dotnet user-secrets set "Jwt:Secret" "<VALOR_GENERADO>" --project src/Presentation.Api/Presentation.Api.csproj
```

Genera un valor criptogrÃ¡ficamente fuerte, por ejemplo:

```bash
# PowerShell
[Convert]::ToBase64String((1..64 | ForEach-Object { Get-Random -Maximum 256 }))

# Linux/macOS
openssl rand -base64 64
```

#### ProducciÃ³n (variables de entorno)

Define la variable de entorno:

```bash
export Jwt__Secret="<VALOR_DE_PRODUCCION>"
```

El separador `__` es el soporte nativo de `IConfiguration` en .NET 8 para claves jerÃ¡rquicas (`Jwt:Secret` â†’ `Jwt__Secret`).

> âš ï¸ **Advertencia de seguridad:** El valor anterior del secreto JWT (`***REMOVED-JWT-SECRET***`) estuvo expuesto en el historial de git. Debe considerarse **comprometido e invÃ¡lido**. Rótalo inmediatamente en todos los entornos donde se haya desplegado.

> ðŸ—‘ï¸ **Purga del historial de git:** El secreto fue purgado del historial de git el 2026-11-21 mediante git filter-repo. Consulta la secciÃ³n "Purga del historial" mÃ¡s abajo.

### 3. Variables de entorno de producciÃ³n

| Variable | DescripciÃ³n | Ejemplo |
|----------|-------------|---------|
| `ConnectionStrings__Database` | Cadena de conexiÃ³n a PostgreSQL | `Host=db;Port=5432;Database=mipyme;...` |
| `Jwt__Secret` | Clave de firma de JWT | valor generado con `openssl rand -base64 64` |
| `ASPNETCORE_ENVIRONMENT` | Entorno de ejecuciÃ³n | `Production` |

## EjecuciÃ³n local

```bash
# Restaurar dependencias
dotnet restore

# Compilar
dotnet build MIPYME.sln

# Ejecutar la API (Development)
dotnet run --project src/Presentation.Api/Presentation.Api.csproj
```

La API expone Swagger en `/swagger` y health checks en `/health`.

### Credenciales de admin (Development)

Usuario seedeado automáticamente en Development:

- **Email**: `admin@mipyme.cu`
- **Password**: `Admin123!`

⚠️ **Cambiar en el primer login** (en producción).

### Si el login del admin falla

Si tienes una **DB local vieja** (pre-US-17), el `password_hash` puede estar
en SHA-256 legacy (64 chars, sin `-`) incompatible con PBKDF2.

El `DataSeeder` lo detecta y re-hashea automáticamente al arrancar (loguea
un warning `Migrated legacy SHA-256 admin hash to PBKDF2`).

Si por alguna razón falla:

```sql
UPDATE users SET password_hash = NULL WHERE email = 'admin@mipyme.cu';
```

Y reiniciar la API. El seeder lo re-hasheará con el formato correcto.

## Ejecutar pruebas

```bash
dotnet test
```

## Ejecutar E2E

Los escenarios E2E se ejecutan contra la base de datos de desarrollo y **acumulan datos** entre corridas. Para verificar conteos literales (por ejemplo, "3 movimientos después de 3 POSTs"), usa una base limpia:

```bash
psql -c "TRUNCATE inventory_movements, inventories, products, categories CASCADE"
```

Los tests unitarios (`dotnet test`) usan EF InMemory y son deterministas.

Las rutas de negocio están versionadas bajo `/api/v1/` (`categories`, `products`, `users`, `inventory`, `auth`). `health` y `swagger` quedan fuera del versionado.

El login real está en `POST /api/v1/auth/login` con `{ "email", "password" }` y responde `{ accessToken, expiresIn, tokenType: "Bearer" }`. El usuario sembrado en desarrollo es `admin@mipyme.cu` / `Admin123!`. `POST /api/v1/users/login` responde **410 Gone** (se elimina en US-40a); `POST /api/v1/auth/dev-login` sigue disponible solo en Development hasta US-40a.

Los `POST` de creación de catálogo devuelven **201 Created + `Location`**: `POST /api/v1/products` → `/api/v1/products/{id}` y `POST /api/v1/categories` → `/api/v1/categories/{id}`. El body es el `Guid` serializado como string JSON (no `{ id }`).

## Purga del historial de git (secreto comprometido)

Si el repositorio es pÃºblico o el secreto anterior llegÃ³ a remoto, el secreto debe purgarse del historial:

1. Instala [git-filter-repo](https://github.com/newren/git-filter-repo) o [BFG Repo-Cleaner](https://rtyley.github.io/bfg-repo-cleaner/).
2. Crea un archivo `replacements.txt` con el valor del secreto antiguo:
   ```
   ***REMOVED-JWT-SECRET***==>***REMOVED***
   ```
3. Ejecuta:
   ```bash
   git filter-repo --replace-text replacements.txt
   git push origin --force --all
   git push origin --force --tags
   ```
4. Notifica a todo el equipo que deben **re-clonar** el repositorio (los clones locales conservan el secreto viejo).

## Estructura de la soluciÃ³n

```
src/
â”œâ”€â”€ Domain/                    # Entidades, Value Objects, eventos de dominio
â”œâ”€â”€ Application/               # CQRS (MediatR), behaviors, validators
â”œâ”€â”€ Infrastructure/            # EF Core, auth, autorizaciÃ³n por permisos
â”œâ”€â”€ Presentation.Api/          # ASP.NET Core Minimal APIs, Swagger
â”œâ”€â”€ Presentation.App/          # Blazor WASM (panel admin/vendedor)
â””â”€â”€ SharedKernel/              # Result<T>, Error, Entity, domain events
tests/
â””â”€â”€ (DomainTests + ApplicationTests (164 tests totales))
```

## Roadmap

| Release | Foco | Estado |
|---------|------|--------|
| R0 | Hardening inicial (secretos, auth, tests, CI) | ✅ 100% |
| R1 | Núcleo de negocio (dominio, CRUD, inventario) | 🟢 16/16 funcional (deuda cosmética) |
| R2 | Auth completa (permisos, refresh tokens) | 🚧 En curso (R2a; US-40/40b/40g ✅) |
| R3 | Pedidos, pagos con pasarelas cubanas, frontend Blazor | Pendiente |
| R4 | Reportes, notificaciones, CI/CD, Docker | Pendiente |
