# ?? ClientesController - Documentación Completa

## ? Controller Creado

**Ubicación:** `RestaurantReservationSystem.Web\Controllers\ClientesController.cs`

---

## ?? Métodos Implementados

### 1. Index (GET) - Lista de Clientes con Paginación

```csharp
public async Task<IActionResult> Index(int? page)
```

**Funcionalidad:**
- ? Obtiene todos los clientes activos
- ? Mapea a `ClienteDto`
- ? **Paginación:** 10 clientes por página
- ? Manejo de errores con página vacía

**Parámetros:**
- `page` (opcional): Número de página (default: 1)

**Retorna:**
- Vista con `IPagedList<ClienteDto>`

**Ejemplo de URL:**
```
/Clientes
/Clientes?page=1
/Clientes?page=2
```

---

### 2. Create (GET) - Formulario de Nuevo Cliente

```csharp
public IActionResult Create()
```

**Funcionalidad:**
- ? Retorna vista con `ClienteCreateDto` vacío
- ? Formulario listo para llenar

**Retorna:**
- Vista con modelo vacío

---

### 3. Create (POST) - Guardar Nuevo Cliente

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(ClienteCreateDto dto)
```

**Funcionalidad:**
- ? Valida `ModelState`
- ? Llama a `IClienteService.CrearClienteAsync()`
- ? Muestra mensaje de éxito/error con `TempData`
- ? Redirecciona a `Index`

**Validaciones:**
- Required: Nombre, Email, Teléfono
- MinLength(3): Nombre
- EmailAddress: Email
- Phone: Teléfono

**Flujo:**
```
Usuario llena formulario
   ?
Valida ModelState
   ?
Llama ClienteService.CrearClienteAsync()
 ?
Si exitoso ? TempData["success"] + RedirectToAction("Index")
Si falla ? TempData["error"] + RedirectToAction("Index")
```

---

### 4. Edit (GET) - Formulario de Edición

```csharp
public async Task<IActionResult> Edit(int id)
```

**Funcionalidad:**
- ? Obtiene cliente por ID
- ? Verifica que exista
- ? Mapea a `ClienteCreateDto`
- ? Retorna vista pre-llenada

**Validaciones:**
- Si no existe ? `NotFound()`

**Retorna:**
- Vista con `ClienteCreateDto` pre-llenado

---

### 5. Edit (POST) - Guardar Cambios

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, ClienteCreateDto dto)
```

**Funcionalidad:**
- ? Valida `ModelState`
- ? Obtiene cliente original
- ? Actualiza propiedades: Nombre, Email, Teléfono, Observaciones
- ? Actualiza `UpdatedAt`
- ? Guarda con `UpdateAsync()` y `SaveChangesAsync()`

**Propiedades actualizadas:**
```csharp
cliente.Nombre = dto.Nombre;
cliente.Email = dto.Email;
cliente.Telefono = dto.Telefono;
cliente.Observaciones = dto.Observaciones;
cliente.UpdatedAt = DateTime.Now;
```

---

### 6. Delete (GET) - Confirmación de Eliminación

```csharp
public async Task<IActionResult> Delete(int id)
```

**Funcionalidad:**
- ? Obtiene cliente por ID
- ? Verifica que exista
- ? Muestra vista de confirmación

**Retorna:**
- Vista de confirmación con `ClienteDto`

---

### 7. DeleteConfirmed (POST) - Eliminar Cliente

```csharp
[HttpPost, ActionName("Delete")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(int id)
```

**Funcionalidad:**
- ? **Soft Delete:** Marca `IsActive = false` (NO elimina físicamente)
- ? Llama a `DeleteAsync()`
- ? Guarda cambios
- ? Redirecciona con mensaje de éxito

**Importante:**
- NO elimina el registro de la BD
- Solo marca como inactivo
- Preserva integridad referencial

---

### 8. Details (GET) - Detalles del Cliente (BONUS)

```csharp
public async Task<IActionResult> Details(int id)
```

**Funcionalidad:**
- ? Muestra información completa del cliente
- ? Incluye historial de reservas
- ? Usa `IClienteService.GetHistorialReservasAsync()`

**ViewBag:**
- `Historial`: Lista de reservas del cliente

---

## ?? Características Implementadas

