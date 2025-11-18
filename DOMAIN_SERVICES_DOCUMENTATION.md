# ?? Domain Services - Business Logic Layer

## ? Interfaces de Servicios Creadas

Todas las interfaces han sido creadas en `RestaurantReservationSystem.Domain\Services\`

---

## 1?? IReservaService

**Archivo:** `IReservaService.cs`

Gestiona la lógica de negocio de las reservas.

### Métodos:

#### ?? CrearReservaAsync
```csharp
Task<(bool exitoso, string mensaje, int? reservaId)> CrearReservaAsync(
    int clienteId, 
int mesaId, 
    DateTime fecha, 
    TimeSpan hora, 
    int personas, 
    string observaciones)
```

**Responsabilidades:**
- ? Validar que el cliente existe
- ? Validar que la mesa existe y está activa
- ? Verificar que no haya conflictos de horario
- ? Validar que la fecha/hora estén dentro del horario de operación
- ? Verificar que la mesa tenga capacidad suficiente
- ? Validar que el número de personas sea mayor a 0
- ? Crear la reserva con estado "Confirmada"
- ? Actualizar CreatedAt y UpdatedAt
- ? Guardar cambios en UnitOfWork

**Retorna:**
- `exitoso`: true si la reserva se creó correctamente
- `mensaje`: Descripción del resultado o error
- `reservaId`: ID de la reserva creada (null si falló)

---

#### ? CancelarReservaAsync
```csharp
Task<(bool exitoso, string mensaje)> CancelarReservaAsync(int reservaId)
```

**Responsabilidades:**
- ? Verificar que la reserva existe
- ? Validar que la reserva no esté ya cancelada
- ? Cambiar estado a "Cancelada"
- ? Liberar la mesa (cambiar estado a "Disponible")
- ? Actualizar UpdatedAt
- ? Guardar cambios

**Retorna:**
- `exitoso`: true si se canceló correctamente
- `mensaje`: Descripción del resultado o error

---

#### ?? GetReporteMesesAsync
```csharp
Task<IEnumerable<dynamic>> GetReporteMesesAsync(int mes, int año)
```

**Responsabilidades:**
- ? Obtener todas las reservas del mes especificado
- ? Incluir información de Cliente y Mesa (eager loading)
- ? Proyectar datos en objeto anónimo

**Retorna objeto con:**
```csharp
{
    fecha: DateTime,
    mesaNumero: int,
    cliente: string,
    horaReserva: TimeSpan,
    personas: int
}
```

---

#### ?? GetReservasDelDiaAsync
```csharp
Task<IEnumerable<dynamic>> GetReservasDelDiaAsync(DateTime fecha)
```

**Responsabilidades:**
- ? Obtener todas las reservas de una fecha específica
- ? Incluir información completa (Cliente, Mesa, Usuario)
- ? Ordenar por hora de reserva

---

## 2?? IMesaService

**Archivo:** `IMesaService.cs`

Gestiona la lógica de negocio de las mesas.

### Métodos:

#### ?? ObtenerMesasDisponiblesAsync
```csharp
Task<IEnumerable<dynamic>> ObtenerMesasDisponiblesAsync(
    DateTime fecha, 
  TimeSpan hora, 
    int capacidad)
```

**Responsabilidades:**
- ? Buscar mesas con capacidad >= requerida
- ? Excluir mesas con estado "Mantenimiento"
- ? Verificar que no tengan reservas conflictivas en esa fecha/hora
- ? Solo mesas con IsActive = true

**Retorna objeto con:**
```csharp
{
    mesaId: int,
    numero: int,
    capacidad: int,
    zona: string
}
```

---

#### ?? EsMesaValidaAsync
```csharp
Task<bool> EsMesaValidaAsync(int mesaId, int capacidad)
```

**Responsabilidades:**
- ? Verificar que la mesa existe
- ? Verificar que IsActive = true
- ? Verificar que capacidad >= requerida
- ? Verificar que no esté en "Mantenimiento"

---

#### ?? MarcarMesaOcupadaAsync
```csharp
Task<(bool exitoso, string mensaje)> MarcarMesaOcupadaAsync(int mesaId)
```

**Responsabilidades:**
- ? Cambiar Estado a "Ocupada"
- ? Actualizar UpdatedAt
- ? Guardar cambios

---

#### ?? LiberarMesaAsync
```csharp
Task<(bool exitoso, string mensaje)> LiberarMesaAsync(int mesaId)
```

**Responsabilidades:**
- ? Cambiar Estado a "Disponible"
- ? Actualizar UpdatedAt
- ? Guardar cambios

---

## 3?? IClienteService

**Archivo:** `IClienteService.cs`

Gestiona la lógica de negocio de los clientes.

### Métodos:

#### ?? CrearClienteAsync
```csharp
Task<(bool exitoso, string mensaje, int? clienteId)> CrearClienteAsync(
    string nombre, 
    string email, 
    string telefono, 
    string observaciones)
