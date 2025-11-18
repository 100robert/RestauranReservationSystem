# ??? Implementación de Repositorios - Infrastructure Layer

## ? Repositorios Implementados

Todos los repositorios han sido implementados en `RestaurantReservationSystem.Infrastructure\Persistence\Repositories\`

---

## 1?? Repository<T> (Base Genérica)

**Archivo:** `Repository.cs`

Clase base genérica que implementa `IRepository<T>`.

### Constructor:
```csharp
public Repository(RestaurantDbContext context)
```

### Características Principales:

#### ? Filtrado Automático por IsActive
Todos los métodos de consulta (`GetAllAsync`, `FindAsync`) filtran automáticamente por `IsActive = true`.

#### ? Soft Delete
`DeleteAsync()` NO elimina físicamente, solo marca `IsActive = false`.

#### ? Timestamps Automáticos
- `AddAsync()` setea `CreatedAt` y `UpdatedAt`
- `UpdateAsync()` y `DeleteAsync()` actualizan `UpdatedAt`

#### ? Manejo de Excepciones
Todos los métodos capturan y re-lanzan excepciones con mensajes descriptivos.

### Métodos Implementados:

```csharp
? GetAllAsync() - Retorna todos los registros activos
? GetByIdAsync(id) - Busca por ID y verifica IsActive
? FindAsync(predicate) - Búsqueda con expresión lambda + filtro IsActive
? AddAsync(entity) - Agrega con timestamps
? UpdateAsync(entity) - Actualiza con timestamp
? DeleteAsync(entity) - Soft delete (IsActive = false)
? CountAsync() - Cuenta solo registros activos
```

---

## 2?? ClienteRepository

**Archivo:** `ClienteRepository.cs`

Implementa `IClienteRepository` extendiendo `Repository<Cliente>`.

### Métodos Específicos:

#### ?? GetByEmailAsync(email)
```csharp
public async Task<Cliente> GetByEmailAsync(string email)
```
- **Case-insensitive:** Usa `.ToLower()` en ambos lados
- **Filtrado:** Solo clientes activos
- **Retorna:** `null` si no encuentra o email vacío

**Ejemplo:**
```csharp
var cliente = await _unitOfWork.Clientes.GetByEmailAsync("JUAN@example.com");
// Encontrará "juan@example.com", "Juan@Example.com", etc.
```

---

#### ?? GetByTelefonoAsync(telefono)
```csharp
public async Task<Cliente> GetByTelefonoAsync(string telefono)
```
- **Búsqueda exacta** por teléfono
- **Filtrado:** Solo clientes activos

---

#### ?? GetClientesConReservasAsync(mes, año)
```csharp
public async Task<IEnumerable<Cliente>> GetClientesConReservasAsync(int mes, int año)
```
- **Include:** Carga `Reservas` (eager loading)
- **Filtrado:** Clientes que tienen al menos una reserva activa en el mes/año especificado
- **Optimización:** Usa `Any()` para verificar existencia

**Ejemplo:**
```csharp
var clientes = await _unitOfWork.Clientes.GetClientesConReservasAsync(12, 2024);
// Retorna clientes con reservas en Diciembre 2024
```

---

#### ?? GetClienteFrecuenteAsync()
```csharp
public async Task<Cliente> GetClienteFrecuenteAsync()
```
- **Lógica:** Agrupa por cliente y cuenta reservas activas
- **Ordenamiento:** Descendente por cantidad de reservas
- **Retorna:** Cliente con más reservas (o `null` si no hay)

**Implementación:**
```csharp
var clienteConMasReservas = await _dbSet
    .Include(c => c.Reservas)
    .Where(c => c.IsActive)
    .Select(c => new
    {
        Cliente = c,
        CantidadReservas = c.Reservas.Count(r => r.IsActive)
    })
    .OrderByDescending(x => x.CantidadReservas)
    .FirstOrDefaultAsync();
```

---

## 3?? MesaRepository

**Archivo:** `MesaRepository.cs`

Implementa `IMesaRepository` extendiendo `Repository<Mesa>`.

### Métodos Específicos:

#### ?? GetMesasDisponiblesAsync(fecha, hora, capacidad)
```csharp
public async Task<IEnumerable<Mesa>> GetMesasDisponiblesAsync(
    DateTime fecha, TimeSpan hora, int capacidad)
