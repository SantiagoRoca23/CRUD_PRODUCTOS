# Comandos utilizados – Sistema CRUD de Productos (ASP.NET Core)

Documento de comandos de .NET Core / CLI usados para crear y ejecutar este sistema.
No es un informe: es la lista de comandos importantes para reproducir el resultado.

---

## 1. Crear el proyecto MVC (si se parte de cero)

```bash
dotnet new mvc -n productosss -o productosss -f net8.0
cd productosss
```

| Comando | Para qué sirve |
|---------|----------------|
| `dotnet new mvc` | Crea un proyecto web ASP.NET Core con MVC (Model-View-Controller). |
| `-n productosss` | Nombre del proyecto. |
| `-o productosss` | Carpeta de salida. |
| `-f net8.0` | Framework de destino (.NET 8). |

Otros templates útiles:
```bash
dotnet new list
dotnet new webapp -n MiApp
dotnet new webapi -n MiApi
```

---

## 2. Agregar paquetes de Entity Framework Core

```bash
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

| Paquete | Uso |
|---------|-----|
| `Microsoft.EntityFrameworkCore.Sqlite` | Proveedor de base de datos SQLite (archivo `productos.db`). |
| `Microsoft.EntityFrameworkCore.Design` | Soporte de diseño para migraciones en tiempo de desarrollo. |
| `Microsoft.EntityFrameworkCore.Tools` | Herramientas EF (migraciones desde CLI / Package Manager). |

Comandos relacionados:
```bash
dotnet restore
dotnet list package
dotnet remove package NombreDelPaquete
```

---

## 3. Instalar la herramienta global `dotnet-ef`

```bash
dotnet tool install --global dotnet-ef
```

Si ya está instalada y hay que actualizarla:
```bash
dotnet tool update --global dotnet-ef
```

Verificar:
```bash
dotnet ef --version
dotnet tool list -g
```

---

## 4. Migraciones y base de datos

Después de crear el modelo `Producto` y el `AppDbContext`:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

| Comando | Para qué sirve |
|---------|----------------|
| `dotnet ef migrations add InitialCreate` | Genera la carpeta `Migrations` con el script de creación de tablas. |
| `dotnet ef database update` | Aplica las migraciones y crea/actualiza `productos.db`. |

Otros comandos EF útiles:
```bash
dotnet ef migrations list
dotnet ef migrations remove
dotnet ef database drop --force
dotnet ef dbcontext info
```

---

## 5. Compilar y ejecutar

```bash
dotnet build
dotnet run
```

| Comando | Para qué sirve |
|---------|----------------|
| `dotnet build` | Compila el proyecto y muestra errores. |
| `dotnet run` | Compila (si hace falta) y levanta la app web. |

Otras opciones:
```bash
dotnet watch run
dotnet clean
dotnet --info
dotnet --list-sdks
```

---

## 6. Certificado HTTPS de desarrollo (si el navegador avisa)

```bash
dotnet dev-certs https --trust
```

---

## Orden completo (resumen para explicar en clase)

```bash
# 1) Proyecto
dotnet new mvc -n productosss -o productosss -f net8.0
cd productosss

# 2) Paquetes EF Core
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.Tools

# 3) Herramienta de migraciones
dotnet tool install --global dotnet-ef

# 4) (Código) Modelo Producto, AppDbContext, ProductosController, Vista Index, Program.cs, appsettings.json

# 5) Migración y BD
dotnet ef migrations add InitialCreate
dotnet ef database update

# 6) Ejecutar
dotnet build
dotnet run
```

---

## Archivos principales del sistema (referencia)

| Archivo | Rol |
|---------|-----|
| `Models/Producto.cs` | Entidad: Nombre, Código, Cantidad, Precio |
| `Data/AppDbContext.cs` | Contexto EF Core |
| `Controllers/ProductosController.cs` | CRUD en una sola vista |
| `Views/Productos/Index.cshtml` | Formulario + tabla (crear, editar, eliminar) |
| `Program.cs` | Registro de DbContext y ruta por defecto |
| `appsettings.json` | Connection string SQLite |
| `Migrations/` | Migraciones generadas por `dotnet ef` |

La aplicación abre directamente en `/Productos` (vista única con todo el CRUD).
