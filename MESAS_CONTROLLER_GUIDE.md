# ?? MesasController - Documentación Completa

## ? Controller Creado

**Ubicación:** `RestaurantReservationSystem.Web\Controllers\MesasController.cs`

---

## ?? Métodos Implementados

### 1. Index (GET) - Lista de Mesas con Filtro y Paginación

```csharp
public async Task<IActionResult> Index(int? page, string? zona)
```

**Funcionalidad:**
- ? **Filtrado por zona** (opcional)
- ? **Paginación:** 10 mesas por página
- ? Si `zona` != null ? `GetMesasPorZonaAsync(zona)`
- ? Si `zona` == null ? `GetAllAsync()`
- ? ViewBag con zonas disponibles

**Parámetros:**
- `page` (opcional): Número de página
- `zona` (opcional): "Interior", "Terraza", "Ventana", "VIP"

**Ejemplo de URLs:**
```
/Mesas
/Mesas?zona=Interior
/Mesas?zona=Terraza&page=2
```

**ViewBag:**
- `Zonas`: Lista de zonas disponibles
- `ZonaActual`: Zona filtrada o "Todas"

---

### 2. Create (GET) - Formulario de Nueva Mesa

```csharp
public IActionResult Create()
```

**Funcionalidad:**
- ? Retorna vista con `MesaDto` vacío
- ? ViewBag con zonas posibles: ["Interior", "Terraza", "Ventana", "VIP"]
- ? ViewBag con estados posibles: ["Disponible", "Ocupada", "Reservada", "Mantenimiento"]

**ViewBag:**
- `Zonas`: ["Interior", "Terraza", "Ventana", "VIP"]
- `Estados`: ["Disponible", "Ocupada", "Reservada", "Mantenimiento"]

---

### 3. Create (POST) - Guardar Nueva Mesa

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(MesaDto dto)
```

**Funcionalidad:**
- ? Valida `ModelState`
- ? **Valida número único:** Verifica que no exista otra mesa con el mismo número
- ? **Valida capacidad > 0**
- ? Crea nueva mesa con timestamps
- ? `AddAsync()` + `SaveChangesAsync()`

**Validaciones Especiales:**
```csharp
// 1. Número único
var mesasExistentes = await _unitOfWork.Mesas.GetAllAsync();
if (mesasExistentes.Any(m => m.Numero == dto.Numero))
{
    ModelState.AddModelError("Numero", "Ya existe una mesa con ese número");
    return View(dto);
}

// 2. Capacidad > 0
if (dto.Capacidad <= 0)
{
    ModelState.AddModelError("Capacidad", "La capacidad debe ser mayor a cero");
    return View(dto);
}
```

---

### 4. Edit (GET) - Formulario de Edición

```csharp
public async Task<IActionResult> Edit(int id)
```

**Funcionalidad:**
- ? Obtiene mesa por ID
- ? Mapea a `MesaDto`
- ? ViewBag con zonas y estados

**ViewBag:**
- `Zonas`: Lista de zonas
- `Estados`: Lista de estados

---

### 5. Edit (POST) - Guardar Cambios

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, MesaDto dto)
```

**Funcionalidad:**
- ? Valida `ModelState`
- ? Valida número único (excepto la mesa actual)
- ? Valida capacidad > 0
- ? Actualiza propiedades: Numero, Capacidad, Zona, Estado
- ? Actualiza `UpdatedAt`

**Validación de número único (excepto actual):**
```csharp
if (mesasExistentes.Any(m => m.Numero == dto.Numero && m.Id != id))
{
    ModelState.AddModelError("Numero", "Ya existe otra mesa con ese número");
}
```

---

### 6. Delete (GET) - Confirmación de Eliminación

```csharp
public async Task<IActionResult> Delete(int id)
```

**Funcionalidad:**
- ? Obtiene mesa
- ? Muestra vista de confirmación

---

### 7. DeleteConfirmed (POST) - Eliminar Mesa

```csharp
[HttpPost, ActionName("Delete")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(int id)
```