### ? Inyección de Dependencias:
```csharp
private readonly IUnitOfWork _unitOfWork;
private readonly IClienteService _clienteService;
private readonly IMapper _mapper;
private readonly ILogger<ClientesController> _logger;
```

### ? Paginación con X.PagedList:
```csharp
var pagedClientes = clientesDto.ToPagedList(pageNumber, pageSize);
```

### ? Logging:
```csharp
_logger.LogError(ex, "Error al crear cliente");
```

### ? TempData para Mensajes:
```csharp
TempData["success"] = "Cliente creado exitosamente";
TempData["error"] = "Error al crear cliente";
```

### ? Validación AntiForgery:
```csharp
[ValidateAntiForgeryToken]
```

### ? Manejo de Excepciones:
```csharp
try { /* ... */ }
catch (Exception ex) 
{ 
    _logger.LogError(ex, "..."); 
    TempData["error"] = "..."; 
}
```

### ? AutoMapper:
```csharp
var clientesDto = _mapper.Map<IEnumerable<ClienteDto>>(clientes);
```

---

## ?? Vistas Necesarias

Ahora necesitas crear las vistas en `Views\Clientes\`:

### 1. Index.cshtml - Lista con Paginación

```cshtml
@model X.PagedList.IPagedList<RestaurantReservationSystem.Web.DTOs.ClienteDto>
@using X.PagedList.Mvc.Core

@{
ViewData["Title"] = "Clientes";
}

<div class="container mt-4">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <h2>Lista de Clientes</h2>
     <a asp-action="Create" class="btn btn-primary">
            <i class="fas fa-plus"></i> Nuevo Cliente
   </a>
    </div>

    @if (TempData["success"] != null)
    {
        <div class="alert alert-success alert-dismissible fade show" role="alert">
        @TempData["success"]
   <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </div>
    }

    @if (TempData["error"] != null)
    {
    <div class="alert alert-danger alert-dismissible fade show" role="alert">
            @TempData["error"]
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    </div>
    }

    <div class="card">
  <div class="card-body">
   <table class="table table-striped table-hover">
  <thead>
          <tr>
               <th>ID</th>
     <th>Nombre</th>
       <th>Email</th>
    <th>Teléfono</th>
      <th>Observaciones</th>
          <th>Acciones</th>
            </tr>
  </thead>
       <tbody>
     @if (Model != null && Model.Any())
    {
             @foreach (var item in Model)
               {
         <tr>
              <td>@item.Id</td>
     <td>@item.Nombre</td>
       <td>@item.Email</td>
      <td>@item.Telefono</td>
<td>@(item.Observaciones ?? "-")</td>
     <td>
            <a asp-action="Details" asp-route-id="@item.Id" class="btn btn-sm btn-info">
       <i class="fas fa-eye"></i>
       </a>
<a asp-action="Edit" asp-route-id="@item.Id" class="btn btn-sm btn-warning">
       <i class="fas fa-edit"></i>
         </a>
          <a asp-action="Delete" asp-route-id="@item.Id" class="btn btn-sm btn-danger">
        <i class="fas fa-trash"></i>
  </a>
      </td>
                </tr>
         }
    }
              else
            {
     <tr>
   <td colspan="6" class="text-center">No hay clientes registrados</td>
                </tr>
         }
          </tbody>
   </table>

            @* Paginación *@
            @if (Model != null && Model.PageCount > 1)
            {
         <nav>
      @Html.PagedListPager(Model, page => Url.Action("Index", new { page }), 
   new X.PagedList.Mvc.Common.PagedListRenderOptions
    {
             LiElementClasses = new[] { "page-item" },
     PageClasses = new[] { "page-link" },
     UlElementClasses = new[] { "pagination", "justify-content-center" }
    })
        </nav>
            }
    </div>
    </div>
</div>
```

---

### 2. Create.cshtml - Formulario de Nuevo Cliente

```cshtml
@model RestaurantReservationSystem.Web.DTOs.ClienteCreateDto

@{
    ViewData["Title"] = "Nuevo Cliente";
}

