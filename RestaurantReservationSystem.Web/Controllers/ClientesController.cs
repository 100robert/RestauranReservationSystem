using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantReservationSystem.Domain.Repositories;
using RestaurantReservationSystem.Domain.Services;
using RestaurantReservationSystem.Web.DTOs;
using X.PagedList;
using X.PagedList.Extensions;

namespace RestaurantReservationSystem.Web.Controllers
{
    [Authorize] // Requiere autenticación
    public class ClientesController : Controller
    {
   private readonly IUnitOfWork _unitOfWork;
        private readonly IClienteService _clienteService;
        private readonly IMapper _mapper;
        private readonly ILogger<ClientesController> _logger;

        public ClientesController(
      IUnitOfWork unitOfWork,
 IClienteService clienteService,
            IMapper mapper,
      ILogger<ClientesController> logger)
        {
     _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _clienteService = clienteService ?? throw new ArgumentNullException(nameof(clienteService));
   _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
     _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // GET: Clientes
        [Authorize(Roles = "Administrador,Mesero")] // ambos pueden listar
        public async Task<IActionResult> Index(int? page)
        {
          try
            {
    int pageNumber = page ?? 1;
            int pageSize = 10;

      var clientes = await _unitOfWork.Clientes.GetAllAsync();
      var clientesDto = _mapper.Map<IEnumerable<ClienteDto>>(clientes);

       var pagedClientes = clientesDto.ToPagedList(pageNumber, pageSize);

      return View(pagedClientes);
    }
  catch (Exception ex)
            {
_logger.LogError(ex, "Error al obtener la lista de clientes");
                TempData["error"] = "Error al cargar la lista de clientes";
  return View(new List<ClienteDto>().ToPagedList(1, 10));
          }
        }

        // GET: Clientes/Create
     [Authorize(Roles = "Administrador")] // solo admin crea
     public IActionResult Create()
        {
       return View(new ClienteCreateDto());
        }

        // POST: Clientes/Create
   [HttpPost]
        [Authorize(Roles = "Administrador")] // solo admin crea
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClienteCreateDto dto)
    {
         try
{
                if (!ModelState.IsValid)
                {
         return View(dto);
    }

      var (exitoso, mensaje, clienteId) = await _clienteService.CrearClienteAsync(
            dto.Nombre,
    dto.Email,
            dto.Telefono,
      dto.Observaciones);

     if (exitoso)
   {
  TempData["success"] = mensaje;
   return RedirectToAction(nameof(Index));
}
                else
       {
TempData["error"] = mensaje;
           return RedirectToAction(nameof(Index));
  }
            }
        catch (Exception ex)
          {
 _logger.LogError(ex, "Error al crear cliente");
             TempData["error"] = $"Error al crear cliente: {ex.Message}";
         return RedirectToAction(nameof(Index));
            }
        }

        // GET: Clientes/Edit/5
  [Authorize(Roles = "Administrador")] // solo admin edita
  public async Task<IActionResult> Edit(int id)
        {
            try
            {
    var cliente = await _unitOfWork.Clientes.GetByIdAsync(id);

if (cliente == null)
     {
        TempData["error"] = "Cliente no encontrado";
        return NotFound();
         }

      var clienteDto = _mapper.Map<ClienteCreateDto>(cliente);
      return View(clienteDto);
            }
   catch (Exception ex)
          {
      _logger.LogError(ex, "Error al obtener cliente para editar");
         TempData["error"] = "Error al cargar el cliente";
       return RedirectToAction(nameof(Index));
 }
        }

 // POST: Clientes/Edit/5
        [HttpPost]
        [Authorize(Roles = "Administrador")] // solo admin edita
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ClienteCreateDto dto)
        {
   try
            {
      if (!ModelState.IsValid)
        {
   return View(dto);
        }

       var cliente = await _unitOfWork.Clientes.GetByIdAsync(id);

  if (cliente == null)
     {
    TempData["error"] = "Cliente no encontrado";
     return NotFound();
    }

    // Actualizar propiedades
                cliente.Nombre = dto.Nombre;
           cliente.Email = dto.Email;
          cliente.Telefono = dto.Telefono;
    cliente.Observaciones = dto.Observaciones;
     cliente.UpdatedAt = DateTime.Now;

      await _unitOfWork.Clientes.UpdateAsync(cliente);
       await _unitOfWork.SaveChangesAsync();

          TempData["success"] = "Cliente actualizado exitosamente";
       return RedirectToAction(nameof(Index));
            }
catch (Exception ex)
   {
       _logger.LogError(ex, "Error al actualizar cliente");
      TempData["error"] = $"Error al actualizar cliente: {ex.Message}";
  return View(dto);
            }
        }