```

**Lógica Compleja:**
1. **Paso 1:** Obtiene IDs de mesas con reservas confirmadas/ocupadas en esa fecha/hora
2. **Paso 2:** Filtra mesas que:
   - ? `IsActive = true`
   - ? `Estado = "Disponible"`
   - ? `Capacidad >= capacidad solicitada`
   - ? **NO** estén en la lista de mesas reservadas

**Ejemplo:**
```csharp
var mesas = await _unitOfWork.Mesas.GetMesasDisponiblesAsync(
    new DateTime(2024, 12, 25), 
    new TimeSpan(19, 30, 0), 
    4);
// Retorna mesas disponibles para 4 personas el 25/12/2024 a las 19:30
```

---

#### ?? GetMesasPorZonaAsync(zona)
```csharp
public async Task<IEnumerable<Mesa>> GetMesasPorZonaAsync(string zona)
```
- **Filtro simple:** Por zona ("Terraza", "Interior", "Ventana")
- **Validación:** Retorna lista vacía si zona es null/vacía

---

#### ?? GetCapacidadTotalAsync()
```csharp
public async Task<int> GetCapacidadTotalAsync()
```
- **Suma:** Total de capacidad de todas las mesas activas
- **Uso:** Para estadísticas del restaurante

---

#### ?? GetMesasOcupadasAsync(fecha)
```csharp
public async Task<IEnumerable<Mesa>> GetMesasOcupadasAsync(DateTime fecha)
```

**Lógica:**
1. Obtiene mesas con reservas confirmadas/ocupadas en la fecha
2. Incluye mesas con estado "Ocupada"
3. Retorna mesas que cumplen cualquiera de las condiciones

---

## 4?? ReservaRepository

**Archivo:** `ReservaRepository.cs`

Implementa `IReservaRepository` extendiendo `Repository<Reserva>`.

### Métodos Específicos:

#### ?? GetReservasPorClienteAsync(clienteId)
```csharp
public async Task<IEnumerable<Reserva>> GetReservasPorClienteAsync(int clienteId)
```
- **Include:** Cliente y Mesa
- **Ordenamiento:** Descendente por fecha (más recientes primero)
- **Uso:** Historial del cliente

---

#### ?? GetReservasPorMesaAsync(mesaId)
```csharp
public async Task<IEnumerable<Reserva>> GetReservasPorMesaAsync(int mesaId)
```
- **Include:** Cliente y Mesa
- **Uso:** Historial de uso de una mesa

---

#### ?? GetReservasPorFechaAsync(fecha)
```csharp
public async Task<IEnumerable<Reserva>> GetReservasPorFechaAsync(DateTime fecha)
```
- **Include:** Cliente, Mesa
- **Filtrado:** Por año, mes y día (ignora hora)
- **Ordenamiento:** Por `HoraReserva` ascendente
- **Uso:** Vista diaria de reservas

---

#### ? GetReservasConfirmadasAsync(fecha)
```csharp
public async Task<IEnumerable<Reserva>> GetReservasConfirmadasAsync(DateTime fecha)
```
- **Filtro adicional:** Solo `Estado = "Confirmada"`
- **Uso:** Reservas activas del día

---

#### ?? HayConflictoAsync(mesaId, fecha, hora)
```csharp
public async Task<bool> HayConflictoAsync(int mesaId, DateTime fecha, TimeSpan hora)
```

**Lógica Crítica:**
- **Verifica:** Si existe reserva para misma mesa, fecha y hora
- **Estados considerados:** "Confirmada" u "Ocupada"
- **Retorna:** `true` si hay conflicto, `false` si está libre

**Ejemplo:**
```csharp
bool hayConflicto = await _unitOfWork.Reservas.HayConflictoAsync(5, fecha, hora);
if (hayConflicto)
    throw new Exception("La mesa ya está reservada en ese horario");