**Funcionalidad:**
- ? **Soft Delete:** Marca `IsActive = false`
- ? `DeleteAsync()` + `SaveChangesAsync()`

---

### 8. CambiarEstado (POST/AJAX) - Cambiar Estado Dinámicamente

```csharp
[HttpPost]
public async Task<IActionResult> CambiarEstado(int id, string nuevoEstado)
```

**Funcionalidad:**
- ? Cambia estado de la mesa sin recargar página
- ? Valida que el estado sea válido
- ? Retorna JSON para AJAX

**Validación:**
```csharp
if (!Estados.Contains(nuevoEstado))
{
  return Json(new { exitoso = false, mensaje = "Estado no válido" });
}
```

**Respuesta JSON:**
```json
{
  "exitoso": true,
  "mensaje": "Estado cambiado a Disponible exitosamente",
  "nuevoEstado": "Disponible"
}
```

**Uso con AJAX:**
```javascript
$.post('/Mesas/CambiarEstado', { id: 5, nuevoEstado: 'Disponible' }, function(data) {
 if (data.exitoso) {
alert(data.mensaje);
    }
});
```

---

### 9. Details (GET) - Detalles de Mesa (BONUS)

```csharp
public async Task<IActionResult> Details(int id)
```

**Funcionalidad:**
- ? Muestra información completa de la mesa
- ? Incluye **lista de reservas** asociadas
- ? Usa `GetReservasPorMesaAsync()`

**ViewBag:**
- `Reservas`: Lista de reservas de la mesa

---

## ?? Características Implementadas

### ? Constantes para Dropdown:
```csharp
private readonly List<string> Zonas = new() { "Interior", "Terraza", "Ventana", "VIP" };
private readonly List<string> Estados = new() { "Disponible", "Ocupada", "Reservada", "Mantenimiento" };
```

### ? Filtrado Dinámico:
```csharp
if (!string.IsNullOrWhiteSpace(zona))
    mesas = await _unitOfWork.Mesas.GetMesasPorZonaAsync(zona);
else
    mesas = await _unitOfWork.Mesas.GetAllAsync();
```

### ? Paginación:
```csharp
var pagedMesas = mesasDto.ToPagedList(pageNumber, 10);
```

### ? Validaciones Personalizadas:
- Número de mesa único
- Capacidad > 0
- Estado válido

### ? AJAX Support:
```csharp
return Json(new { exitoso = true, mensaje = "...", nuevoEstado = "..." });
```

### ? Logging Completo:
```csharp
_logger.LogInformation($"Estado de Mesa {mesa.Numero} cambiado a {nuevoEstado}");
_logger.LogError(ex, "Error al crear mesa");
```

### ? TempData:
```csharp
TempData["success"] = "Mesa creada exitosamente";
TempData["error"] = "Error al crear mesa";
```

---

## ?? Vistas Necesarias

### 1. Index.cshtml - Lista con Filtro y Paginación