<div class="container mt-4">
    <h2>Nuevo Cliente</h2>

    <div class="card">
        <div class="card-body">
     <form asp-action="Create" method="post">
    <div asp-validation-summary="ModelOnly" class="text-danger"></div>

                <div class="mb-3">
    <label asp-for="Nombre" class="form-label"></label>
        <input asp-for="Nombre" class="form-control" />
         <span asp-validation-for="Nombre" class="text-danger"></span>
          </div>

        <div class="mb-3">
        <label asp-for="Email" class="form-label"></label>
   <input asp-for="Email" type="email" class="form-control" />
 <span asp-validation-for="Email" class="text-danger"></span>
     </div>

    <div class="mb-3">
       <label asp-for="Telefono" class="form-label"></label>
           <input asp-for="Telefono" type="tel" class="form-control" placeholder="+51987654321" />
 <span asp-validation-for="Telefono" class="text-danger"></span>
       <small class="form-text text-muted">Formato: +51987654321</small>
                </div>

       <div class="mb-3">
<label asp-for="Observaciones" class="form-label"></label>
<textarea asp-for="Observaciones" class="form-control" rows="3"></textarea>
             <span asp-validation-for="Observaciones" class="text-danger"></span>
       </div>

    <div class="d-flex gap-2">
       <button type="submit" class="btn btn-primary">
           <i class="fas fa-save"></i> Guardar
            </button>
       <a asp-action="Index" class="btn btn-secondary">
   <i class="fas fa-arrow-left"></i> Cancelar
         </a>
    </div>
      </form>
        </div>
    </div>
</div>

@section Scripts {
    @{await Html.RenderPartialAsync("_ValidationScriptsPartial");}
}
```

---

### 3. Edit.cshtml - Formulario de Edición

```cshtml
@model RestaurantReservationSystem.Web.DTOs.ClienteCreateDto

@{
    ViewData["Title"] = "Editar Cliente";
}

<div class="container mt-4">
    <h2>Editar Cliente</h2>

    <div class="card">
  <div class="card-body">
 <form asp-action="Edit" method="post">
    <div asp-validation-summary="ModelOnly" class="text-danger"></div>

       <div class="mb-3">
 <label asp-for="Nombre" class="form-label"></label>
           <input asp-for="Nombre" class="form-control" />
       <span asp-validation-for="Nombre" class="text-danger"></span>
  </div>

       <div class="mb-3">
             <label asp-for="Email" class="form-label"></label>
     <input asp-for="Email" type="email" class="form-control" />
  <span asp-validation-for="Email" class="text-danger"></span>
       </div>

      <div class="mb-3">
               <label asp-for="Telefono" class="form-label"></label>
        <input asp-for="Telefono" type="tel" class="form-control" />
     <span asp-validation-for="Telefono" class="text-danger"></span>
 </div>

     <div class="mb-3">
 <label asp-for="Observaciones" class="form-label"></label>
           <textarea asp-for="Observaciones" class="form-control" rows="3"></textarea>
        <span asp-validation-for="Observaciones" class="text-danger"></span>
                </div>

                <div class="d-flex gap-2">
         <button type="submit" class="btn btn-primary">
            <i class="fas fa-save"></i> Actualizar
    </button>
           <a asp-action="Index" class="btn btn-secondary">
         <i class="fas fa-arrow-left"></i> Cancelar
      </a>
  </div>
            </form>
        </div>
    </div>
</div>

@section Scripts {
    @{await Html.RenderPartialAsync("_ValidationScriptsPartial");}
}
```

---

### 4. Delete.cshtml - Confirmación de Eliminación

```cshtml
@model RestaurantReservationSystem.Web.DTOs.ClienteDto

@{
    ViewData["Title"] = "Eliminar Cliente";
}

<div class="container mt-4">
    <h2 class="text-danger">Eliminar Cliente</h2>

    <div class="alert alert-warning">
        <i class="fas fa-exclamation-triangle"></i>
        ¿Está seguro que desea eliminar este cliente?
    </div>

    <div class="card">
        <div class="card-body">
     <dl class="row">
                <dt class="col-sm-3">ID</dt>
    <dd class="col-sm-9">@Model.Id</dd>

     <dt class="col-sm-3">Nombre</dt>
          <dd class="col-sm-9">@Model.Nombre</dd>

      <dt class="col-sm-3">Email</dt>
    <dd class="col-sm-9">@Model.Email</dd>

           <dt class="col-sm-3">Teléfono</dt>
          <dd class="col-sm-9">@Model.Telefono</dd>

       <dt class="col-sm-3">Observaciones</dt>
      <dd class="col-sm-9">@(Model.Observaciones ?? "-")</dd>
     </dl>

            <form asp-action="Delete" method="post">
    <input type="hidden" asp-for="Id" />
  <div class="d-flex gap-2">
     <button type="submit" class="btn btn-danger">
       <i class="fas fa-trash"></i> Confirmar Eliminación
         </button>
     <a asp-action="Index" class="btn btn-secondary">
      <i class="fas fa-arrow-left"></i> Cancelar
     </a>
         </div>
        </form>
      </div>
    </div>
