# ?? Implementación de Domain Services - Business Logic Layer

## ? Servicios Implementados

Todos los servicios han sido implementados en `RestaurantReservationSystem.Infrastructure\Services\`

---

## 1?? ReservaService

**Archivo:** `ReservaService.cs`

Implementa `IReservaService` con toda la lógica de negocio para gestionar reservas.

### Constructor:
```csharp
public ReservaService(IUnitOfWork unitOfWork, IHorarioService horarioService)
```

**Dependencias:**
- `IUnitOfWork` - Acceso a repositorios
- `IHorarioService` - Validación de horarios

---

### Métodos Implementados:

#### ?? CrearReservaAsync

```csharp
public async Task<(bool exitoso, string mensaje, int? reservaId)> CrearReservaAsync(
int clienteId, int mesaId, DateTime fecha, TimeSpan hora, int personas, string observaciones)
```

**Validaciones Implementadas:**

1. ? **Número de personas** > 0
2. ? **Fecha** debe ser hoy o futura
3. ? **Cliente existe** y está activo
4. ? **Mesa existe** y está activa
5. ? **Capacidad de mesa** >= personas solicitadas
6. ? **Mesa NO está en mantenimiento**
7. ? **Hora dentro del horario** de operación (usa `IHorarioService`)
8. ? **NO hay conflicto** con otra reserva (usa `HayConflictoAsync`)

**Flujo de Ejecución:**

```plaintext
1. Validar personas > 0
2. Validar fecha >= hoy
3. Buscar Cliente por ID
4. Buscar Mesa por ID
5. Validar capacidad de mesa
6. Validar estado de mesa != "Mantenimiento"
7. Validar horario con HorarioService
8. Verificar conflictos con otras reservas
9. Iniciar transacción
10. Crear reserva con Estado="Confirmada"
11. Actualizar Mesa.Estado = "Reservada"
12. Commit transacción
13. Retornar (true, mensaje, reservaId)
```

**Retornos Posibles:**

| Condición | Retorno |
|-----------|---------|
| Éxito | `(true, "Reserva creada exitosamente", reservaId)` |
| Personas <= 0 | `(false, "El número de personas debe ser mayor a cero", null)` |
| Fecha pasada | `(false, "La fecha de reserva debe ser hoy o en el futuro", null)` |
| Cliente no existe | `(false, "El cliente no existe o está inactivo", null)` |
| Mesa no existe | `(false, "La mesa no existe o está inactiva", null)` |
| Capacidad insuficiente | `(false, "La mesa solo tiene capacidad para X personas", null)` |
| Mesa en mantenimiento | `(false, "La mesa está en mantenimiento...", null)` |
| Fuera de horario | `(false, "La hora solicitada está fuera del horario...", null)` |
| Conflicto | `(false, "La mesa ya está reservada en ese horario", null)` |

**Ejemplo de Uso:**

```csharp
var (exitoso, mensaje, reservaId) = await _reservaService.CrearReservaAsync(
    clienteId: 5,
    mesaId: 10,
    fecha: new DateTime(2024, 12, 25),
    hora: new TimeSpan(19, 30, 0),
    personas: 4,
    observaciones: "Celebración de Navidad"
);

