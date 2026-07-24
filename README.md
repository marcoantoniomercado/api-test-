# Productos API — .NET 8

[![CI](https://github.com/marcoantoniomercado/api-test-/actions/workflows/ci.yml/badge.svg)](https://github.com/marcoantoniomercado/api-test-/actions/workflows/ci.yml)

Solución CRUD con API REST y una interfaz MVC en ASP.NET Core 8. Utiliza
Entity Framework Core InMemory, por lo que se ejecuta sin SQL Server, Docker,
credenciales ni cadenas de conexión.

## Inicio rápido

Requisito: SDK de [.NET 8](https://dotnet.microsoft.com/download/dotnet/8.0).

```powershell
git clone https://github.com/marcoantoniomercado/api-test-.git
cd api-test-
dotnet restore .\Productos.sln
dotnet run --project .\ProductosApi\ProductosApi.csproj --launch-profile http
```

Servicios disponibles:

| Recurso | URL |
|---|---|
| Interfaz MVC | `http://localhost:5290/` |
| Swagger UI | `http://localhost:5290/swagger` |
| OpenAPI JSON | `http://localhost:5290/swagger/v1/swagger.json` |
| API REST | `http://localhost:5290/api/productos` |

Swagger está habilitado deliberadamente en todos los ambientes, como exige la
prueba técnica.

## Diseño

```text
HTTP
├── ProductosController       API REST + DTOs + Problem Details
└── ProductosMvcController    Interfaz Razor + antiforgery
          │
          ▼
    IProductoService
          │
          ▼
      AppDbContext
          │
          ▼
    EF Core InMemory
```

Decisiones principales:

- DTOs independientes para creación, actualización y respuesta; la entidad de
  persistencia no forma parte del contrato HTTP.
- El identificador del PUT pertenece únicamente a la URL.
- Errores de validación y recursos inexistentes siguen RFC 7807 mediante
  `ValidationProblemDetails` y `ProblemDetails`.
- Todas las operaciones de I/O usan `async/await` y propagan
  `CancellationToken`.
- La lógica compartida por API y MVC vive en un servicio de aplicación pequeño.
  No se agregó un repositorio genérico porque `DbContext` ya cumple esa función.
- Las consultas de listado tienen orden determinista por ID.
- La base se reinicia al detener la aplicación; InMemory fue un requisito y no
  pretende simular todas las garantías de una base relacional.

## Endpoints REST

| Método | Ruta | Éxito | Errores |
|---|---|---:|---:|
| GET | `/api/productos` | 200 | — |
| GET | `/api/productos/{id}` | 200 | 404 |
| POST | `/api/productos` | 201 + `Location` | 400 |
| PUT | `/api/productos/{id}` | 204 | 400, 404 |
| DELETE | `/api/productos/{id}` | 204 | 404 |

### Crear

```http
POST /api/productos
Content-Type: application/json
```

```json
{
  "nombre": "Teclado mecánico",
  "precio": 49990.90,
  "stock": 12
}
```

Respuesta `201 Created`:

```json
{
  "id": 1,
  "nombre": "Teclado mecánico",
  "precio": 49990.90,
  "stock": 12
}
```

```http
Location: http://localhost:5290/api/productos/1
```

### Actualizar

El ID no se repite en el cuerpo:

```http
PUT /api/productos/1
Content-Type: application/json
```

```json
{
  "nombre": "Teclado mecánico RGB",
  "precio": 54990.90,
  "stock": 8
}
```

La respuesta exitosa es `204 No Content`.

### Error normalizado

Ejemplo de un producto inexistente:

```json
{
  "type": "https://www.rfc-editor.org/rfc/rfc9110#section-15.5.5",
  "title": "Producto no encontrado",
  "status": 404,
  "detail": "No existe un producto con el identificador 9999.",
  "instance": "/api/productos/9999"
}
```

## Postman

Importar [`Postman/ProductosApi.postman_collection.json`](Postman/ProductosApi.postman_collection.json)
en un workspace personal y ejecutar **Run collection** con la aplicación
iniciada. La colección realiza 11 solicitudes y valida:

- POST, GET general, GET por ID, PUT y DELETE.
- Encabezado `Location`, contrato JSON y persistencia de cambios.
- Cuerpos vacíos en respuestas 204.
- Respuestas 400 y 404 con Problem Details.
- JSON malformado y recursos inexistentes.

También puede ejecutarse sin la interfaz de Postman:

```powershell
npx --yes newman@6.2.2 run .\Postman\ProductosApi.postman_collection.json
```

Si una red corporativa no reconoce su CA en Node:

```powershell
$env:NODE_OPTIONS = "--use-system-ca"
```

## Pruebas y cobertura

```powershell
dotnet test .\Productos.sln

dotnet test .\Productos.sln `
  --collect:"XPlat Code Coverage" `
  --settings .\coverage.runsettings `
  --results-directory .\TestResults

.\scripts\Verify-Coverage.ps1
```

Resultado verificado:

```text
Pruebas: 37 superadas, 0 fallidas
Líneas:  220/220 (100 %)
Ramas:   28/28   (100 %)
```

El cálculo incluye todo el código C# mantenible. Se excluye el C# generado por
Razor para sus Tag Helpers: las vistas se verifican mediante pruebas HTTP
reales, incluyendo formularios con antiforgery. La exclusión evita medir ramas
defensivas internas del compilador que no pertenecen al código de aplicación.

GitHub Actions restaura, verifica formato, compila en Release, ejecuta las
pruebas y falla si líneas o ramas bajan de 100 %.

## Estructura

```text
ProductosApi/
├── Contracts/       Contratos HTTP
├── Controllers/     Controladores API y MVC
├── Data/            DbContext
├── Models/          Entidad persistida
├── Services/        Casos de uso compartidos
└── Views/           Vistas Razor
ProductosApi.Tests/  Integración HTTP y pruebas MVC
Postman/             Colección ejecutable
.github/             CI y Dependabot
```

## Comandos de creación equivalentes

```powershell
dotnet new webapi --use-controllers --framework net8.0 --no-https --output ProductosApi
dotnet add .\ProductosApi\ProductosApi.csproj package Microsoft.EntityFrameworkCore.InMemory --version 8.0.27
dotnet add .\ProductosApi\ProductosApi.csproj package Swashbuckle.AspNetCore --version 6.6.2
dotnet new xunit --framework net8.0 --output ProductosApi.Tests
dotnet add .\ProductosApi.Tests\ProductosApi.Tests.csproj reference .\ProductosApi\ProductosApi.csproj
dotnet add .\ProductosApi.Tests\ProductosApi.Tests.csproj package Microsoft.AspNetCore.Mvc.Testing --version 8.0.27
```
