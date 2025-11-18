# ?? Guía Paso a Paso: Migración a .NET 9

## Estado Actual vs Estado Deseado

### Antes:
```
Domain:         .NET Framework 4.7.2
Infrastructure: .NET Framework 4.7.2 + EF6
Web:      .NET 9 + EF Core
? INCOMPATIBLE - NO FUNCIONA
```

### Después:
```
Domain:         .NET 9
Infrastructure: .NET 9 + EF Core
Web:            .NET 9 + EF Core
? COMPATIBLE - FUNCIONA PERFECTAMENTE
```

---

## PASO 1: Migrar Proyecto Domain

### 1.1 Respaldar el proyecto
```powershell
cd "E:\protectos_programación\RestaurantReservationSystem"
xcopy RestaurantReservationSystem.Domain RestaurantReservationSystem.Domain.BACKUP\ /E /I /Y
```

### 1.2 Editar el archivo .csproj

**Archivo:** `RestaurantReservationSystem.Domain\RestaurantReservationSystem.Domain.csproj`

**Reemplazar TODO el contenido con:**
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <LangVersion>latest</LangVersion>
<Nullable>enable</Nullable>
    <ImplicitUsings>disable</ImplicitUsings>
  </PropertyGroup>
</Project>
```

### 1.3 Actualizar sintaxis de archivos (opcional pero recomendado)

En cada archivo `.cs` de Entities, Repositories y Services:

**Antes:**
```csharp
namespace RestaurantReservationSystem.Domain.Entities
{
    public class Cliente : BaseEntity
    {
        // ...
    }
}
```

**Después:**
```csharp
namespace RestaurantReservationSystem.Domain.Entities;

public class Cliente : BaseEntity
{
    // ...
}
```

### 1.4 Compilar y verificar
```powershell
dotnet build RestaurantReservationSystem.Domain
```

**Resultado esperado:** `Build succeeded. 0 Warning(s). 0 Error(s).`

---

## PASO 2: Migrar Proyecto Infrastructure

### 2.1 Respaldar el proyecto
```powershell
xcopy RestaurantReservationSystem.Infrastructure RestaurantReservationSystem.Infrastructure.BACKUP\ /E /I /Y
```

### 2.2 Editar el archivo .csproj

**Archivo:** `RestaurantReservationSystem.Infrastructure\RestaurantReservationSystem.Infrastructure.csproj`

**Reemplazar TODO el contenido con:**
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <ImplicitUsings>disable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <!-- Entity Framework Core -->
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="9.0.0" />
  <PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="9.0.0">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
 </PackageReference>
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="9.0.0">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
  </ItemGroup>

  <ItemGroup>
  <ProjectReference Include="..\RestaurantReservationSystem.Domain\RestaurantReservationSystem.Domain.csproj" />
  </ItemGroup>
</Project>
```

### 2.3 Eliminar archivos obsoletos

**Eliminar:**
- `packages.config`
- `App.config`

```powershell
cd RestaurantReservationSystem.Infrastructure
del packages.config
del App.config
```

### 2.4 Actualizar DbContext

**Archivo:** `RestaurantReservationSystem.Infrastructure\Persistence\RestaurantDbContext.cs`

**Cambios necesarios:**

#### Imports:
```csharp
// ANTES
using System.Data.Entity;

// DESPUÉS
using Microsoft.EntityFrameworkCore;
```

#### Constructor:
```csharp
// ANTES
public class RestaurantDbContext : DbContext
{
    public RestaurantDbContext() : base("name=RestaurantConnection")
 {
    }
}

// DESPUÉS
public class RestaurantDbContext : DbContext
{
    public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options) 
        : base(options)
  {
    }
}
```

#### OnModelCreating - Cambios clave:

| EF6 | EF Core 9 |
|-----|-----------|
| `DbModelBuilder modelBuilder` | `ModelBuilder modelBuilder` |
| `.HasRequired(e => e.Rol)` | `.HasOne(e => e.Rol)` |
| `.WithMany(r => r.Usuarios)` | `.WithMany(r => r.Usuarios)` (igual) |
| `.WillCascadeOnDelete(false)` | `.OnDelete(DeleteBehavior.Restrict)` |
| `.HasOptional()` | `.HasOne()` con `.IsRequired(false)` |
| `.HasIndex(e => e.Email).IsUnique()` | `.HasIndex(e => e.Email).IsUnique()` (igual) |

**Ejemplo completo de actualización:**

```csharp
// ANTES (EF6)
protected override void OnModelCreating(DbModelBuilder modelBuilder)
{
    modelBuilder.Entity<Usuario>()
   .HasRequired(e => e.Rol)
        .WithMany(r => r.Usuarios)
        .HasForeignKey(e => e.RolId)
        .WillCascadeOnDelete(false);
}

// DESPUÉS (EF Core)
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Usuario>()
        .HasOne(e => e.Rol)
   .WithMany(r => r.Usuarios)
  .HasForeignKey(e => e.RolId)
        .OnDelete(DeleteBehavior.Restrict);
}
```

