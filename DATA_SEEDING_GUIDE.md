# ?? Data Seeding - Poblado Inicial de Base de Datos

## ? Archivos Creados

### 1?? DataSeeder.cs

**Ubicación:** `RestaurantReservationSystem.Infrastructure\Data\DataSeeder.cs`

Clase estática que contiene toda la lógica para poblar la base de datos con datos iniciales.

---

## ?? Datos Incluidos en el Seeding

### 1. Roles (4)

| Nombre | Descripción |
|--------|-------------|
| **Administrador** | Gestiona el sistema completo |
| **Mesero** | Toma pedidos y reservas |
| **Cocinero** | Prepara alimentos |
| **Cliente** | Usuario que hace reservas |

---

### 2. Usuarios (3)

| Nombre Completo | Email | Rol | Contraseña | Teléfono |
|----------------|-------|-----|------------|----------|
| Admin Principal | admin@restaurant.com | Administrador | `Admin123!` | +51999000001 |
| Juan Mesero | juan@restaurant.com | Mesero | `Juan123!` | +51999000002 |
| Maria Mesero | maria@restaurant.com | Mesero | `Maria123!` | +51999000003 |

**Nota sobre Contraseñas:**
- Actualmente usa SHA256 (método simple para demostración)
- Para producción, instalar `BCrypt.Net-Next`:
  ```powershell
  Install-Package BCrypt.Net-Next
  ```

---

### 3. Horarios (7 días)

| Día | Apertura | Cierre | Capacidad Máxima |
|-----|----------|--------|------------------|
| Lunes | 12:00 | 23:00 | 50 |
| Martes | 12:00 | 23:00 | 50 |
| Miércoles | 12:00 | 23:00 | 50 |
| Jueves | 12:00 | 23:00 | 50 |
| Viernes | 12:00 | 23:00 | 50 |
| Sábado | 12:00 | 23:00 | 50 |
| Domingo | 12:00 | 23:00 | 50 |

**Características:**
- ? Restaurante opera todos los días
- ? Horario consistente: 12:00 PM - 11:00 PM
- ? Capacidad de 50 personas simultáneas

---

### 4. Mesas (10)

#### Interior (Mesas 1-4)
| Número | Zona | Capacidad | Estado |
|--------|------|-----------|--------|
| 1 | Interior | 2 | Disponible |
| 2 | Interior | 2 | Disponible |
| 3 | Interior | 2 | Disponible |
| 4 | Interior | 2 | Disponible |

#### Terraza (Mesas 5-7)
| Número | Zona | Capacidad | Estado |
|--------|------|-----------|--------|
| 5 | Terraza | 4 | Disponible |
| 6 | Terraza | 4 | Disponible |
| 7 | Terraza | 4 | Disponible |

#### VIP (Mesas 8-10)
| Número | Zona | Capacidad | Estado |
|--------|------|-----------|--------|
| 8 | VIP | 6 | Disponible |
| 9 | VIP | 6 | Disponible |
| 10 | VIP | 6 | Disponible |

**Distribución:**
- ? 4 mesas pequeñas (2 personas) - Interior
- ? 3 mesas medianas (4 personas) - Terraza
- ? 3 mesas grandes (6 personas) - VIP
- ? **Capacidad total:** 32 personas sentadas

---

### 5. Clientes (5)

| Nombre | Email | Teléfono | Observaciones |
|--------|-------|----------|---------------|
| Juan Garcia | juan.garcia@mail.com | +51987654321 | Cliente frecuente |
| Maria Lopez | maria.lopez@mail.com | +51987654322 | Prefiere zona de terraza |
| Carlos Rodriguez | carlos.rodriguez@mail.com | +51987654323 | Cliente VIP |
| Ana Martinez | ana.martinez@mail.com | +51987654324 | Celebraciones familiares |
| Pedro Sanchez | pedro.sanchez@mail.com | +51987654325 | Reservas corporativas |

**Características:**
- ? Emails únicos validados
- ? Teléfonos en formato internacional E.164
- ? Observaciones para personalización del servicio

---

## ?? Cómo Ejecutar el Seeding

### Opción 1: Desde Code (Recomendado)

#### En `Program.cs` (Console App) o `Global.asax.cs` (ASP.NET MVC):