```cshtml
@model X.PagedList.IPagedList<RestaurantReservationSystem.Web.DTOs.MesaDto>
@using X.PagedList.Mvc.Core

@{
    ViewData["Title"] = "Mesas";
    var zonas = ViewBag.Zonas as List<string>;
    var zonaActual = ViewBag.ZonaActual as string;
}

<div class="container mt-4">
 <div class="d-flex justify-content-between align-items-center mb-4">
      <h2>Lista de Mesas</h2>
    <a asp-action="Create" class="btn btn-primary">
      <i class="fas fa-plus"></i> Nueva Mesa
 </a>
  </div>

 @* Mensajes TempData *@
    @if (TempData["success"] != null)
    {
    <div class="alert alert-success alert-dismissible fade show">
   @TempData["success"]
    <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </div>
    }

    @if (TempData["error"] != null)
    {
  <div class="alert alert-danger alert-dismissible fade show">
   @TempData["error"]
    <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
      </div>
    }

@* Filtro por Zona *@
    <div class="card mb-4">
        <div class="card-body">
            <form method="get" class="row g-3">
         <div class="col-md-6">
      <label class="form-label">Filtrar por Zona</label>
            <select name="zona" class="form-select" onchange="this.form.submit()">
  <option value="">Todas las zonas</option>
   @foreach (var z in zonas)
      {
      <option value="@z" selected="@(z == zonaActual)">@z</option>
   }
         </select>
      </div>
         <div class="col-md-6 d-flex align-items-end">
        <a asp-action="Index" class="btn btn-secondary">
 <i class="fas fa-redo"></i> Limpiar Filtro
    </a>
                </div>
        </form>
        </div>
    </div>

    @* Tabla de Mesas *@
    <div class="card">
   <div class="card-body">
       <table class="table table-striped table-hover">
    <thead>
  <tr>
        <th>Número</th>
<th>Capacidad</th>
     <th>Zona</th>
          <th>Estado</th>
       <th>Acciones</th>
        </tr>
         </thead>
     <tbody>
        @if (Model != null && Model.Any())
         {
        @foreach (var item in Model)
       {
           <tr>
               <td><strong>Mesa @item.Numero</strong></td>
   <td>@item.Capacidad personas</td>
     <td><span class="badge bg-info">@item.Zona</span></td>
     <td>
        <span class="badge bg-@GetEstadoClass(item.Estado)">
    @item.Estado
       </span>
     </td>
       <td>
        <div class="btn-group" role="group">
   <a asp-action="Details" asp-route-id="@item.Id" class="btn btn-sm btn-info">
          <i class="fas fa-eye"></i>
    </a>
           <a asp-action="Edit" asp-route-id="@item.Id" class="btn btn-sm btn-warning">
              <i class="fas fa-edit"></i>
</a>
    <a asp-action="Delete" asp-route-id="@item.Id" class="btn btn-sm btn-danger">
         <i class="fas fa-trash"></i>
    </a>
 </div>
    </td>
        </tr>
   }
         }
   else
        {
             <tr>
             <td colspan="5" class="text-center">No hay mesas registradas</td>
                </tr>
                }
      </tbody>
            </table>

 @* Paginación *@
            @if (Model != null && Model.PageCount > 1)
    {
    <nav>
     @Html.PagedListPager(Model, page => Url.Action("Index", new { page, zona = zonaActual != "Todas" ? zonaActual : null }), 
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

@functions {
    string GetEstadoClass(string estado)
    {
        return estado switch
     {
   "Disponible" => "success",
       "Ocupada" => "danger",
    "Reservada" => "warning",
    "Mantenimiento" => "secondary",
            _ => "info"
  };
    }
}
```

---

### 2. Create.cshtml - Formulario de Nueva Mesa