    // GET: Clientes/Delete/5
        [Authorize(Roles = "Administrador")] // solo admin elimina
        public async Task<IActionResult> Delete(int id)
     {
            try
            {
   var cliente = await _unitOfWork.Clientes.GetByIdAsync(id);

        if (cliente == null)
                {
        TempData["error"] = "Cliente no encontrado";
    return NotFound();
}

        var clienteDto = _mapper.Map<ClienteDto>(cliente);
    return View(clienteDto);
    }
     catch (Exception ex)
   {
 _logger.LogError(ex, "Error al obtener cliente para eliminar");
  TempData["error"] = "Error al cargar el cliente";
     return RedirectToAction(nameof(Index));
            }
}

        // POST: Clientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Administrador")] // solo admin elimina
        [ValidateAntiForgeryToken]
  public async Task<IActionResult> DeleteConfirmed(int id)
 {
            try
 {
              var cliente = await _unitOfWork.Clientes.GetByIdAsync(id);

      if (cliente == null)
            {
          TempData["error"] = "Cliente no encontrado";
         return NotFound();
                }

    await _unitOfWork.Clientes.DeleteAsync(cliente);
 await _unitOfWork.SaveChangesAsync();

        TempData["success"] = "Cliente eliminado exitosamente";
     return RedirectToAction(nameof(Index));
        }
 catch (Exception ex)
   {
              _logger.LogError(ex, "Error al eliminar cliente");
     TempData["error"] = $"Error al eliminar cliente: {ex.Message}";
      return RedirectToAction(nameof(Index));
      }
        }

        // GET: Clientes/Details/5
        [Authorize(Roles = "Administrador,Mesero")] // ambos pueden ver detalles
        public async Task<IActionResult> Details(int id)
        {
   try
      {
var cliente = await _unitOfWork.Clientes.GetByIdAsync(id);

        if (cliente == null)
  {
  TempData["error"] = "Cliente no encontrado";
           return NotFound();
  }

   // Obtener historial de reservas del cliente
         var historial = await _clienteService.GetHistorialReservasAsync(id);

     ViewBag.Historial = historial;

  var clienteDto = _mapper.Map<ClienteDto>(cliente);
    return View(clienteDto);
   }
     catch (Exception ex)
       {
 _logger.LogError(ex, "Error al obtener detalles del cliente");
    TempData["error"] = "Error al cargar los detalles del cliente";
   return RedirectToAction(nameof(Index));
 }
        }

// ========== VALIDACIONES AJAX ==========

        /// <summary>
        /// Valida si un email ya existe en el sistema (excepto para el cliente actual)
        /// </summary>
  [HttpGet]
  [Authorize(Roles = "Administrador,Mesero")]
      public async Task<IActionResult> ValidarEmailUnico(string email, int clienteId =0)
        {
            try
     {
if (string.IsNullOrWhiteSpace(email))
 {
       return Json(new { existe = false });
                }

     var clienteExistente = await _unitOfWork.Clientes.GetByEmailAsync(email);

                // Si no existe, está disponible
  if (clienteExistente == null)
    {
      return Json(new { existe = false });
    }

         // Si existe pero es el mismo cliente (edición), está disponible
 if (clienteId > 0 && clienteExistente.Id == clienteId)
    {
      return Json(new { existe = false });
     }

        // Existe y es otro cliente
      return Json(new { existe = true });
         }
catch (Exception ex)
  {
      _logger.LogError(ex, "Error al validar email único");
   return Json(new { existe = false, error = true });
       }
        }

        /// <summary>
        /// Valida si un teléfono ya existe en el sistema (excepto para el cliente actual)
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Administrador,Mesero")]
        public async Task<IActionResult> ValidarTelefonoUnico(string telefono, int clienteId =0)
        {
       try
            {
   if (string.IsNullOrWhiteSpace(telefono))
 {
       return Json(new { existe = false });
            }

  var clienteExistente = await _unitOfWork.Clientes.GetByTelefonoAsync(telefono);

                // Si no existe, está disponible
     if (clienteExistente == null)
  {
   return Json(new { existe = false });
    }

      // Si existe pero es el mismo cliente (edición), está disponible
    if (clienteId > 0 && clienteExistente.Id == clienteId)
       {
       return Json(new { existe = false });
       }

    // Existe y es otro cliente
     return Json(new { existe = true });
          }
   catch (Exception ex)
      {
     _logger.LogError(ex, "Error al validar teléfono único");
  return Json(new { existe = false, error = true });
       }
        }
    }
}
