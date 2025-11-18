# ?? Dependency Injection y Unit of Work

## ? Archivos Creados

### 1?? UnitOfWork.cs (Ya existente - Verificado ?)

**Ubicación:** `RestaurantReservationSystem.Infrastructure\Persistence\Repositories\UnitOfWork.cs`

Implementa el patrón Unit of Work coordinando todos los repositorios y transacciones.

#### Características Implementadas:

? **Constructor con DbContext**
```csharp
public UnitOfWork(RestaurantDbContext context)
```

? **Propiedades Lazy-Loaded**
- Los repositorios se instancian solo cuando se acceden
- Reutiliza la misma instancia durante el ciclo de vida del UnitOfWork

? **Métodos de Transacción**
- `BeginTransactionAsync()` - Inicia transacción
- `CommitAsync()` - Confirma con auto-rollback en errores
- `RollbackAsync()` - Revierte cambios
- `SaveChangesAsync()` - Guarda cambios sin transacción explícita

? **IDisposable correctamente implementado**
- Libera transacción activa
- Libera contexto de base de datos
- Patrón Dispose estándar

---

### 2?? DependencyInjection.cs (Nuevo ?)

**Ubicación:** `RestaurantReservationSystem.Infrastructure\DependencyInjection.cs`

Factory estática para crear instancias de repositorios y UnitOfWork.

#### Métodos Principales:

```csharp
// Crear DbContext
public static RestaurantDbContext CreateDbContext()

// Crear UnitOfWork
public static IUnitOfWork CreateUnitOfWork()
public static IUnitOfWork CreateUnitOfWork(RestaurantDbContext context)

// Crear Repositorios Individuales
public static IClienteRepository CreateClienteRepository(context = null)
public static IMesaRepository CreateMesaRepository(context = null)
public static IReservaRepository CreateReservaRepository(context = null)
public static IHorarioRepository CreateHorarioRepository(context = null)
public static IUsuarioRepository CreateUsuarioRepository(context = null)
```

#### Ejemplos Comentados para Contenedores DI:
- Autofac
- Unity
- Ninject

---

### 3?? DependencyInjection.NetCore.cs (Futuro)

**Ubicación:** `RestaurantReservationSystem.Infrastructure\DependencyInjection.NetCore.cs`

Archivo preparado para cuando se migre a .NET Core/.NET 5+.

#### Características:

```csharp
public static IServiceCollection AddInfrastructure(
    this IServiceCollection services, 
    IConfiguration configuration)
{
    // Lee connection string de appsettings.json
    var connectionString = configuration.GetConnectionString("DefaultConnection");
    
    // Registra DbContext con SQL Server
    services.AddDbContext<RestaurantDbContext>(options =>
        options.UseSqlServer(connectionString));
    
    // Registra Repositorios como Scoped
    services.AddScoped<IClienteRepository, ClienteRepository>();
    services.AddScoped<IMesaRepository, MesaRepository>();
    services.AddScoped<IReservaRepository, ReservaRepository>();
    services.AddScoped<IHorarioRepository, HorarioRepository>();
    services.AddScoped<IUsuarioRepository, UsuarioRepository>();
    
    // Registra UnitOfWork
    services.AddScoped<IUnitOfWork, UnitOfWork>();
    
    return services;
}
```

**Nota:** Este archivo NO se compila actualmente porque usa `#if NETCOREAPP || NET5_0_OR_GREATER`

---

## ?? Guía de Uso

### Opción 1: Uso Manual (Sin DI Container)

#### Ejemplo Básico:
```csharp
using (var unitOfWork = DependencyInjection.CreateUnitOfWork())
{
    // Usar repositorios
    var clientes = await unitOfWork.Clientes.GetAllAsync();
    var mesas = await unitOfWork.Mesas.GetMesasDisponiblesAsync(fecha, hora, capacidad);
    
    // No necesitas llamar SaveChanges si solo consultas
}
```

#### Ejemplo con Operaciones de Escritura:
```csharp
using (var unitOfWork = DependencyInjection.CreateUnitOfWork())
{
 // Crear nueva reserva
    var reserva = new Reserva
    {
        ClienteId = 1,
   MesaId = 5,
        FechaReserva = DateTime.Now.Date,
   HoraReserva = new TimeSpan(19, 30, 0),
   NumeroPersonas = 4,
        Estado = "Confirmada"
    };
    
    await unitOfWork.Reservas.AddAsync(reserva);
    await unitOfWork.SaveChangesAsync();
}
```