```csharp
using RestaurantReservationSystem.Infrastructure.Data;
using RestaurantReservationSystem.Infrastructure.Persistence;

// En Application_Start() o Main()
public static async Task Main(string[] args)
{
try
    {
        using (var context = new RestaurantDbContext())
        {
   // Crear base de datos si no existe
       if (!context.Database.Exists())
            {
      context.Database.Create();
     }
            
        // Ejecutar seeding
            await DataSeeder.SeedDataAsync(context);
        }
        
        Console.WriteLine("Seeding completado!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}
```

---

### Opción 2: Usando DatabaseInitializer

```csharp
using RestaurantReservationSystem.Infrastructure.Data;

// Inicialización normal (solo si la BD está vacía)
await DatabaseInitializer.InitializeDatabaseAsync();

// O recrear base de datos (?? elimina todos los datos)
await DatabaseInitializer.RecreateDatabaseAsync();
```

---

### Opción 3: Aplicación Console (DatabaseSeeder)

He creado una aplicación console lista para usar en `DatabaseSeeder\Program.cs`.

#### Ejecutar normalmente:
```bash
dotnet run --project DatabaseSeeder
```

#### Recrear base de datos:
```bash
dotnet run --project DatabaseSeeder -- --recreate
```

---

## ?? Validaciones Implementadas

### Antes de Insertar:

```csharp
if (context.Roles.Any())
{
    Console.WriteLine("La base de datos ya contiene datos. No se realizará el seeding.");
    return;
}
```

**Características:**
- ? Verifica si ya existen roles (indicador de datos)
- ? Evita duplicación de datos
- ? Mensaje informativo
- ? Retorna sin error

---

### Durante la Inserción:

```csharp
try
{
    var roles = new List<Rol> { /* ... */ };
    context.Roles.AddRange(roles);
    await context.SaveChangesAsync();
    Console.WriteLine($"? {roles.Count} roles creados correctamente.");
}
catch (Exception ex)
{
    throw new Exception("Error al crear roles", ex);
}
```

**Características:**
- ? Try-catch en cada método de seeding
- ? Excepciones descriptivas con contexto
- ? Mensajes de progreso en consola
- ? Preserva stack trace original

---

## ?? Seguridad de Contraseñas

### Método Actual (SHA256 - Solo para demostración):

```csharp
private static string HashPassword(string password)
{
    using (var sha256 = SHA256.Create())
    {
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}
```

?? **ADVERTENCIA:** SHA256 NO es seguro para contraseñas en producción.

---

### Actualizar a BCrypt (Recomendado para producción):

#### 1. Instalar paquete:
```powershell
Install-Package BCrypt.Net-Next -ProjectName RestaurantReservationSystem.Infrastructure
```

#### 2. Actualizar método:
```csharp
using BCrypt.Net;

private static string HashPassword(string password)
{
    return BCrypt.HashPassword(password, BCrypt.GenerateSalt(12));
}

public static bool VerifyPassword(string password, string hash)
{
    return BCrypt.Verify(password, hash);
}
```

**Ventajas de BCrypt:**
- ? Diseñado específicamente para contraseñas
- ? Salting automático
- ? Ajuste de costo computacional
- ? Protección contra rainbow tables

---

## ?? Orden de Ejecución

El seeding se ejecuta en este orden (importante por dependencias):

```plaintext
1. Roles (sin dependencias)
2. Usuarios (depende de Roles)
3. Horarios (sin dependencias)
4. Mesas (sin dependencias)
5. Clientes (sin dependencias)
```

**Nota:** No se crean reservas en el seeding inicial (se crean en tiempo de ejecución).

---

## ?? Ejemplo de Salida en Consola

```
===========================================
Iniciando seeding de datos...
===========================================
? 4 roles creados correctamente.
? 3 usuarios creados correctamente.
  Credenciales por defecto:
  - admin@restaurant.com / Admin123!
  - juan@restaurant.com / Juan123!
  - maria@restaurant.com / Maria123!
? 7 horarios creados correctamente (Lun-Dom 12:00-23:00).
? 10 mesas creadas correctamente.
  - Interior (1-4): Capacidad 2
  - Terraza (5-7): Capacidad 4
  - VIP (8-10): Capacidad 6
? 5 clientes creados correctamente.
===========================================
Seeding completado exitosamente.
===========================================
```

---

## ?? Recrear Base de Datos

### DatabaseInitializer.RecreateDatabaseAsync()

**?? CUIDADO: Elimina TODOS los datos existentes**