if (exitoso)
{
    Console.WriteLine($"Reserva #{reservaId} creada: {mensaje}");
}
else
{
    Console.WriteLine($"Error: {mensaje}");
}
```

---

#### ? CancelarReservaAsync

```csharp
public async Task<(bool exitoso, string mensaje)> CancelarReservaAsync(int reservaId)
```

**Validaciones Implementadas:**

1. ? **Reserva existe**
2. ? **NO está ya cancelada**
3. ? **NO está completada**

**Flujo de Ejecución:**

```plaintext
1. Buscar reserva por ID
2. Validar que existe
3. Validar Estado != "Cancelada"
4. Validar Estado != "Completada"
5. Iniciar transacción
6. Cambiar Estado = "Cancelada"
7. Cambiar IsActive = false
8. Actualizar UpdatedAt
9. Liberar Mesa (Estado = "Disponible")
10. Commit transacción
11. Retornar (true, mensaje)
```

**Características:**
- ? **Soft Delete** - Marca `IsActive = false` en lugar de eliminar
- ? **Libera la mesa** automáticamente
- ? **Transaccional** - Rollback automático en error

**Retornos Posibles:**

| Condición | Retorno |
|-----------|---------|
| Éxito | `(true, "Reserva cancelada exitosamente")` |
| No existe | `(false, "La reserva no existe o ya fue eliminada")` |
| Ya cancelada | `(false, "La reserva ya fue cancelada anteriormente")` |
| Ya completada | `(false, "No se puede cancelar una reserva que ya fue completada")` |

---

#### ?? GetReporteMesesAsync

```csharp
public async Task<IEnumerable<dynamic>> GetReporteMesesAsync(int mes, int año)
```

**Funcionalidad:**
- Obtiene todas las reservas del mes/año especificado
- Incluye datos relacionados: Cliente, Mesa, Usuario
- Retorna objetos dinámicos con información consolidada

**Estructura del Objeto Retornado:**

```csharp
{
    fecha: DateTime,     // Fecha de la reserva
 mesaNumero: int,    // Número de mesa
    cliente: string,      // Nombre del cliente
    horaReserva: TimeSpan,    // Hora de la reserva
    personas: int,     // Número de personas
    estado: string,           // Estado de la reserva
    zona: string,         // Zona de la mesa
  usuario: string       // Usuario que creó la reserva
}
```

**Ejemplo de Uso:**

```csharp
var reporte = await _reservaService.GetReporteMesesAsync(12, 2024);

foreach (var reserva in reporte)
{
    Console.WriteLine($"{reserva.fecha:dd/MM} - Mesa {reserva.mesaNumero} - {reserva.cliente}");
}
```

---

#### ?? GetReservasDelDiaAsync

```csharp
public async Task<IEnumerable<dynamic>> GetReservasDelDiaAsync(DateTime fecha)
```

**Funcionalidad:**
- Obtiene todas las reservas de una fecha específica
- Incluye información detallada de cliente y mesa
- Ordenadas por hora

**Estructura del Objeto Retornado:**

```csharp
{
    reservaId: int,
    fecha: DateTime,
    hora: TimeSpan,
    mesaNumero: int,
    mesaZona: string,
    cliente: string,
    clienteTelefono: string,
    personas: int,
    estado: string,
    observaciones: string
}
```

---

## 2?? MesaService

**Archivo:** `MesaService.cs`

Implementa `IMesaService` para gestionar disponibilidad y estado de mesas.

### Constructor:
```csharp
public MesaService(IUnitOfWork unitOfWork)
```

---

### Métodos Implementados:

#### ?? ObtenerMesasDisponiblesAsync

```csharp
public async Task<IEnumerable<dynamic>> ObtenerMesasDisponiblesAsync(
    DateTime fecha, TimeSpan hora, int capacidad)
```

**Funcionalidad:**
- Usa `IMesaRepository.GetMesasDisponiblesAsync()`
- Filtra mesas disponibles sin conflictos
- Retorna información esencial de cada mesa

**Validaciones:**
- ? Capacidad > 0

**Estructura del Objeto Retornado:**

```csharp
{
    mesaId: int,
    numero: int,
    capacidad: int,
    zona: string,
    estado: string
}
```

**Ejemplo:**

```csharp
var mesas = await _mesaService.ObtenerMesasDisponiblesAsync(
    new DateTime(2024, 12, 25),
    new TimeSpan(19, 30, 0),
    4
);