```

**Responsabilidades:**
- ? Validar formato de email
- ? Verificar que el email no exista (único)
- ? Validar formato de teléfono (internacional)
- ? Validar que nombre no esté vacío
- ? Crear cliente con IsActive = true
- ? Establecer CreatedAt y UpdatedAt
- ? Guardar cambios

**Retorna:**
- `exitoso`: true si se creó correctamente
- `mensaje`: Descripción del resultado o error
- `clienteId`: ID del cliente creado (null si falló)

---

#### ?? GetHistorialReservasAsync
```csharp
Task<IEnumerable<dynamic>> GetHistorialReservasAsync(int clienteId)
```

**Responsabilidades:**
- ? Obtener todas las reservas del cliente
- ? Incluir información de Mesa
- ? Ordenar por fecha descendente (más recientes primero)

**Retorna objeto con:**
```csharp
{
    fechaReserva: DateTime,
    hora: TimeSpan,
    mesa: int,  // número de mesa
    personas: int,
    estado: string
}
```

---

## 4?? IHorarioService

**Archivo:** `IHorarioService.cs`

Gestiona la lógica de negocio de horarios de operación.

### Métodos:

#### ? EstaDentroDeHorariosAsync
```csharp
Task<bool> EstaDentroDeHorariosAsync(DateTime fecha, TimeSpan hora)
```

**Responsabilidades:**
- ? Obtener horario del día de la semana (fecha.DayOfWeek)
- ? Verificar que hora >= HoraApertura
- ? Verificar que hora <= HoraCierre
- ? Retornar false si no hay horario configurado para ese día

---

#### ?? ObtenerCapacidadDisponibleAsync
```csharp
Task<int> ObtenerCapacidadDisponibleAsync(DateTime fecha, TimeSpan hora)
```

**Responsabilidades:**
- ? Obtener horario del día de la semana
- ? Retornar CapacidadMaximaDisponible del horario
- ? Considerar restricciones especiales del día

---

#### ?? GetHorariosOperacionAsync
```csharp
Task<(TimeSpan apertura, TimeSpan cierre)> GetHorariosOperacionAsync(DayOfWeek dia)
```

**Responsabilidades:**
- ? Obtener horario configurado para el día
- ? Retornar HoraApertura y HoraCierre
- ? Lanzar excepción si no hay horario para ese día

**Retorna:**
- `apertura`: Hora de apertura
- `cierre`: Hora de cierre

---

## ?? Ejemplo de Uso Completo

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
        var resultado = await _reservaService.CrearReservaAsync(
            dto.ClienteId,
       mesas.First().mesaId,
    dto.Fecha,
 dto.Hora,
            dto.Personas,
     dto.Observaciones);

        if (!resultado.exitoso)
  return BadRequest(resultado.mensaje);

        // 4. Marcar mesa como ocupada
     await _mesaService.MarcarMesaOcupadaAsync(mesas.First().mesaId);

        return Ok(new { 
            ReservaId = resultado.reservaId, 
            Mensaje = resultado.mensaje 
   });
    }

    public async Task<IActionResult> CancelarReserva(int reservaId)
    {
        var resultado = await _reservaService.CancelarReservaAsync(reservaId);

    if (!resultado.exitoso)
          return BadRequest(resultado.mensaje);

        return Ok(resultado.mensaje);
    }

    public async Task<IActionResult> ReporteMensual(int mes, int año)
    {
var reporte = await _reservaService.GetReporteMesesAsync(mes, año);
        return Ok(reporte);
    }
}
```

---

## ?? Ventajas de esta Arquitectura

### ? Separación de Responsabilidades
- **Domain Services:** Lógica de negocio compleja
- **Repositories:** Acceso a datos simple
- **Controllers:** Solo coordinación

### ? Validaciones Centralizadas
- Todas las reglas de negocio en un solo lugar
- Fácil de testear con mocks
- Reutilizable desde cualquier capa

### ? Transacciones Implícitas
- Los servicios usan UnitOfWork
- Todas las operaciones en una transacción
- Rollback automático en errores

### ? Mensajes Descriptivos
- Retorno de tuplas con `(exitoso, mensaje)`
- Fácil comunicación de errores al usuario
- IDs retornados cuando es necesario

---

## ?? Próximos Pasos

### Implementación en Infrastructure Layer:

1. **Crear implementaciones concretas:**
   - `RestaurantReservationSystem.Infrastructure\Services\ReservaService.cs`
   - `MesaService.cs`
   - `ClienteService.cs`
   - `HorarioService.cs`

2. **Inyectar dependencias:**
   ```csharp
   public ReservaService(IUnitOfWork unitOfWork)
   ```

3. **Implementar validaciones:**
   - Email con Regex
   - Teléfono con formato internacional
   - Capacidad mínima/máxima
   - Fechas futuras

4. **Registrar en DI Container** (si usas)

---

## ? Estado Actual

| Componente | Estado |
|------------|--------|
| IReservaService | ? Creado |
| IMesaService | ? Creado |
| IClienteService | ? Creado |
| IHorarioService | ? Creado |
| Compilación | ? Sin errores |
| Documentación | ? Completa |

---

## ?? Patrones Implementados

? **Domain Services:** Lógica de negocio compleja  
? **Repository Pattern:** Abstracción de datos  
? **Unit of Work:** Transacciones coordinadas  
? **Tuple Returns:** Múltiples valores de retorno  
? **Dynamic Types:** Proyecciones flexibles para reportes  
? **Async/Await:** Operaciones asíncronas  
? **Validation Pattern:** Validaciones centralizadas  

**¡Las interfaces de Domain Services están completas!** ??

---

## ?? Notas Importantes

### Sobre el uso de `dynamic`:
Los métodos de reporte retornan `IEnumerable<dynamic>` para permitir proyecciones flexibles. En la implementación, puedes usar objetos anónimos:

```csharp
return reservas.Select(r => new {
 fecha = r.FechaReserva,
    mesaNumero = r.Mesa.Numero,
    cliente = r.Cliente.Nombre,
    horaReserva = r.HoraReserva,
    personas = r.NumeroPersonas
});
```

### Sobre las Tuplas:
Las tuplas `(bool, string, int?)` proporcionan una forma limpia de retornar múltiples valores sin crear DTOs específicos para cada operación.

### Sobre Validaciones:
Las validaciones de email y teléfono se implementarán en las clases concretas usando expresiones regulares:
- Email: `^[^@\s]+@[^@\s]+\.[^@\s]+$`
- Teléfono: `^\+?[1-9]\d{1,14}$` (formato E.164)
