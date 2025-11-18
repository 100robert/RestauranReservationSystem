# ?? IMPORTANTE: Incompatibilidad de Frameworks

## Problema Detectado

Actualmente tienes una **incompatibilidad de frameworks** en tu solución:

| Proyecto | Framework | EF Versión |
|----------|-----------|------------|
| **RestaurantReservationSystem.Domain** | .NET Framework 4.7.2 | - |
| **RestaurantReservationSystem.Infrastructure** | .NET Framework 4.7.2 | Entity Framework 6 |
| **RestaurantReservationSystem.Web** | **.NET 9** | Entity Framework Core |

### Por qué es un problema:

1. ? **.NET 9 NO puede referenciar proyectos .NET Framework 4.7.2**
2. ? **Entity Framework 6 NO funciona con .NET 9**
3. ? **DbContext de EF6 es incompatible con EF Core**

---

## ?? Soluciones

### Opción 1: Migrar Infrastructure y Domain a .NET 9 (RECOMENDADO)

Esta es la solución más limpia y moderna.

#### Pasos:

1. **Migrar Domain a .NET 9:**
```xml
<!-- RestaurantReservationSystem.Domain.csproj -->
<TargetFramework>net9.0</TargetFramework>
```

2. **Migrar Infrastructure a .NET 9 y usar EF Core:**
```xml
<!-- RestaurantReservationSystem.Infrastructure.csproj -->
<TargetFramework>net9.0</TargetFramework>
```

3. **Reemplazar paquetes:**
```powershell
# Remover EF6
dotnet remove package EntityFramework

# Agregar EF Core
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

4. **Actualizar DbContext:**
   - Cambiar `System.Data.Entity` ? `Microsoft.EntityFrameworkCore`
   - Cambiar `DbModelBuilder` ? `ModelBuilder`
   - Actualizar sintaxis Fluent API

---

### Opción 2: Migrar Web a .NET Framework 4.7.2

Esto retrocede la tecnología, **NO recomendado**.

#### Por qué NO hacerlo:
- ? Pierdes características modernas de .NET 9
- ? ASP.NET Framework es obsoleto (end of life)
- ? No hay soporte a futuro
- ? Menor rendimiento

---

### Opción 3: Crear capa de adaptación (COMPLEJO)

Crear un proyecto intermedio que use .NET Standard 2.0 como puente.

#### Por qué evitarlo:
- ? Muy complejo de mantener
- ? Doble trabajo
- ? Limitaciones de .NET Standard

---

## ? Plan de Acción Recomendado

### PASO 1: Migrar Domain (.NET Framework 4.7.2 ? .NET 9)

#### 1.1 Editar `.csproj`:
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
  <TargetFramework>net9.0</TargetFramework>
    <Nullable>enable</Nullable>
  </PropertyGroup>
</Project>
```

#### 1.2 Actualizar sintaxis C#:
- Namespace: `namespace X;` en lugar de `namespace X { }`
- Nullable reference types: `string?` para nullables

---

### PASO 2: Migrar Infrastructure (.NET Framework 4.7.2 ? .NET 9)

#### 2.1 Editar `.csproj`:
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="9.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="9.0.0" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\RestaurantReservationSystem.Domain\RestaurantReservationSystem.Domain.csproj" />
  </ItemGroup>
</Project>
```

#### 2.2 Actualizar DbContext:

**ANTES (EF6):**
```csharp
using System.Data.Entity;

public class RestaurantDbContext : DbContext
{
    public RestaurantDbContext() : base("name=RestaurantConnection") { }

    protected override void OnModelCreating(DbModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>()
    .HasRequired(e => e.Rol)
      .WithMany(r => r.Usuarios)
            .HasForeignKey(e => e.RolId)
            .WillCascadeOnDelete(false);
    }
}
```

**DESPUÉS (EF Core):**
```csharp
using Microsoft.EntityFrameworkCore;

public class RestaurantDbContext : DbContext
{
    public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options) 
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      modelBuilder.Entity<Usuario>()
       .HasOne(e => e.Rol)
      .WithMany(r => r.Usuarios)
.HasForeignKey(e => e.RolId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
```

#### 2.3 Cambios clave EF6 ? EF Core:

| EF6 | EF Core |
|-----|---------|
| `DbModelBuilder` | `ModelBuilder` |
| `HasRequired/HasOptional` | `HasOne` |
| `WithRequired/WithOptional` | `WithOne` |
| `HasMany().WithRequired()` | `HasMany().WithOne()` |
| `WillCascadeOnDelete()` | `OnDelete(DeleteBehavior.X)` |
| `HasIndex().IsUnique()` | `HasIndex().IsUnique()` (igual) |
| `DbSet.AddRange()` | `DbSet.AddRange()` (igual) |
| `context.SaveChanges()` | `context.SaveChanges()` (igual) |

#### 2.4 Actualizar Repositories:

Los repositorios permanecen casi iguales, solo cambiar imports:
- `System.Data.Entity` ? `Microsoft.EntityFrameworkCore`

---

### PASO 3: Actualizar Program.cs en Web

Una vez migrado, usar esta configuración:

```csharp
using Microsoft.EntityFrameworkCore;
using RestaurantReservationSystem.Infrastructure.Persistence;
using RestaurantReservationSystem.Infrastructure.Data;
using RestaurantReservationSystem.Web.Mappings;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar DbContext con EF Core
builder.Services.AddDbContext<RestaurantDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Agregar Infrastructure services
builder.Services.AddInfrastructure(builder.Configuration);

// 3. Agregar AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// 4. Agregar MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 5. Ejecutar migraciones y seeding automáticamente
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<RestaurantDbContext>();
        
        // Aplicar migraciones pendientes
   await context.Database.MigrateAsync();
        
   // Ejecutar seeding
        await DataSeeder.SeedDataAsync(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Error durante la migración o seeding de la base de datos");
    }
}