```

---

#### ?? GetReservasDelMesAsync(mes, año)
```csharp
public async Task<IEnumerable<Reserva>> GetReservasDelMesAsync(int mes, int año)
```
- **Include:** Cliente, Mesa, Usuario
- **Ordenamiento:** Por fecha y hora
- **Uso:** Reportes mensuales

---

## 5?? UsuarioRepository

**Archivo:** `UsuarioRepository.cs`

Implementa `IUsuarioRepository` extendiendo `Repository<Usuario>`.

### Métodos Específicos:

#### ?? GetByEmailAsync(email)
```csharp
public async Task<Usuario> GetByEmailAsync(string email)
```
- **Case-insensitive:** Comparación con `.ToLower()`
- **Include:** Carga `Rol` automáticamente
- **Uso:** Login/autenticación

---

#### ?? GetByEmailWithRolAsync(email)
```csharp
public async Task<Usuario> GetByEmailWithRolAsync(string email)
```
- **Idéntico a GetByEmailAsync:** Incluye Rol
- **Nota:** Mantenido por compatibilidad con interfaz

---

#### ?? GetUsuariosPorRolAsync(nombreRol)
```csharp
public async Task<IEnumerable<Usuario>> GetUsuariosPorRolAsync(string nombreRol)
```
- **Include:** Rol
- **Filtrado:** Por nombre exacto del rol
- **Ejemplo:** "Administrador", "Mesero", "Cliente"

---

#### ? AddAsync Override - Validación de Email Único
```csharp
public override async Task<Usuario> AddAsync(Usuario entity)
```

**Validación Especial:**
```csharp
var existeEmail = await _dbSet
  .AnyAsync(u => u.Email.ToLower() == entity.Email.ToLower() && u.IsActive);

if (existeEmail)
    throw new InvalidOperationException($"Ya existe un usuario con el email: {entity.Email}");