### 2.5 Actualizar todos los repositorios

En cada archivo de repositorio, cambiar:

```csharp
// ANTES
using System.Data.Entity;

// DESPUÉS
using Microsoft.EntityFrameworkCore;
```

**Los métodos permanecen iguales**, solo cambia el import.

### 2.6 Compilar y verificar
```powershell
dotnet build RestaurantReservationSystem.Infrastructure
```

---

## PASO 3: Actualizar DependencyInjection

**Archivo:** `RestaurantReservationSystem.Infrastructure\DependencyInjection.cs`

**Reemplazar con versión .NET 9:**

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RestaurantReservationSystem.Domain.Repositories;
using RestaurantReservationSystem.Infrastructure.Persistence;
using RestaurantReservationSystem.Infrastructure.Persistence.Repositories;
using RestaurantReservationSystem.Infrastructure.Services;
using RestaurantReservationSystem.Domain.Services;

namespace RestaurantReservationSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
   this IServiceCollection services,
        IConfiguration configuration)
    {
        // Connection string
 var connectionString = configuration.GetConnectionString("DefaultConnection")
   ?? configuration.GetConnectionString("RestaurantConnection")
       ?? throw new InvalidOperationException("Connection string not found");

        // DbContext
        services.AddDbContext<RestaurantDbContext>(options =>
            options.UseSqlServer(connectionString));

        // Repositories
  services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IMesaRepository, MesaRepository>();
        services.AddScoped<IReservaRepository, ReservaRepository>();
        services.AddScoped<IHorarioRepository, HorarioRepository>();
   services.AddScoped<IUsuarioRepository, UsuarioRepository>();

        // Unit of Work
   services.AddScoped<IUnitOfWork, UnitOfWork>();

      // Domain Services
 services.AddScoped<IReservaService, ReservaService>();
   services.AddScoped<IMesaService, MesaService>();
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<IHorarioService, HorarioService>();

        return services;
    }
}
```

---

## PASO 4: Crear Migraciones

Una vez migrado todo:

```powershell
cd RestaurantReservationSystem.Infrastructure

# Crear migración inicial
dotnet ef migrations add InitialCreate --startup-project ..\RestaurantReservationSystem.Web

# Aplicar migración
dotnet ef database update --startup-project ..\RestaurantReservationSystem.Web
```

---

## PASO 5: Actualizar Program.cs en Web

**Ya está actualizado**, solo necesitas descomentar esta línea:

```csharp
// Descomentar esta línea:
builder.Services.AddInfrastructure(builder.Configuration);
```

---

## PASO 6: Ejecutar y Probar

```powershell
cd RestaurantReservationSystem.Web
dotnet run
```

**URL:** https://localhost:5001

---

## ? Verificación de Migración

### Checklist:

- [ ] Domain compila sin errores
- [ ] Infrastructure compila sin errores
- [ ] Web compila sin errores
- [ ] Migraciones creadas correctamente
- [ ] Base de datos creada
- [ ] Seeding ejecutado
- [ ] Aplicación inicia sin errores
- [ ] Página Home carga correctamente

---

## ?? Solución de Problemas Comunes

### Error: "The type or namespace name 'DbContext' could not be found"

**Solución:** Verificar que se instaló EF Core:
```powershell
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
```

### Error: "Unable to resolve service for type 'RestaurantDbContext'"

**Solución:** Verificar que está registrado en Program.cs:
```csharp
builder.Services.AddDbContext<RestaurantDbContext>(...)
```

### Error: "A network-related error occurred"

**Solución:** Verificar connection string y que SQL Server esté corriendo.

### Error en compilación de DbContext

**Solución:** Revisar que TODOS los métodos Fluent API estén actualizados:
- `HasRequired` ? `HasOne`
- `WillCascadeOnDelete` ? `OnDelete(DeleteBehavior.X)`

---

## ?? Tiempo Estimado

| Tarea | Tiempo |
|-------|--------|
| Migrar Domain | 5 minutos |
| Migrar Infrastructure | 15 minutos |
| Actualizar DbContext | 10 minutos |
| Actualizar DependencyInjection | 5 minutos |
| Crear Migraciones | 5 minutos |
| Pruebas | 10 minutos |
| **TOTAL** | **~50 minutos** |

---

## ?? ¿Necesitas Ayuda Ahora Mismo?

Puedo hacer la migración automáticamente si me lo solicitas:

1. **Domain:** Generar el nuevo `.csproj`
2. **Infrastructure:** Generar el nuevo `.csproj` y actualizar `DbContext`
3. **DependencyInjection:** Crear la versión .NET 9
4. **Guiarte paso a paso** en tiempo real

**¿Quieres que proceda con la migración ahora?** ??