foreach (var mesa in mesas)
{
    Console.WriteLine($"Mesa {mesa.numero} - Zona: {mesa.zona} - Cap: {mesa.capacidad}");
}
```

---

#### ?? EsMesaValidaAsync

```csharp
public async Task<bool> EsMesaValidaAsync(int mesaId, int capacidad)
```

**Validaciones:**
1. ? Capacidad > 0
2. ? Mesa existe
3. ? Mesa está activa (`IsActive = true`)
4. ? Mesa NO está en mantenimiento
5. ? Capacidad de mesa >= capacidad requerida

**Retorna:**
- `true` - Mesa válida para la capacidad solicitada
- `false` - Mesa no válida por cualquier razón

---

#### ?? MarcarMesaOcupadaAsync

```csharp
public async Task<(bool exitoso, string mensaje)> MarcarMesaOcupadaAsync(int mesaId)
```

**Funcionalidad:**
- Cambia el estado de "Disponible" ? "Ocupada"

**Validaciones:**
1. ? Mesa existe
2. ? Estado actual != "Ocupada"
3. ? Estado actual != "Mantenimiento"

**Flujo:**
```plaintext
1. Buscar mesa por ID
2. Validar existe
3. Validar estado actual
4. Cambiar Estado = "Ocupada"
5. Actualizar UpdatedAt
6. Guardar cambios
```

**Retornos:**

| Condición | Retorno |
|-----------|---------|
| Éxito | `(true, "Mesa marcada como ocupada exitosamente")` |
| No existe | `(false, "La mesa no existe o está inactiva")` |
| Ya ocupada | `(false, "La mesa ya está ocupada")` |
| En mantenimiento | `(false, "La mesa está en mantenimiento...")` |

---

#### ?? LiberarMesaAsync

```csharp
public async Task<(bool exitoso, string mensaje)> LiberarMesaAsync(int mesaId)
```

**Funcionalidad:**
- Cambia el estado de "Ocupada" ? "Disponible"

**Validaciones:**
1. ? Mesa existe
2. ? Estado actual != "Disponible"
3. ? Estado actual != "Mantenimiento"

**Retornos:**

| Condición | Retorno |
|-----------|---------|
| Éxito | `(true, "Mesa liberada exitosamente")` |
| No existe | `(false, "La mesa no existe o está inactiva")` |
| Ya disponible | `(false, "La mesa ya está disponible")` |
| En mantenimiento | `(false, "La mesa está en mantenimiento...")` |

---

## 3?? ClienteService

**Archivo:** `ClienteService.cs`

Implementa `IClienteService` para gestionar clientes con validaciones de formato.

### Constructor:
```csharp
public ClienteService(IUnitOfWork unitOfWork)
```

---

### Métodos Implementados:

#### ?? CrearClienteAsync

```csharp
public async Task<(bool exitoso, string mensaje, int? clienteId)> CrearClienteAsync(
    string nombre, string email, string telefono, string observaciones)
```

**Validaciones Implementadas:**

1. ? **Nombre no vacío** y mínimo 3 caracteres
2. ? **Email requerido**
3. ? **Formato de email válido** (regex: `^[^@\s]+@[^@\s]+\.[^@\s]+$`)
4. ? **Email único** - NO existe otro cliente con ese email
5. ? **Formato de teléfono válido** (formato E.164: `+51987654321`)

**Expresiones Regulares:**

```csharp
// Email
@"^[^@\s]+@[^@\s]+\.[^@\s]+$"

