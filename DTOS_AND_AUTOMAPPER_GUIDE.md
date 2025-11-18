# ?? DTOs y AutoMapper - Data Transfer Objects

## ? Archivos Creados

### DTOs en `RestaurantReservationSystem.Web\DTOs\`:

1. ? **ClienteDto.cs**
2. ? **ClienteCreateDto.cs**
3. ? **MesaDto.cs**
4. ? **ReservaDto.cs**
5. ? **ReservaCreateDto.cs**
6. ? **UsuarioDto.cs**
7. ? **HorarioDto.cs**

### Mapping en `RestaurantReservationSystem.Web\Mappings\`:

8. ? **MappingProfile.cs**

---

## ?? DTOs Detallados

### 1?? ClienteDto

**Propósito:** Mostrar información de un cliente

```csharp
public class ClienteDto
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Email { get; set; }
    public string Telefono { get; set; }
    public string Observaciones { get; set; }
}
```

**Uso:**
- Listar clientes
- Mostrar detalles de cliente
- Respuestas de API

---

### 2?? ClienteCreateDto

**Propósito:** Crear nuevo cliente con validaciones

```csharp
public class ClienteCreateDto
{
    [Required(ErrorMessage = "El nombre es requerido")]
    [MinLength(3, ErrorMessage = "El nombre debe tener al menos 3 caracteres")]
    [StringLength(200, ErrorMessage = "El nombre no puede exceder 200 caracteres")]
    public string Nombre { get; set; }

    [Required(ErrorMessage = "El email es requerido")]
    [EmailAddress(ErrorMessage = "El formato del email no es válido")]
    [StringLength(255, ErrorMessage = "El email no puede exceder 255 caracteres")]
    public string Email { get; set; }

    [Required(ErrorMessage = "El teléfono es requerido")]
    [Phone(ErrorMessage = "El formato del teléfono no es válido")]
    [StringLength(20, ErrorMessage = "El teléfono no puede exceder 20 caracteres")]
    public string Telefono { get; set; }

    [StringLength(1000, ErrorMessage = "Las observaciones no pueden exceder 1000 caracteres")]
    public string Observaciones { get; set; }
}
```

**Validaciones:**
- ? Nombre: Requerido, mínimo 3 caracteres, máximo 200
- ? Email: Requerido, formato email válido, máximo 255
- ? Teléfono: Requerido, formato phone válido, máximo 20
- ? Observaciones: Opcional, máximo 1000 caracteres

**Uso:**
- Formulario de registro de cliente
- API POST /clientes

---

### 3?? MesaDto

**Propósito:** Mostrar información de una mesa

```csharp
public class MesaDto
{
    public int Id { get; set; }
    public int Numero { get; set; }
    public int Capacidad { get; set; }
    public string Zona { get; set; }
    public string Estado { get; set; }
}
```

**Estados posibles:**
- "Disponible"
- "Ocupada"
- "Reservada"
- "Mantenimiento"

**Zonas:**
- "Interior"
- "Terraza"
- "VIP"

**Uso:**
- Listar mesas disponibles
- Mostrar distribución del restaurante
- Selección de mesa en reserva

---

### 4?? ReservaDto

**Propósito:** Mostrar información completa de una reserva

```csharp
public class ReservaDto
{
    public int Id { get; set; }
    public string ClienteNombre { get; set; }  // Desnormalizado
    public int MesaNumero { get; set; }       // Desnormalizado
    public DateTime FechaReserva { get; set; }
    public TimeSpan HoraReserva { get; set; }
    public int NumeroPersonas { get; set; }
    public string Estado { get; set; }
    public string Observaciones { get; set; }
}
```

**Características:**
- ? Incluye nombre del cliente (no ID)
- ? Incluye número de mesa (no ID)
- ? Datos desnormalizados para lectura rápida

**Estados:**
- "Confirmada"
- "Cancelada"
- "Completada"
- "Ocupada"

**Uso:**
- Listar reservas del día
- Historial de reservas
- Dashboard de reservas

---

### 5?? ReservaCreateDto

**Propósito:** Crear nueva reserva con validaciones complejas