#### Ejemplo con Transacciones:
```csharp
using (var unitOfWork = DependencyInjection.CreateUnitOfWork())
{
    try
    {
        await unitOfWork.BeginTransactionAsync();
        
        // Múltiples operaciones
        await unitOfWork.Reservas.AddAsync(reserva);
        
    var mesa = await unitOfWork.Mesas.GetByIdAsync(mesaId);
    mesa.Estado = "Reservada";
      await unitOfWork.Mesas.UpdateAsync(mesa);
        
    // Confirmar todo junto
        await unitOfWork.CommitAsync();
    }
    catch (Exception ex)
    {
 await unitOfWork.RollbackAsync();
        // Manejar error
        throw;
 }
}
```

#### Ejemplo Compartiendo Contexto:
```csharp
using (var context = DependencyInjection.CreateDbContext())
using (var unitOfWork = DependencyInjection.CreateUnitOfWork(context))
{
    // Múltiples operaciones con el mismo contexto
    var cliente = await unitOfWork.Clientes.GetByEmailAsync("juan@example.com");
    
    if (cliente == null)
 {
  cliente = new Cliente
   {
       Nombre = "Juan Pérez",
          Email = "juan@example.com",
         Telefono = "+51987654321"
   };
        await unitOfWork.Clientes.AddAsync(cliente);
        await unitOfWork.SaveChangesAsync();
    }
    
    // Usar el cliente recién creado
 var reserva = new Reserva
    {
        ClienteId = cliente.Id,
    // ... otras propiedades
    };
    await unitOfWork.Reservas.AddAsync(reserva);
    await unitOfWork.SaveChangesAsync();
}
```

---

### Opción 2: Con Autofac

#### 1. Instalar Autofac:
```powershell
Install-Package Autofac
Install-Package Autofac.Mvc5  # Si usas ASP.NET MVC
```

#### 2. Descomentar el método en DependencyInjection.cs

#### 3. Configurar en Global.asax.cs:
```csharp
protected void Application_Start()
{
    // ... otras configuraciones
    
    var builder = new ContainerBuilder();
    
    // Registrar controladores MVC
    builder.RegisterControllers(typeof(MvcApplication).Assembly);
    
    // Registrar Infrastructure
    DependencyInjection.RegisterWithAutofac(builder);
    
    var container = builder.Build();
    DependencyResolver.SetResolver(new AutofacDependencyResolver(container));
}
```

#### 4. Usar en Controladores:
```csharp
public class ReservasController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    
    public ReservasController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    
    public async Task<ActionResult> Index()
 {
        var reservas = await _unitOfWork.Reservas.GetAllAsync();
        return View(reservas);
    }
    
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _unitOfWork?.Dispose();
        }
        base.Dispose(disposing);
    }
}
```

---

### Opción 3: Con Unity

#### 1. Instalar Unity:
```powershell
Install-Package Unity
Install-Package Unity.Mvc5  # Si usas ASP.NET MVC
```

#### 2. Descomentar el método en DependencyInjection.cs

#### 3. Configurar en Global.asax.cs:
```csharp
protected void Application_Start()
{
    // ... otras configuraciones
    
    var container = new UnityContainer();
 
    // Registrar Infrastructure
    DependencyInjection.RegisterWithUnity(container);
    
    DependencyResolver.SetResolver(new UnityDependencyResolver(container));
}
```

---

### Opción 4: Con Ninject

#### 1. Instalar Ninject:
```powershell
Install-Package Ninject
Install-Package Ninject.MVC5  # Si usas ASP.NET MVC
```

#### 2. Descomentar el método en DependencyInjection.cs

#### 3. Configurar en NinjectWebCommon.cs (creado automáticamente):
```csharp
private static void RegisterServices(IKernel kernel)
{
    DependencyInjection.RegisterWithNinject(kernel);
}
```

---

## ?? Patrones Implementados

### ? Unit of Work Pattern

**Propósito:** Coordinar múltiples repositorios en una sola transacción.

**Beneficios:**
- ? Una sola transacción para múltiples operaciones
- ? Rollback automático en errores
- ? Consistencia de datos garantizada
- ? Reutilización del contexto

### ? Repository Pattern

**Propósito:** Abstraer el acceso a datos.

**Beneficios:**
- ? Código desacoplado de Entity Framework
- ? Fácil de testear con mocks
- ? Cambio de ORM sin afectar lógica de negocio

### ? Dependency Inversion Principle

**Propósito:** Depender de abstracciones, no de implementaciones.

**Beneficios:**
- ? Interfaces en Domain Layer
- ? Implementaciones en Infrastructure Layer
- ? Código flexible y mantenible