```cshtml
@model RestaurantReservationSystem.Web.DTOs.MesaDto

@{
    ViewData["Title"] = "Nueva Mesa";
    var zonas = ViewBag.Zonas as List<string>;
    var estados = ViewBag.Estados as List<string>;
}

<div class="container mt-4">
    <h2>Nueva Mesa</h2>

    <div class="card">
        <div class="card-body">
          <form asp-action="Create" method="post">
   <div asp-validation-summary="ModelOnly" class="text-danger mb-3"></div>

 <div class="row">
        <div class="col-md-6 mb-3">
             <label for="Numero" class="form-label">Número de Mesa *</label>
      <input asp-for="Numero" type="number" class="form-control" min="1" />
         <span asp-validation-for="Numero" class="text-danger"></span>
        </div>

<div class="col-md-6 mb-3">
      <label for="Capacidad" class="form-label">Capacidad (personas) *</label>
   <input asp-for="Capacidad" type="number" class="form-control" min="1" max="20" />
         <span asp-validation-for="Capacidad" class="text-danger"></span>
         </div>
   </div>

       <div class="row">
           <div class="col-md-6 mb-3">
   <label for="Zona" class="form-label">Zona *</label>
            <select asp-for="Zona" class="form-select">
        <option value="">Seleccione una zona</option>
        @foreach (var zona in zonas)
     {
     <option value="@zona">@zona</option>
        }
         </select>
 <span asp-validation-for="Zona" class="text-danger"></span>
  </div>

                    <div class="col-md-6 mb-3">
     <label for="Estado" class="form-label">Estado *</label>
       <select asp-for="Estado" class="form-select">
 @foreach (var estado in estados)
        {
    <option value="@estado">@estado</option>
     }
     </select>
     <span asp-validation-for="Estado" class="text-danger"></span>
          </div>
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
@model RestaurantReservationSystem.Web.DTOs.MesaDto

@{
    ViewData["Title"] = "Editar Mesa";
    var zonas = ViewBag.Zonas as List<string>;
    var estados = ViewBag.Estados as List<string>;
}

<div class="container mt-4">
    <h2>Editar Mesa #@Model.Numero</h2>

    <div class="card">
      <div class="card-body">
 <form asp-action="Edit" method="post">
  <input type="hidden" asp-for="Id" />
     <div asp-validation-summary="ModelOnly" class="text-danger mb-3"></div>

       <div class="row">
    <div class="col-md-6 mb-3">
      <label for="Numero" class="form-label">Número de Mesa *</label>
       <input asp-for="Numero" type="number" class="form-control" min="1" />
 <span asp-validation-for="Numero" class="text-danger"></span>
     </div>

     <div class="col-md-6 mb-3">
    <label for="Capacidad" class="form-label">Capacidad (personas) *</label>
      <input asp-for="Capacidad" type="number" class="form-control" min="1" max="20" />
   <span asp-validation-for="Capacidad" class="text-danger"></span>
        </div>
     </div>

  <div class="row">
           <div class="col-md-6 mb-3">
   <label for="Zona" class="form-label">Zona *</label>
                <select asp-for="Zona" class="form-select">
           @foreach (var zona in zonas)
    {
     <option value="@zona" selected="@(zona == Model.Zona)">@zona</option>
            }
    </select>
        <span asp-validation-for="Zona" class="text-danger"></span>
           </div>

        <div class="col-md-6 mb-3">
        <label for="Estado" class="form-label">Estado *</label>
        <select asp-for="Estado" class="form-select">
    @foreach (var estado in estados)
{
     <option value="@estado" selected="@(estado == Model.Estado)">@estado</option>
  }
          </select>
   <span asp-validation-for="Estado" class="text-danger"></span>
        </div>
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

### 4. Delete.cshtml - Confirmación

```cshtml
@model RestaurantReservationSystem.Web.DTOs.MesaDto

@{
    ViewData["Title"] = "Eliminar Mesa";
}

<div class="container mt-4">
    <h2 class="text-danger">Eliminar Mesa</h2>

    <div class="alert alert-warning">
        <i class="fas fa-exclamation-triangle"></i>
        ¿Está seguro que desea eliminar esta mesa?
    </div>

    <div class="card">
        <div class="card-body">
<dl class="row">
      <dt class="col-sm-3">Número</dt>
              <dd class="col-sm-9">Mesa @Model.Numero</dd>

   <dt class="col-sm-3">Capacidad</dt>
      <dd class="col-sm-9">@Model.Capacidad personas</dd>

 <dt class="col-sm-3">Zona</dt>
     <dd class="col-sm-9">@Model.Zona</dd>

           <dt class="col-sm-3">Estado</dt>
    <dd class="col-sm-9">@Model.Estado</dd>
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

### 5. Details.cshtml - Detalles con Reservas