```csharp
public class ReservaCreateDto : IValidatableObject
{
    [Required(ErrorMessage = "El cliente es requerido")]
    [Display(Name = "Cliente")]
    public int ClienteId { get; set; }

    [Required(ErrorMessage = "La mesa es requerida")]
    [Display(Name = "Mesa")]
    public int MesaId { get; set; }

    [Required(ErrorMessage = "La fecha de reserva es requerida")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de Reserva")]
 public DateTime FechaReserva { get; set; }

    [Required(ErrorMessage = "La hora de reserva es requerida")]
    [DataType(DataType.Time)]
    [Display(Name = "Hora de Reserva")]
    public TimeSpan HoraReserva { get; set; }

    [Required(ErrorMessage = "El número de personas es requerido")]
  [Range(1, 20, ErrorMessage = "El número de personas debe estar entre 1 y 20")]
    [Display(Name = "Número de Personas")]
    public int NumeroPersonas { get; set; }

    [StringLength(500, ErrorMessage = "Las observaciones no pueden exceder 500 caracteres")]
    [Display(Name = "Observaciones")]
    public string Observaciones { get; set; }
}
```

**Validaciones Básicas:**
- ? ClienteId: Requerido
- ? MesaId: Requerido
- ? FechaReserva: Requerida, tipo Date
- ? HoraReserva: Requerida, tipo Time
- ? NumeroPersonas: Requerido, entre 1 y 20
- ? Observaciones: Opcional, máximo 500 caracteres

**Validaciones Personalizadas (IValidatableObject):**
```csharp
public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
{
    // Fecha debe ser hoy o futura
    if (FechaReserva.Date < DateTime.Now.Date)
    {
    yield return new ValidationResult(
 "La fecha de reserva debe ser hoy o en el futuro",
   new[] { nameof(FechaReserva) });
    }

    // Número de personas > 0
  if (NumeroPersonas <= 0)
    {
      yield return new ValidationResult(
            "El número de personas debe ser mayor a cero",
         new[] { nameof(NumeroPersonas) });
    }
}
```

**Uso:**
- Formulario de nueva reserva
- API POST /reservas
- Validación antes de llamar al servicio

---

### 6?? UsuarioDto

**Propósito:** Mostrar información de un usuario

```csharp
public class UsuarioDto
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; }
    public string Email { get; set; }
    public string Telefono { get; set; }
    public string RolNombre { get; set; }  // Desnormalizado
}
```

**Características:**
- ? Incluye nombre del rol (no ID)
- ? No expone PasswordHash (seguridad)

**Uso:**
- Listar usuarios del sistema
- Perfil de usuario
- Gestión de usuarios

---

### 7?? HorarioDto

**Propósito:** Mostrar horarios de operación

```csharp
public class HorarioDto
{
    public int Id { get; set; }
    public TimeSpan HoraApertura { get; set; }
    public TimeSpan HoraCierre { get; set; }
  public int CapacidadMaximaDisponible { get; set; }
    public string Dia { get; set; }  // "Monday", "Tuesday", etc.
}
```

**Características:**
- ? Dia como string (fácil de mostrar en UI)
- ? TimeSpan para horas

**Uso:**
- Mostrar horarios del restaurante
- Validación de disponibilidad
- Configuración de horarios

---

## ??? MappingProfile (AutoMapper)

### Configuración Completa:

```csharp
public class MappingProfile : Profile
{
    public MappingProfile()
    {
 // Cliente Mappings
   CreateMap<Cliente, ClienteDto>().ReverseMap();
        CreateMap<Cliente, ClienteCreateDto>().ReverseMap();

        // Mesa Mappings
      CreateMap<Mesa, MesaDto>().ReverseMap();

   // Reserva Mappings
    CreateMap<Reserva, ReservaDto>()
  .ForMember(dest => dest.ClienteNombre, 
      opt => opt.MapFrom(src => src.Cliente.Nombre))
            .ForMember(dest => dest.MesaNumero, 
   opt => opt.MapFrom(src => src.Mesa.Numero));

        CreateMap<Reserva, ReservaCreateDto>().ReverseMap();

        // Usuario Mappings
        CreateMap<Usuario, UsuarioDto>()
       .ForMember(dest => dest.RolNombre, 
      opt => opt.MapFrom(src => src.Rol.Nombre));

        // Horario Mappings
        CreateMap<Horario, HorarioDto>()
      .ForMember(dest => dest.Dia, 
    opt => opt.MapFrom(src => src.Dia.ToString()));
    }
}
```