// Teléfono (formato internacional E.164)
@"^\+?[1-9]\d{1,14}$"
```

**Flujo de Ejecución:**

```plaintext
1. Validar nombre no vacío y longitud >= 3
2. Validar email no vacío
3. Validar formato de email con regex
4. Buscar si ya existe cliente con ese email
5. Si teléfono proporcionado, validar formato
6. Crear cliente con datos limpios (.Trim(), .ToLower())
7. Guardar en base de datos
8. Retornar (true, mensaje, clienteId)
```

**Características:**
- ? **Normalización** - Email en minúsculas, datos con `.Trim()`
- ? **Case-insensitive** - Email comparado en minúsculas
- ? **Teléfono opcional** - Solo valida si se proporciona

**Retornos:**

| Condición | Retorno |
|-----------|---------|
| Éxito | `(true, "Cliente creado exitosamente", clienteId)` |
| Nombre vacío | `(false, "El nombre del cliente es requerido", null)` |
| Nombre corto | `(false, "El nombre debe tener al menos 3 caracteres", null)` |
| Email vacío | `(false, "El email es requerido", null)` |
| Email inválido | `(false, "El formato del email no es válido", null)` |
| Email duplicado | `(false, "Ya existe un cliente registrado con ese email", null)` |
| Teléfono inválido | `(false, "El formato del teléfono no es válido...", null)` |

**Ejemplo:**

```csharp
var (exitoso, mensaje, clienteId) = await _clienteService.CrearClienteAsync(
    nombre: "Juan Pérez",
    email: "juan@example.com",
telefono: "+51987654321",
    observaciones: "Cliente frecuente"
);

if (exitoso)
{
    Console.WriteLine($"Cliente #{clienteId} creado: {mensaje}");
}
```

---

#### ?? GetHistorialReservasAsync

```csharp
public async Task<IEnumerable<dynamic>> GetHistorialReservasAsync(int clienteId)
```

**Funcionalidad:**
- Obtiene todas las reservas del cliente
- Incluye información de Mesa
- Ordenadas por fecha descendente (más recientes primero)

**Validación:**
- ? Cliente existe

**Estructura del Objeto Retornado:**

```csharp
{
    reservaId: int,
    fechaReserva: DateTime,
    hora: TimeSpan,
    mesa: int,  // Número de mesa
    zona: string,
 personas: int,
    estado: string,
    observaciones: string,
    fechaCreacion: DateTime
}
```

**Ejemplo:**

```csharp
var historial = await _clienteService.GetHistorialReservasAsync(5);

foreach (var reserva in historial)
{
  Console.WriteLine($"{reserva.fechaReserva:dd/MM/yyyy} - Mesa {reserva.mesa} - {reserva.estado}");
}
```

---

## 4?? HorarioService

**Archivo:** `HorarioService.cs`

Implementa `IHorarioService` para validar horarios de operación.

### Constructor:
```csharp
public HorarioService(IUnitOfWork unitOfWork)
```

---

### Métodos Implementados:

#### ? EstaDentroDeHorariosAsync

```csharp
public async Task<bool> EstaDentroDeHorariosAsync(DateTime fecha, TimeSpan hora)
```

**Funcionalidad:**
- Obtiene el `DayOfWeek` de la fecha
- Busca el horario configurado para ese día
- Valida que la hora esté entre `HoraApertura` y `HoraCierre`

**Lógica:**

```csharp
if (horario == null)
    return false;  // Restaurante no opera ese día

if (hora < horario.HoraApertura)
    return false;  // Antes de abrir

if (hora > horario.HoraCierre)
    return false;  // Después de cerrar

return true;  // Dentro del horario
```

**Retorna:**
- `true` - Hora está dentro del horario de operación
- `false` - Hora fuera de horario o día cerrado

**Ejemplo:**

```csharp
bool dentroDeHorario = await _horarioService.EstaDentroDeHorariosAsync(
    new DateTime(2024, 12, 25),  // Navidad
    new TimeSpan(14, 30, 0) // 2:30 PM
);

