# ?? Interfaces de Repository y Unit of Work

## ? Interfaces Creadas

Todas las interfaces han sido creadas en `RestaurantReservationSystem.Domain\Repositories\`

### 1?? IRepository<T> (Genérico Base)

**Archivo:** `IRepository.cs`

Operaciones CRUD básicas para todas las entidades:

```csharp
- Task<IEnumerable<T>> GetAllAsync()          // Obtener todos los registros
- Task<T> GetByIdAsync(int id)       // Obtener por ID
- Task<IEnumerable<T>> FindAsync(predicate)       // Buscar con expresión lambda
- Task<T> AddAsync(T entity)// Agregar nuevo
- Task UpdateAsync(T entity)  // Actualizar existente
- Task DeleteAsync(T entity)       // Soft delete (IsActive = false)
- Task<int> CountAsync()      // Contar registros
```

**Restricción:** `where T : BaseEntity`

---

### 2?? IClienteRepository

**Archivo:** `IClienteRepository.cs`

Extiende `IRepository<Cliente>` con operaciones específicas:

```csharp
- Task<Cliente> GetByEmailAsync(string email)
  ? Buscar cliente por email único

- Task<Cliente> GetByTelefonoAsync(string telefono)
  ? Buscar cliente por teléfono

- Task<IEnumerable<Cliente>> GetClientesConReservasAsync(int mes, int año)
  ? Clientes que tienen reservas en un mes específico

- Task<Cliente> GetClienteFreuenteAsync()
  ? Cliente con más reservas (cliente frecuente)
```

---

### 3?? IMesaRepository

**Archivo:** `IMesaRepository.cs`

Extiende `IRepository<Mesa>` con operaciones específicas:

```csharp
- Task<IEnumerable<Mesa>> GetMesasDisponiblesAsync(DateTime fecha, TimeSpan hora, int capacidad)
  ? Mesas disponibles para una fecha, hora y capacidad específica

- Task<IEnumerable<Mesa>> GetMesasPorZonaAsync(string zona)
  ? Filtrar mesas por zona (Terraza, Interior, Ventana)

- Task<int> GetCapacidadTotalAsync()
  ? Suma de capacidad de todas las mesas activas

- Task<IEnumerable<Mesa>> GetMesasOcupadasAsync(DateTime fecha)
  ? Mesas ocupadas en una fecha específica
```

---

### 4?? IReservaRepository

**Archivo:** `IReservaRepository.cs`

Extiende `IRepository<Reserva>` con operaciones específicas:

```csharp
- Task<IEnumerable<Reserva>> GetReservasPorClienteAsync(int clienteId)
  ? Historial de reservas de un cliente

- Task<IEnumerable<Reserva>> GetReservasPorMesaAsync(int mesaId)
  ? Historial de reservas de una mesa

- Task<IEnumerable<Reserva>> GetReservasPorFechaAsync(DateTime fecha)
  ? Todas las reservas de una fecha

- Task<IEnumerable<Reserva>> GetReservasConfirmadasAsync(DateTime fecha)
  ? Solo reservas confirmadas de una fecha

- Task<bool> HayConflictoAsync(int mesaId, DateTime fecha, TimeSpan hora)
  ? Verificar si hay conflicto de horario para una mesa

- Task<IEnumerable<Reserva>> GetReservasDelMesAsync(int mes, int año)
  ? Todas las reservas de un mes completo
```

---

### 5?? IHorarioRepository

**Archivo:** `IHorarioRepository.cs`

Extiende `IRepository<Horario>` con operaciones específicas:

```csharp
- Task<Horario> GetHorarioPorDiaAsync(DayOfWeek dia)
  ? Obtener horario de un día específico (0=Domingo, 6=Sábado)

- Task<int> GetCapacidadDisponibleAsync(DayOfWeek dia)
  ? Capacidad máxima disponible para un día