</div>
```

---

### 5. Details.cshtml - Detalles del Cliente

```cshtml
@model RestaurantReservationSystem.Web.DTOs.ClienteDto

@{
    ViewData["Title"] = "Detalles del Cliente";
    var historial = ViewBag.Historial as IEnumerable<dynamic>;
}

<div class="container mt-4">
    <h2>Detalles del Cliente</h2>

    <div class="card mb-4">
        <div class="card-header">
       <h5>Información Personal</h5>
        </div>
     <div class="card-body">
            <dl class="row">
         <dt class="col-sm-3">ID</dt>
      <dd class="col-sm-9">@Model.Id</dd>

                <dt class="col-sm-3">Nombre</dt>
                <dd class="col-sm-9">@Model.Nombre</dd>

      <dt class="col-sm-3">Email</dt>
              <dd class="col-sm-9">@Model.Email</dd>

<dt class="col-sm-3">Teléfono</dt>
       <dd class="col-sm-9">@Model.Telefono</dd>

      <dt class="col-sm-3">Observaciones</dt>
  <dd class="col-sm-9">@(Model.Observaciones ?? "-")</dd>
          </dl>
  </div>
    </div>

  @* Historial de Reservas *@
    @if (historial != null && historial.Any())
    {
   <div class="card">
  <div class="card-header">
   <h5>Historial de Reservas</h5>
            </div>
            <div class="card-body">
        <table class="table table-striped">
<thead>
       <tr>
  <th>Fecha</th>
       <th>Hora</th>
       <th>Mesa</th>
              <th>Personas</th>
            <th>Estado</th>
              </tr>
         </thead>
        <tbody>
         @foreach (var reserva in historial)
        {
         <tr>
       <td>@reserva.fechaReserva.ToString("dd/MM/yyyy")</td>
              <td>@reserva.hora</td>
           <td>Mesa @reserva.mesa</td>
          <td>@reserva.personas</td>
         <td>
<span class="badge bg-@(reserva.estado == "Confirmada" ? "success" : reserva.estado == "Cancelada" ? "danger" : "info")">
   @reserva.estado
          </span>
         </td>
           </tr>
       }
   </tbody>
                </table>
      </div>
        </div>
    }
    else
    {
    <div class="alert alert-info">
            <i class="fas fa-info-circle"></i> Este cliente no tiene reservas registradas.
        </div>
 }

    <div class="mt-3">
        <a asp-action="Edit" asp-route-id="@Model.Id" class="btn btn-warning">
            <i class="fas fa-edit"></i> Editar
        </a>
        <a asp-action="Index" class="btn btn-secondary">
        <i class="fas fa-arrow-left"></i> Volver
        </a>
    </div>
</div>
```

---

## ?? Resumen de Funcionalidades

| Acción | Método HTTP | Validación | Paginación | Logging | TempData |
|--------|-------------|------------|------------|---------|----------|
| Index | GET | ? | ? | ? | ? |
| Create (GET) | GET | ? | ? | ? | ? |
| Create (POST) | POST | ? | ? | ? | ? |
| Edit (GET) | GET | ? | ? | ? | ? |
| Edit (POST) | POST | ? | ? | ? | ? |
| Delete (GET) | GET | ? | ? | ? | ? |
| Delete (POST) | POST | ? | ? | ? | ? |
| Details | GET | ? | ? | ? | ? |

---

## ? Checklist de Implementación

- ? Controller creado con DI
- ? Paginación implementada (X.PagedList)
- ? Validaciones con ModelState
- ? AutoMapper para DTOs
- ? Logging en todas las acciones
- ? TempData para mensajes
- ? AntiForgery tokens
- ? Manejo de excepciones
- ? Soft delete implementado
- ? Bonus: Método Details con historial

---

**¡El ClientesController está completo y listo para usar!** ??

Ahora solo necesitas crear las vistas `.cshtml` en la carpeta `Views\Clientes\`.