```cshtml
@model RestaurantReservationSystem.Web.DTOs.MesaDto

@{
    ViewData["Title"] = "Detalles de Mesa";
    var reservas = ViewBag.Reservas as IEnumerable<RestaurantReservationSystem.Web.DTOs.ReservaDto>;
}

<div class="container mt-4">
    <h2>Detalles de Mesa #@Model.Numero</h2>

    <div class="card mb-4">
        <div class="card-header">
     <h5>Información de la Mesa</h5>
        </div>
     <div class="card-body">
       <div class="row">
    <div class="col-md-6">
     <dl class="row">
          <dt class="col-sm-4">Número:</dt>
             <dd class="col-sm-8"><strong>Mesa @Model.Numero</strong></dd>

 <dt class="col-sm-4">Capacidad:</dt>
               <dd class="col-sm-8">@Model.Capacidad personas</dd>
    </dl>
         </div>
 <div class="col-md-6">
    <dl class="row">
   <dt class="col-sm-4">Zona:</dt>
             <dd class="col-sm-8"><span class="badge bg-info">@Model.Zona</span></dd>

       <dt class="col-sm-4">Estado:</dt>
      <dd class="col-sm-8"><span class="badge bg-@GetEstadoClass(Model.Estado)">@Model.Estado</span></dd>
         </dl>
                </div>
        </div>

            @* Botón AJAX para cambiar estado *@
            <div class="mt-3">
       <label class="form-label">Cambiar Estado:</label>
   <div class="btn-group" role="group">
           <button type="button" class="btn btn-sm btn-success" onclick="cambiarEstado(@Model.Id, 'Disponible')">Disponible</button>
      <button type="button" class="btn btn-sm btn-danger" onclick="cambiarEstado(@Model.Id, 'Ocupada')">Ocupada</button>
   <button type="button" class="btn btn-sm btn-warning" onclick="cambiarEstado(@Model.Id, 'Reservada')">Reservada</button>
  <button type="button" class="btn btn-sm btn-secondary" onclick="cambiarEstado(@Model.Id, 'Mantenimiento')">Mantenimiento</button>
                </div>
</div>
 </div>
    </div>

  @* Historial de Reservas *@
    @if (reservas != null && reservas.Any())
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
           <th>Cliente</th>
           <th>Personas</th>
<th>Estado</th>
         </tr>
           </thead>
  <tbody>
       @foreach (var reserva in reservas)
            {
           <tr>
  <td>@reserva.FechaReserva.ToString("dd/MM/yyyy")</td>
           <td>@reserva.HoraReserva</td>
             <td>@reserva.ClienteNombre</td>
             <td>@reserva.NumeroPersonas</td>
    <td><span class="badge bg-info">@reserva.Estado</span></td>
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
            <i class="fas fa-info-circle"></i> Esta mesa no tiene reservas registradas.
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

@section Scripts {
    <script>
        function cambiarEstado(mesaId, nuevoEstado) {
        if (confirm(`¿Cambiar estado a ${nuevoEstado}?`)) {
      $.post('@Url.Action("CambiarEstado")', { id: mesaId, nuevoEstado: nuevoEstado })
         .done(function(data) {
    if (data.exitoso) {
         alert(data.mensaje);
         location.reload();
        } else {
alert('Error: ' + data.mensaje);
              }
           })
             .fail(function() {
   alert('Error al cambiar el estado');
           });
            }
  }
    </script>
}

@functions {
    string GetEstadoClass(string estado)
    {
  return estado switch
        {
       "Disponible" => "success",
         "Ocupada" => "danger",
            "Reservada" => "warning",
     "Mantenimiento" => "secondary",
            _ => "info"
        };
    }
}
```

---

## ?? Resumen de Funcionalidades

| Acción | Método | Filtro | Paginación | Validación | AJAX |
|--------|--------|--------|------------|------------|------|
| Index | GET | ? Zona | ? 10/pág | ? | ? |
| Create (GET) | GET | ? | ? | ? | ? |
| Create (POST) | POST | ? | ? | ? Único + Capacidad | ? |
| Edit (GET) | GET | ? | ? | ? | ? |
| Edit (POST) | POST | ? | ? | ? Único + Capacidad | ? |
| Delete (GET) | GET | ? | ? | ? | ? |
| Delete (POST) | POST | ? | ? | ? | ? |
| CambiarEstado | POST | ? | ? | ? Estado válido | ? JSON |
| Details | GET | ? | ? | ? | ? |

---

## ? Checklist

- ? Controller creado con DI
- ? Filtrado por zona
- ? Paginación (10 por página)
- ? Validación de número único
- ? Validación de capacidad > 0
- ? ViewBag con zonas y estados
- ? AJAX para cambiar estado
- ? Soft delete
- ? Logging completo
- ? TempData para mensajes
- ? Bonus: Details con reservas

---

**¡MesasController completado!** ??