```

---

### 6?? IUsuarioRepository

**Archivo:** `IUsuarioRepository.cs`

Extiende `IRepository<Usuario>` con operaciones específicas:

```csharp
- Task<Usuario> GetByEmailAsync(string email)
  ? Buscar usuario por email para login

- Task<Usuario> GetByEmailWithRolAsync(string email)
  ? Buscar usuario con su rol incluido (eager loading)

- Task<IEnumerable<Usuario>> GetUsuariosPorRolAsync(string nombreRol)
  ? Filtrar usuarios por nombre de rol (Administrador, Mesero, Cliente)
```

---

### 7?? IUnitOfWork

**Archivo:** `IUnitOfWork.cs`

Patrón Unit of Work para coordinar múltiples repositorios:

```csharp
// Propiedades - Acceso a todos los repositorios
IClienteRepository Clientes { get; }
IMesaRepository Mesas { get; }
IReservaRepository Reservas { get; }
IHorarioRepository Horarios { get; }
IUsuarioRepository Usuarios { get; }

// Métodos
- Task<int> SaveChangesAsync()
  ? Guardar todos los cambios pendientes en una transacción

- Task BeginTransactionAsync()
  ? Iniciar transacción explícita

- Task CommitAsync()
? Confirmar transacción

- Task RollbackAsync()
  ? Revertir transacción

- void Dispose()
  ? Liberar recursos (implementa IDisposable)
```

---

## ?? Ejemplo de Uso

```csharp
// Inyectar IUnitOfWork en un servicio
public class ReservaService
{
    private readonly IUnitOfWork _unitOfWork;

 public ReservaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> CrearReservaAsync(Reserva reserva)
    {
        // Verificar si hay conflicto
        bool hayConflicto = await _unitOfWork.Reservas.HayConflictoAsync(
    reserva.MesaId, reserva.FechaReserva, reserva.HoraReserva);

        if (hayConflicto)
            return false;

        // Agregar reserva
        await _unitOfWork.Reservas.AddAsync(reserva);

        // Guardar cambios
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

 public async Task<IEnumerable<Mesa>> BuscarMesasDisponiblesAsync(
        DateTime fecha, TimeSpan hora, int personas)
    {
        return await _unitOfWork.Mesas.GetMesasDisponiblesAsync(
    fecha, hora, personas);
    }
}
```

---

## ?? Próximos Pasos

### Implementación en Infrastructure Layer:

1. **Crear clases de repositorio concretas:**
   - `RestaurantReservationSystem.Infrastructure\Repositories\Repository<T>.cs`
   - `ClienteRepository.cs`
   - `MesaRepository.cs`
   - `ReservaRepository.cs`
   - `HorarioRepository.cs`
   - `UsuarioRepository.cs`

2. **Implementar UnitOfWork:**
   - `RestaurantReservationSystem.Infrastructure\Repositories\UnitOfWork.cs`
   - Inyectar `RestaurantDbContext`
   - Instanciar todos los repositorios
   - Implementar transacciones con `DbContextTransaction`

3. **Registrar en Dependency Injection** (si usas DI)

---

## ? Estado Actual

| Componente | Estado |
|------------|--------|
| IRepository<T> | ? Creado |
| IClienteRepository | ? Creado |
| IMesaRepository | ? Creado |
| IReservaRepository | ? Creado |
| IHorarioRepository | ? Creado |
| IUsuarioRepository | ? Creado |
| IUnitOfWork | ? Creado |
| Compilación | ? Sin errores |

---

## ?? Características Implementadas

? **Patrón Repository:** Abstracción de acceso a datos  
? **Patrón Unit of Work:** Coordinación de múltiples repositorios  
? **Generics con restricciones:** `where T : BaseEntity`  
? **Async/Await:** Todas las operaciones asíncronas  
? **Soft Delete:** DeleteAsync no elimina físicamente  
? **Expression Trees:** Para consultas flexibles con `FindAsync`  
? **Transacciones:** Soporte para transacciones explícitas  
? **IDisposable:** Manejo correcto de recursos  

**¡Las interfaces están completas y listas para implementar!** ??