// 6. Configurar pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
 app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```

---

## ?? Checklist de Migración

### Domain Project:
- [ ] Cambiar `<TargetFramework>` a `net9.0`
- [ ] Actualizar `<PropertyGroup>` con `<Nullable>enable</Nullable>`
- [ ] Compilar y verificar errores
- [ ] Actualizar sintaxis de namespaces (opcional)

### Infrastructure Project:
- [ ] Cambiar `<TargetFramework>` a `net9.0`
- [ ] Remover paquete `EntityFramework`
- [ ] Agregar paquetes EF Core
- [ ] Actualizar imports en DbContext
- [ ] Cambiar `DbModelBuilder` ? `ModelBuilder`
- [ ] Actualizar Fluent API (HasRequired ? HasOne, etc.)
- [ ] Actualizar constructor de DbContext
- [ ] Actualizar imports en Repositories
- [ ] Compilar y verificar errores

### Web Project:
- [ ] Actualizar `Program.cs` con configuración completa
- [ ] Verificar `appsettings.json` tiene connection string
- [ ] Probar compilación completa
- [ ] Ejecutar aplicación
- [ ] Verificar que se crea la BD y se ejecuta seeding

---

## ?? Beneficios de Migrar a .NET 9

### Rendimiento:
- ? **3x más rápido** que .NET Framework
- ? Menor uso de memoria
- ? Mejor garbage collection

### Características:
- ? Minimal APIs
- ? Records
- ? Init-only properties
- ? Pattern matching mejorado
- ? Nullable reference types

### Soporte:
- ? Long-term support (LTS)
- ? Cross-platform (Windows, Linux, Mac)
- ? Actualizaciones de seguridad
- ? Nuevas características

### Entity Framework Core vs EF6:
- ? Mejor rendimiento (LINQ traducido más eficiente)
- ? Mejor manejo de memoria
- ? Global query filters
- ? Value conversions
- ? Shadow properties
- ? Owned entities

---

## ?? Recursos de Ayuda

### Documentación Oficial:
- [Migración de .NET Framework a .NET 9](https://learn.microsoft.com/en-us/dotnet/core/porting/)
- [EF6 a EF Core](https://learn.microsoft.com/en-us/ef/efcore-and-ef6/porting/)
- [Breaking changes en EF Core](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-9.0/breaking-changes)

### Herramientas:
- [.NET Upgrade Assistant](https://dotnet.microsoft.com/en-us/platform/upgrade-assistant)
  ```powershell
  dotnet tool install -g upgrade-assistant
  upgrade-assistant upgrade RestaurantReservationSystem.sln
  ```

---

## ? Migración Rápida (Script Automatizado)

Puedo crear un script PowerShell que haga gran parte del trabajo automáticamente:

```powershell
# MigrateToNet9.ps1
# Migra proyectos de .NET Framework 4.7.2 a .NET 9

param(
    [string]$SolutionPath = "."
)

Write-Host "Iniciando migración a .NET 9..." -ForegroundColor Cyan

# 1. Respaldar archivos
Write-Host "Creando respaldo..." -ForegroundColor Yellow
Copy-Item $SolutionPath -Destination "$SolutionPath.backup" -Recurse

# 2. Migrar Domain
Write-Host "Migrando Domain..." -ForegroundColor Yellow
# ... comandos automatizados ...

# 3. Migrar Infrastructure
Write-Host "Migrando Infrastructure..." -ForegroundColor Yellow
# ... comandos automatizados ...

Write-Host "¡Migración completada!" -ForegroundColor Green
```

---

## ?? Estado Actual

**NO PUEDES ejecutar la aplicación Web ahora mismo** porque:

1. Web (.NET 9) no puede cargar Infrastructure (.NET Framework 4.7.2)
2. Los tipos de EF6 son incompatibles con EF Core
3. El DbContext no se puede instanciar correctamente

**DEBES migrar primero para que funcione.**

---

## ?? ¿Necesitas Ayuda?

Si quieres que te ayude con la migración paso a paso:

1. Dime qué proyecto quieres migrar primero (Domain o Infrastructure)
2. Puedo generar los archivos `.csproj` actualizados
3. Puedo actualizar el código necesario
4. Puedo crear scripts de migración

**¿Quieres que proceda con la migración ahora?** ??