```

- **Previene duplicados:** Lanza excepción si el email ya existe
- **Case-insensitive:** Compara en minúsculas

---

## 6?? HorarioRepository

**Archivo:** `HorarioRepository.cs`

Implementa `IHorarioRepository` extendiendo `Repository<Horario>`.

### Métodos Específicos:

#### ?? GetHorarioPorDiaAsync(dia)
```csharp
public async Task<Horario> GetHorarioPorDiaAsync(DayOfWeek dia)
```
- **Filtrado:** Por `DayOfWeek` (0=Domingo, 6=Sábado)
- **Retorna:** Primer horario activo para ese día (debería ser único)

**Ejemplo:**
```csharp
var horarioLunes = await _unitOfWork.Horarios.GetHorarioPorDiaAsync(DayOfWeek.Monday);
```

---

#### ?? GetCapacidadDisponibleAsync(dia)
```csharp
public async Task<int> GetCapacidadDisponibleAsync(DayOfWeek dia)
```
- **Reutiliza:** `GetHorarioPorDiaAsync`
- **Retorna:** `CapacidadMaximaDisponible` del horario (o 0 si no existe)

---

## 7?? UnitOfWork

**Archivo:** `UnitOfWork.cs`

Implementa `IUnitOfWork` coordinando todos los repositorios.

### Propiedades (Lazy Loading):

```csharp
public IClienteRepository Clientes { get; }
public IMesaRepository Mesas { get; }
public IReservaRepository Reservas { get; }
public IHorarioRepository Horarios { get; }
public IUsuarioRepository Usuarios { get; }
```

**Patrón Lazy:** Los repositorios se instancian solo cuando se acceden por primera vez.

---

### Métodos de Transacción:

#### ?? SaveChangesAsync()
```csharp
public async Task<int> SaveChangesAsync()
```
- **Guarda todos los cambios** pendientes en el contexto
- **Retorna:** Número de registros afectados
- **Uso:** Después de operaciones de inserción/actualización/eliminación

---

#### ?? BeginTransactionAsync()
```csharp
public async Task BeginTransactionAsync()
```
- **Inicia transacción explícita** usando `DbContextTransaction`
- **Validación:** No permite transacciones anidadas

**Ejemplo:**
```csharp
await _unitOfWork.BeginTransactionAsync();
try
{
    await _unitOfWork.Reservas.AddAsync(reserva);
    await _unitOfWork.Mesas.UpdateAsync(mesa);
    await _unitOfWork.CommitAsync();
}
catch
{
    await _unitOfWork.RollbackAsync();
    throw;
}
```

---

#### ? CommitAsync()
```csharp
public async Task CommitAsync()
```
- **Confirma la transacción** y guarda cambios
- **Auto-rollback:** Si falla, revierte automáticamente
- **Limpieza:** Libera la transacción después

---

#### ? RollbackAsync()
```csharp
public async Task RollbackAsync()
```
- **Revierte todos los cambios** no confirmados
- **Libera:** Dispone la transacción

---

#### ??? Dispose()
```csharp
public void Dispose()
```
- **Implementa IDisposable** correctamente
- **Libera:** Transacción activa y contexto de base de datos
- **Patrón:** Dispose con finalización suprimida

---

## ?? Ejemplo de Uso Completo

```csharp
public class ReservaService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReservaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<(bool exitoso, string mensaje, int? reservaId)> CrearReservaAsync(
        int clienteId, int mesaId, DateTime fecha, TimeSpan hora, int personas)
    {
     await _unitOfWork.BeginTransactionAsync();
      try
     {
            // 1. Verificar conflictos
            bool hayConflicto = await _unitOfWork.Reservas.HayConflictoAsync(
           mesaId, fecha, hora);
     
            if (hayConflicto)
  return (false, "La mesa ya está reservada en ese horario", null);

         // 2. Validar cliente
     var cliente = await _unitOfWork.Clientes.GetByIdAsync(clienteId);
  if (cliente == null)
           return (false, "Cliente no encontrado", null);

     // 3. Validar mesa
         var mesa = await _unitOfWork.Mesas.GetByIdAsync(mesaId);
   if (mesa == null || mesa.Capacidad < personas)
  return (false, "Mesa no disponible o capacidad insuficiente", null);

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

            // 5. Actualizar estado de mesa
            mesa.Estado = "Reservada";
            await _unitOfWork.Mesas.UpdateAsync(mesa);

 // 6. Confirmar transacción
 await _unitOfWork.CommitAsync();

    return (true, "Reserva creada exitosamente", reserva.Id);
    }
    catch (Exception ex)
        {
       await _unitOfWork.RollbackAsync();
            return (false, $"Error al crear reserva: {ex.Message}", null);
        }
    }
}
```

---

## ??? Características de Seguridad y Calidad

### ? Transacciones ACID
- **Atomicidad:** Todo o nada
- **Consistencia:** Estado válido siempre
- **Isolation:** Sin interferencias
- **Durabilidad:** Cambios persistentes

### ? Manejo de Excepciones
- Excepciones descriptivas en cada método
- Try-catch en todas las operaciones de BD
- Mensajes contextuales con datos relevantes

### ? Validaciones
- Email único en `UsuarioRepository`
- Verificación de conflictos en `ReservaRepository`
- Validaciones de null en parámetros

### ? Optimizaciones
- **Eager Loading:** `Include()` para evitar N+1 queries
- **Proyecciones:** `.Select()` cuando solo necesitamos campos específicos
- **Lazy Loading:** Repositorios se instancian bajo demanda
- **Async/Await:** Todas las operaciones asíncronas

### ? Soft Delete
- Nunca elimina físicamente
- Fácil recuperación de datos
- Auditoría completa

---

## ?? Resumen de Implementación

| Clase | Líneas | Métodos | Estado |
|-------|--------|---------|--------|
| Repository<T> | ~150 | 7 | ? |
| ClienteRepository | ~80 | 4 | ? |
| MesaRepository | ~90 | 4 | ? |
| ReservaRepository | ~120 | 6 | ? |
| UsuarioRepository | ~90 | 4 | ? |
| HorarioRepository | ~40 | 2 | ? |
| UnitOfWork | ~150 | 9 | ? |
| **TOTAL** | **~720** | **36** | ? **100%** |

---

## ? Verificación Final

### Compilación:
```
? Sin errores
? Sin warnings
? Todas las interfaces implementadas
```

### Cobertura:
```
? IRepository<T> - 100%
? IClienteRepository - 100%
? IMesaRepository - 100%
? IReservaRepository - 100%
? IUsuarioRepository - 100%
? IHorarioRepository - 100%
? IUnitOfWork - 100%
```

---

## ?? Próximos Pasos

1. **Implementar Servicios de Dominio** (Infrastructure/Services/)
2. **Crear Migraciones** de Entity Framework
3. **Seed de Datos Iniciales** (roles, horarios, mesas)
4. **Unit Tests** para repositorios
5. **Integration Tests** con base de datos real

**¡Los repositorios están completos y listos para usar!** ??