```csharp
await DatabaseInitializer.RecreateDatabaseAsync();
```

**Proceso:**
1. Elimina base de datos existente (si existe)
2. Crea nueva base de datos vacía
3. Ejecuta seeding completo

**Uso recomendado:**
- Desarrollo local
- Pruebas
- Reiniciar con datos limpios

**NO usar en:**
- ? Producción
- ? Base de datos con datos reales

---

## ?? Testing del Seeding

### Verificar Datos Creados:

```csharp
using (var context = new RestaurantDbContext())
{
    Console.WriteLine($"Roles: {context.Roles.Count()}");
    Console.WriteLine($"Usuarios: {context.Usuarios.Count()}");
    Console.WriteLine($"Horarios: {context.Horarios.Count()}");
    Console.WriteLine($"Mesas: {context.Mesas.Count()}");
    Console.WriteLine($"Clientes: {context.Clientes.Count()}");
}
```

**Resultado esperado:**
```
Roles: 4
Usuarios: 3
Horarios: 7
Mesas: 10
Clientes: 5
```

---

## ?? Estadísticas del Seeding

| Entidad | Cantidad | Total Registros |
|---------|----------|-----------------|
| Roles | 4 | 4 |
| Usuarios | 3 | 3 |
| Horarios | 7 | 7 |
| Mesas | 10 | 10 |
| Clientes | 5 | 5 |
| **TOTAL** | | **29 registros** |

**Tiempo estimado:** < 1 segundo

---

## ?? Integración con Migrations

### Si usas Entity Framework Migrations:

#### 1. En `Configuration.cs` (generado por migrations):

```csharp
namespace RestaurantReservationSystem.Infrastructure.Migrations
{
    using System.Data.Entity.Migrations;
    
    internal sealed class Configuration : DbMigrationsConfiguration<RestaurantDbContext>
    {
        public Configuration()
   {
    AutomaticMigrationsEnabled = false;
        }

     protected override void Seed(RestaurantDbContext context)
        {
     // Llamar al seeder
          DataSeeder.SeedDataAsync(context).Wait();
      }
    }
}
```

#### 2. Ejecutar migration:
```powershell
Update-Database
```

El seeding se ejecutará automáticamente después de aplicar las migraciones.

---

## ? Checklist de Implementación

### Completado:
- ? DataSeeder.cs creado
- ? DatabaseInitializer.cs creado
- ? Seed de Roles (4)
- ? Seed de Usuarios (3)
- ? Seed de Horarios (7)
- ? Seed de Mesas (10)
- ? Seed de Clientes (5)
- ? Validación de datos existentes
- ? Manejo de excepciones
- ? Mensajes en consola
- ? Hash de contraseñas (SHA256)

### Opcional/Mejoras:
- ? Actualizar a BCrypt para passwords
- ? Crear aplicación console independiente
- ? Integrar con Migrations
- ? Agregar más datos de prueba
- ? Parametrizar cantidades desde config

---

## ?? Consejos de Uso

### Para Desarrollo:
```csharp
// Primera vez
await DatabaseInitializer.InitializeDatabaseAsync();

// Reiniciar con datos limpios
await DatabaseInitializer.RecreateDatabaseAsync();
```

### Para Producción:
```csharp
// Solo ejecutar si la base de datos está vacía
using (var context = new RestaurantDbContext())
{
    if (!context.Roles.Any())
    {
await DataSeeder.SeedDataAsync(context);
    }
}
```

### En Application_Start (ASP.NET MVC):
```csharp
protected void Application_Start()
{
    AreaRegistration.RegisterAllAreas();
    FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
    RouteConfig.RegisterRoutes(RouteTable.Routes);
    BundleConfig.RegisterBundles(BundleTable.Bundles);
    
    // Ejecutar seeding asíncrono
    Task.Run(async () =>
    {
        await DatabaseInitializer.InitializeDatabaseAsync();
    }).Wait();
}
```

---

## ?? Próximos Pasos

1. ? **Ejecutar el seeding** en tu base de datos
2. ? **Verificar los datos** con una consulta SQL
3. ? **Probar login** con las credenciales de prueba
4. ? **Crear reservas de prueba** con los datos seed
5. ? **Actualizar a BCrypt** para producción
6. ? **Agregar más datos** según necesidades

---

**¡El sistema de seeding está completo y listo para usar!** ??