---

### Mapeos Especiales:

#### 1. ReservaDto - Desnormalización

**Problema:** ReservaDto necesita nombre del cliente y número de mesa, no sus IDs.

**Solución:**
```csharp
CreateMap<Reserva, ReservaDto>()
    .ForMember(dest => dest.ClienteNombre, 
      opt => opt.MapFrom(src => src.Cliente.Nombre))
    .ForMember(dest => dest.MesaNumero, 
        opt => opt.MapFrom(src => src.Mesa.Numero));
```

**Beneficios:**
- ? UI más simple (muestra nombres, no IDs)
- ? Menos consultas necesarias
- ? Mejor experiencia de usuario

---

#### 2. UsuarioDto - Exposición Selectiva

**Problema:** Usuario tiene PasswordHash que NO debe exponerse.

**Solución:**
```csharp
CreateMap<Usuario, UsuarioDto>()
    .ForMember(dest => dest.RolNombre, 
        opt => opt.MapFrom(src => src.Rol.Nombre));
```

**Seguridad:**
- ? PasswordHash nunca llega al cliente
- ? Solo propiedades seguras en el DTO
- ? Nombre de rol en lugar de ID

---

#### 3. HorarioDto - Conversión de Enum

**Problema:** DayOfWeek es enum, pero UI necesita string.

**Solución:**
```csharp
CreateMap<Horario, HorarioDto>()
    .ForMember(dest => dest.Dia, 
   opt => opt.MapFrom(src => src.Dia.ToString()));
```

**Resultado:**
- Enum `DayOfWeek.Monday` ? String `"Monday"`
- Fácil de mostrar en UI
- Fácil de localizar si es necesario

---

## ?? Configuración de AutoMapper

### En Program.cs (.NET 9):

```csharp
using AutoMapper;
using RestaurantReservationSystem.Web.Mappings;

var builder = WebApplication.CreateBuilder(args);

// Agregar AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// O escanear todo el assembly
// builder.Services.AddAutoMapper(typeof(Program).Assembly);

var app = builder.Build();
```

---

### En Startup.cs (.NET Framework - Si se migra):

```csharp
public void ConfigureServices(IServiceCollection services)
{
    services.AddAutoMapper(typeof(MappingProfile));
}
```

---

## ?? Ejemplos de Uso

### En un Controller:

```csharp
public class ClientesController : Controller
{
    private readonly IClienteService _clienteService;
    private readonly IMapper _mapper;

    public ClientesController(IClienteService clienteService, IMapper mapper)
    {
  _clienteService = clienteService;
  _mapper = mapper;
    }

    // GET: /Clientes
    public async Task<IActionResult> Index()
    {
        var clientes = await _unitOfWork.Clientes.GetAllAsync();
        var clientesDto = _mapper.Map<IEnumerable<ClienteDto>>(clientes);
        return View(clientesDto);
    }

// POST: /Clientes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClienteCreateDto dto)
    {
 if (!ModelState.IsValid)
            return View(dto);

        var cliente = _mapper.Map<Cliente>(dto);
     var (exitoso, mensaje, clienteId) = await _clienteService.CrearClienteAsync(
            cliente.Nombre, cliente.Email, cliente.Telefono, cliente.Observaciones);

        if (!exitoso)
        {
         ModelState.AddModelError("", mensaje);
  return View(dto);
     }

        TempData["Success"] = mensaje;
 return RedirectToAction(nameof(Index));
  }
}
```

---

### En un API Controller:

```csharp
[ApiController]
[Route("api/[controller]")]
public class ReservasApiController : ControllerBase
{
    private readonly IReservaService _reservaService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    // GET: api/reservas
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReservaDto>>> GetAll()
    {
 var reservas = await _unitOfWork.Reservas.GetAllAsync();
        var reservasDto = _mapper.Map<IEnumerable<ReservaDto>>(reservas);
    return Ok(reservasDto);
    }

    // POST: api/reservas
    [HttpPost]
    public async Task<ActionResult<ReservaDto>> Create([FromBody] ReservaCreateDto dto)
 {
        if (!ModelState.IsValid)
      return BadRequest(ModelState);

        var (exitoso, mensaje, reservaId) = await _reservaService.CrearReservaAsync(
  dto.ClienteId, dto.MesaId, dto.FechaReserva, 
            dto.HoraReserva, dto.NumeroPersonas, dto.Observaciones);

        if (!exitoso)
     return BadRequest(new { error = mensaje });

        var reserva = await _unitOfWork.Reservas.GetByIdAsync(reservaId.Value);
        var reservaDto = _mapper.Map<ReservaDto>(reserva);

  return CreatedAtAction(nameof(GetById), new { id = reservaId }, reservaDto);
    }

  // GET: api/reservas/5
    [HttpGet("{id}")]
 public async Task<ActionResult<ReservaDto>> GetById(int id)
    {
        var reserva = await _unitOfWork.Reservas.GetByIdAsync(id);
        
   if (reserva == null)
 return NotFound();

        var reservaDto = _mapper.Map<ReservaDto>(reserva);
        return Ok(reservaDto);
    }
}
```