if (!dentroDeHorario)
{
    Console.WriteLine("El restaurante está cerrado en ese horario");
}
```

---

#### ?? ObtenerCapacidadDisponibleAsync

```csharp
public async Task<int> ObtenerCapacidadDisponibleAsync(DateTime fecha, TimeSpan hora)
```

**Funcionalidad:**
- Primero valida si está dentro de horarios
- Si está cerrado, retorna 0
- Si está abierto, retorna `CapacidadMaximaDisponible` del horario

**Uso:**
- Para validar si el restaurante puede aceptar más reservas
- Límite de capacidad por día/hora

---

#### ?? GetHorariosOperacionAsync

```csharp
public async Task<(TimeSpan apertura, TimeSpan cierre)> GetHorariosOperacionAsync(DayOfWeek dia)
```

**Funcionalidad:**
- Obtiene los horarios de apertura y cierre para un día específico
- Lanza excepción si no hay horario configurado

**Retorna:**
- Tupla `(HoraApertura, HoraCierre)`

**Ejemplo:**

```csharp
var (apertura, cierre) = await _horarioService.GetHorariosOperacionAsync(DayOfWeek.Monday);

Console.WriteLine($"Lunes: {apertura} - {cierre}");
// Output: Lunes: 11:00:00 - 22:00:00
```

---

## ?? Ejemplo de Uso Completo

### Flujo Completo de Reserva:

```csharp
public class ReservaController
{
    private readonly IReservaService _reservaService;
    private readonly IMesaService _mesaService;
    private readonly IClienteService _clienteService;
    private readonly IHorarioService _horarioService;

    public async Task<IActionResult> CrearReserva(ReservaDto dto)
    {
        // 1. Validar horarios
        bool dentroDeHorario = await _horarioService.EstaDentroDeHorariosAsync(
          dto.Fecha, dto.Hora);
        
    if (!dentroDeHorario)
    return BadRequest("Fuera del horario de atención");

        // 2. Buscar mesas disponibles
   var mesas = await _mesaService.ObtenerMesasDisponiblesAsync(
            dto.Fecha, dto.Hora, dto.Personas);

        if (!mesas.Any())
       return NotFound("No hay mesas disponibles");

   // 3. Crear reserva
        var (exitoso, mensaje, reservaId) = await _reservaService.CrearReservaAsync(
   dto.ClienteId,
    mesas.First().mesaId,
 dto.Fecha,
            dto.Hora,
  dto.Personas,
            dto.Observaciones);

    if (!exitoso)
            return BadRequest(mensaje);

        return Ok(new { ReservaId = reservaId, Mensaje = mensaje });
    }
}
```

---

## ?? Resumen de Implementación

| Servicio | Métodos | Validaciones | Transacciones | Estado |
|----------|---------|--------------|---------------|--------|
| ReservaService | 4 | 8+ | ? | ? 100% |
| MesaService | 4 | 5+ | ? | ? 100% |
| ClienteService | 2 | 5+ | ? | ? 100% |
| HorarioService | 3 | 2+ | ? | ? 100% |

---

## ? Características Implementadas

### ??? Validaciones:
- ? Formato de email (regex)
- ? Formato de teléfono internacional (E.164)
- ? Unicidad de emails
- ? Capacidad de mesas
- ? Conflictos de horario
- ? Horarios de operación
- ? Estados de reserva
- ? Fechas futuras

### ?? Transacciones:
- ? ReservaService usa transacciones explícitas
- ? Auto-rollback en errores
- ? Operaciones atómicas (todo o nada)

### ?? Manejo de Errores:
- ? Try-catch en todos los métodos
- ? Mensajes descriptivos
- ? Excepciones con contexto

### ?? Lógica de Negocio:
- ? Soft delete en cancelaciones
- ? Liberación automática de mesas
- ? Normalización de datos (Trim, ToLower)
- ? Validaciones en cascada

---

## ? Verificación Final

```
? Compilación: SIN ERRORES
? ReservaService: Completo con 4 métodos
? MesaService: Completo con 4 métodos
? ClienteService: Completo con 2 métodos
? HorarioService: Completo con 3 métodos
? Validaciones: Implementadas
? Transacciones: Implementadas
? Manejo de Errores: Completo
```

**¡Todos los Domain Services están implementados y listos para usar!** ??