### ? Factory Pattern

**Propósito:** Crear instancias de manera centralizada.

**Beneficios:**
- ? Control de creación de objetos
- ? Configuración centralizada
- ? Fácil cambio de implementaciones

---

## ?? Ciclo de Vida Recomendado

### En ASP.NET MVC (con DI):
```
Request ? Controller ? UnitOfWork (creado) ? Repositories ? Response ? UnitOfWork (disposed)
```

**Lifetime:** `InstancePerRequest` (Autofac) o `HierarchicalLifetimeManager` (Unity) o `InRequestScope` (Ninject)

### En aplicaciones Console/Windows Forms:
```
Operación ? using(UnitOfWork) ? Repositories ? Dispose automático
```

**Lifetime:** `using` statement para dispose automático

---

## ?? Connection String

### En .NET Framework 4.7.2 (Actual):

**Ubicación:** `App.config` o `Web.config`

```xml
<connectionStrings>
  <add name="RestaurantConnection" 
       connectionString="Server=.;Database=RestaurantDB;Integrated Security=true;TrustServerCertificate=True" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

**DbContext la lee automáticamente** del constructor:
```csharp
public RestaurantDbContext() : base("name=RestaurantConnection")
```

---

### En .NET Core/5+ (Futuro):

**Ubicación:** `appsettings.json`

```json
{
  "ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=RestaurantDB;Integrated Security=true;TrustServerCertificate=True"
  }
}
```

**Uso en Startup.cs o Program.cs:**
```csharp
builder.Services.AddInfrastructure(builder.Configuration);
```

---

## ? Verificación

### Compilación:
```
? DependencyInjection.cs - SIN ERRORES
? DependencyInjection.NetCore.cs - Condicional (no compila aún)
? UnitOfWork.cs - SIN ERRORES
? Todos los Repositorios - SIN ERRORES
```

### Cobertura:
```
? Factory Methods - Implementados
? UnitOfWork - Completo
? Transacciones - Con auto-rollback
? Dispose Pattern - Correcto
? Ejemplos - Documentados
? Integración DI - Preparada
```

---

## ?? Próximos Pasos

### 1. Implementar Servicios de Dominio
- ReservaService
- MesaService
- ClienteService
- HorarioService

### 2. Crear Migraciones
```powershell
Enable-Migrations
Add-Migration InitialCreate
Update-Database
```

### 3. Seed de Datos
- Roles predefinidos
- Horarios de operación
- Mesas iniciales

### 4. Integrar con Capa de Presentación
- Controllers ASP.NET MVC
- Views Razor
- DTOs y ViewModels

---

## ?? Ejemplo Completo de Servicio

```csharp
public class ReservaService
{
private readonly IUnitOfWork _unitOfWork;

    public ReservaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }
    
    public async Task<(bool exitoso, string mensaje, int? reservaId)> CrearReservaAsync(
        int clienteId, int mesaId, DateTime fecha, TimeSpan hora, int personas)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
 {
          // 1. Validar conflictos
  bool hayConflicto = await _unitOfWork.Reservas.HayConflictoAsync(mesaId, fecha, hora);
      if (hayConflicto)
   return (false, "La mesa ya está reservada en ese horario", null);

  // 2. Validar cliente
        var cliente = await _unitOfWork.Clientes.GetByIdAsync(clienteId);
            if (cliente == null)
                return (false, "Cliente no encontrado", null);

    // 3. Validar mesa
 var mesa = await _unitOfWork.Mesas.GetByIdAsync(mesaId);
  if (mesa == null || mesa.Capacidad < personas)
                return (false, "Mesa no válida o capacidad insuficiente", null);

          // 4. Crear reserva
var reserva = new Reserva
    {
        ClienteId = clienteId,
       MesaId = mesaId,
     FechaReserva = fecha,
      HoraReserva = hora,
     NumeroPersonas = personas,
  Estado = "Confirmada",
                UsuarioId = 1 // Usuario del sistema
         };

  await _unitOfWork.Reservas.AddAsync(reserva);

            // 5. Actualizar mesa
    mesa.Estado = "Reservada";
        await _unitOfWork.Mesas.UpdateAsync(mesa);

     // 6. Confirmar
    await _unitOfWork.CommitAsync();

 return (true, "Reserva creada exitosamente", reserva.Id);
        }
  catch (Exception ex)
        {
          await _unitOfWork.RollbackAsync();
            return (false, $"Error: {ex.Message}", null);
  }
    }
}
```

**¡Dependency Injection y Unit of Work completados!** ??