---

## ??? Validaciones en Acción

### Lado del Servidor (ASP.NET MVC):

```csharp
[HttpPost]
public async Task<IActionResult> CrearReserva(ReservaCreateDto dto)
{
    // ModelState automáticamente valida:
    // - [Required]
    // - [Range]
    // - [DataType]
    // - [StringLength]
    // - IValidatableObject.Validate()

    if (!ModelState.IsValid)
    {
     // Retornar vista con errores
     return View(dto);
    }

    // Continuar con lógica de negocio
    // ...
}
```

---

### Lado del Cliente (JavaScript):

```html
<form asp-action="CrearReserva" method="post">
    <div class="form-group">
        <label asp-for="FechaReserva"></label>
        <input asp-for="FechaReserva" class="form-control" />
<span asp-validation-for="FechaReserva" class="text-danger"></span>
    </div>

    <div class="form-group">
  <label asp-for="NumeroPersonas"></label>
  <input asp-for="NumeroPersonas" class="form-control" type="number" min="1" max="20" />
        <span asp-validation-for="NumeroPersonas" class="text-danger"></span>
    </div>

    <button type="submit" class="btn btn-primary">Crear Reserva</button>
</form>

@section Scripts {
    @{await Html.RenderPartialAsync("_ValidationScriptsPartial");}
}
```

---

## ?? Resumen de Validaciones

| DTO | Validaciones | Total |
|-----|--------------|-------|
| ClienteCreateDto | Required(3), MinLength(1), StringLength(4), EmailAddress(1), Phone(1) | 10 |
| ReservaCreateDto | Required(5), Range(1), StringLength(1), DataType(2), Custom(2) | 11 |
| Otros DTOs | Sin validaciones (solo lectura) | 0 |

---

## ? Checklist de Implementación

### DTOs:
- ? ClienteDto - Lectura
- ? ClienteCreateDto - Escritura con validaciones
- ? MesaDto - Lectura
- ? ReservaDto - Lectura con desnormalización
- ? ReservaCreateDto - Escritura con validaciones complejas
- ? UsuarioDto - Lectura sin PasswordHash
- ? HorarioDto - Lectura con enum como string

### Mapping:
- ? MappingProfile creado
- ? Mapeos simples (ReverseMap)
- ? Mapeos complejos (ForMember)
- ? Desnormalizaciones configuradas

### Paquetes:
- ? AutoMapper instalado
- ? AutoMapper.Extensions.Microsoft.DependencyInjection instalado

### Validaciones:
- ? DataAnnotations en DTOs
- ? IValidatableObject para lógica compleja
- ? Mensajes de error descriptivos
- ? Display names configurados

---

## ?? Próximos Pasos

1. **Configurar AutoMapper en Program.cs/Startup.cs**
2. **Crear Controllers usando los DTOs**
3. **Crear Views con validaciones**
4. **Agregar pruebas de validación**
5. **Documentar API con Swagger** (si es API)

---

## ?? Mejores Prácticas Implementadas

? **Separación de responsabilidades:** DTOs diferentes para lectura/escritura  
? **Validación en capas:** DataAnnotations + IValidatableObject  
? **Seguridad:** No exponer datos sensibles (PasswordHash)  
? **Desnormalización:** Datos listos para UI  
? **Nombres descriptivos:** Clear intent en cada DTO  
? **Mensajes de error:** Específicos y útiles  
? **Reutilización:** AutoMapper para mapeos consistentes  

**¡DTOs y AutoMapper completados y listos para usar!** ??
