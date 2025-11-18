using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantReservationSystem.Domain.Entities;
using RestaurantReservationSystem.Domain.Repositories;
using RestaurantReservationSystem.Domain.Services;
using RestaurantReservationSystem.Web.DTOs;
using X.PagedList;
using X.PagedList.Extensions;

namespace RestaurantReservationSystem.Web.Controllers
{
    [Authorize(Roles = "Administrador,Mesero")] // acceso general a listado/detalles
 public class MesasController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
  private readonly IMesaService _mesaService;
   private readonly IMapper _mapper;
        private readonly ILogger<MesasController> _logger;

 // Constantes para zonas y estados
        private readonly List<string> Zonas = new() { "Interior", "Terraza", "Ventana", "VIP" };
        private readonly List<string> Estados = new() { "Disponible", "Ocupada", "Reservada", "Mantenimiento" };

        public MesasController(
            IUnitOfWork unitOfWork,
            IMesaService mesaService,
       IMapper mapper,
      ILogger<MesasController> logger)
        {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
      _mesaService = mesaService ?? throw new ArgumentNullException(nameof(mesaService));
       _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
  _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

    // GET: Mesas
     public async Task<IActionResult> Index(int? page, string? zona)
        {
         try
         {
            int pageNumber = page ?? 1;
    int pageSize = 10;

      IEnumerable<Mesa> mesas;

  // Filtrar por zona si se proporciona
             if (!string.IsNullOrWhiteSpace(zona))
      {
           mesas = await _unitOfWork.Mesas.GetMesasPorZonaAsync(zona);
        ViewBag.ZonaActual = zona;
          }
         else
    {
   mesas = await _unitOfWork.Mesas.GetAllAsync();
 ViewBag.ZonaActual = "Todas";
       }

   var mesasDto = _mapper.Map<IEnumerable<MesaDto>>(mesas);
       var pagedMesas = mesasDto.ToPagedList(pageNumber, pageSize);

  // ViewBag para el filtro de zonas
ViewBag.Zonas = Zonas;

     return View(pagedMesas);
  }
            catch (Exception ex)
     {
     _logger.LogError(ex, "Error al obtener la lista de mesas");
     TempData["error"] = "Error al cargar la lista de mesas";
  return View(new List<MesaDto>().ToPagedList(1, 10));
    }
        }

        // GET: Mesas/Create
        [Authorize(Roles = "Administrador")]
        public IActionResult Create()
        {
   ViewBag.Zonas = Zonas;
     ViewBag.Estados = Estados;
            return View(new MesaDto());
        }

        // POST: Mesas/Create
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MesaDto dto)
  {
            try
{
           if (!ModelState.IsValid)
        {
            ViewBag.Zonas = Zonas;
        ViewBag.Estados = Estados;
          return View(dto);
      }

       // Validar que el número de mesa sea único
  var mesasExistentes = await _unitOfWork.Mesas.GetAllAsync();
                if (mesasExistentes.Any(m => m.Numero == dto.Numero))
          {
              ModelState.AddModelError("Numero", "Ya existe una mesa con ese número");
       ViewBag.Zonas = Zonas;
    ViewBag.Estados = Estados;
          return View(dto);
      }

         // Validar capacidad
      if (dto.Capacidad <= 0)
     {
   ModelState.AddModelError("Capacidad", "La capacidad debe ser mayor a cero");
     ViewBag.Zonas = Zonas;
            ViewBag.Estados = Estados;
            return View(dto);
    }

         // Crear nueva mesa
    var mesa = new Mesa
                {
  Numero = dto.Numero,
           Capacidad = dto.Capacidad,
                Zona = dto.Zona,
          Estado = dto.Estado,
           CreatedAt = DateTime.Now,
UpdatedAt = DateTime.Now,
         IsActive = true
           };

       await _unitOfWork.Mesas.AddAsync(mesa);
  await _unitOfWork.SaveChangesAsync();

        TempData["success"] = "Mesa creada exitosamente";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
      {
      _logger.LogError(ex, "Error al crear mesa");
       TempData["error"] = $"Error al crear mesa: {ex.Message}";
           ViewBag.Zonas = Zonas;
        ViewBag.Estados = Estados;
            return View(dto);
    }
        }

        // GET: Mesas/Edit/5
  [Authorize(Roles = "Administrador")]
  public async Task<IActionResult> Edit(int id)
        {
            try
   {
     var mesa = await _unitOfWork.Mesas.GetByIdAsync(id);

      if (mesa == null)
     {
   TempData["error"] = "Mesa no encontrada";
         return NotFound();
          }

                var mesaDto = _mapper.Map<MesaDto>(mesa);
             ViewBag.Zonas = Zonas;
         ViewBag.Estados = Estados;
      return View(mesaDto);
            }
   catch (Exception ex)
          {
          _logger.LogError(ex, "Error al obtener mesa para editar");
       TempData["error"] = "Error al cargar la mesa";
  return RedirectToAction(nameof(Index));
            }
 }

        // POST: Mesas/Edit/5
      [HttpPost]
      [Authorize(Roles = "Administrador")]
 [ValidateAntiForgeryToken]
  public async Task<IActionResult> Edit(int id, MesaDto dto)
   {
     try
        {
       if (!ModelState.IsValid)
                {
           ViewBag.Zonas = Zonas;
ViewBag.Estados = Estados;
     return View(dto);
       }

 var mesa = await _unitOfWork.Mesas.GetByIdAsync(id);

        if (mesa == null)
       {
               TempData["error"] = "Mesa no encontrada";
    return NotFound();
                }

           // Validar que el número de mesa sea único (excepto la mesa actual)
        var mesasExistentes = await _unitOfWork.Mesas.GetAllAsync();
    if (mesasExistentes.Any(m => m.Numero == dto.Numero && m.Id != id))
   {
            ModelState.AddModelError("Numero", "Ya existe otra mesa con ese número");
  ViewBag.Zonas = Zonas;
       ViewBag.Estados = Estados;
      return View(dto);
                }

    // Validar capacidad
                if (dto.Capacidad <= 0)
          {
        ModelState.AddModelError("Capacidad", "La capacidad debe ser mayor a cero");
    ViewBag.Zonas = Zonas;
         ViewBag.Estados = Estados;
           return View(dto);
        }

      // Actualizar propiedades
  mesa.Numero = dto.Numero;
           mesa.Capacidad = dto.Capacidad;
      mesa.Zona = dto.Zona;
  mesa.Estado = dto.Estado;
     mesa.UpdatedAt = DateTime.Now;

   await _unitOfWork.Mesas.UpdateAsync(mesa);
      await _unitOfWork.SaveChangesAsync();

     TempData["success"] = "Mesa actualizada exitosamente";
      return RedirectToAction(nameof(Index));
 }
       catch (Exception ex)
            {
     _logger.LogError(ex, "Error al actualizar mesa");
       TempData["error"] = $"Error al actualizar mesa: {ex.Message}";
     ViewBag.Zonas = Zonas;
      ViewBag.Estados = Estados;
     return View(dto);
     }
        }

 // GET: Mesas/Delete/5
 [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
 try
            {
 var mesa = await _unitOfWork.Mesas.GetByIdAsync(id);

          if (mesa == null)
     {
    TempData["error"] = "Mesa no encontrada";
       return NotFound();
          }

        var mesaDto = _mapper.Map<MesaDto>(mesa);
      return View(mesaDto);
            }
       catch (Exception ex)
      {
                _logger.LogError(ex, "Error al obtener mesa para eliminar");
      TempData["error"] = "Error al cargar la mesa";
     return RedirectToAction(nameof(Index));
       }
        }

        // POST: Mesas/Delete/5
   [HttpPost, ActionName("Delete")]
   [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
    try
      {
      var mesa = await _unitOfWork.Mesas.GetByIdAsync(id);

      if (mesa == null)
      {
       TempData["error"] = "Mesa no encontrada";
            return NotFound();
     }

    await _unitOfWork.Mesas.DeleteAsync(mesa);
                await _unitOfWork.SaveChangesAsync();

      TempData["success"] = "Mesa eliminada exitosamente";
      return RedirectToAction(nameof(Index));
          }
   catch (Exception ex)
            {
  _logger.LogError(ex, "Error al eliminar mesa");
   TempData["error"] = $"Error al eliminar mesa: {ex.Message}";
           return RedirectToAction(nameof(Index));
            }
        }

        // POST: Mesas/CambiarEstado
        [HttpPost]
        [Authorize(Roles = "Administrador,Mesero")] // ambos pueden cambiar estado operacional
        public async Task<IActionResult> CambiarEstado(int id, string nuevoEstado)
   {
  try
            {
     // Validar que el nuevo estado sea válido
       if (!Estados.Contains(nuevoEstado))
          {
  return Json(new { exitoso = false, mensaje = "Estado no válido" });
           }

   var mesa = await _unitOfWork.Mesas.GetByIdAsync(id);

                if (mesa == null)
             {
 return Json(new { exitoso = false, mensaje = "Mesa no encontrada" });
     }

     // Cambiar estado
          mesa.Estado = nuevoEstado;
          mesa.UpdatedAt = DateTime.Now;

     await _unitOfWork.Mesas.UpdateAsync(mesa);
    await _unitOfWork.SaveChangesAsync();

         _logger.LogInformation($"Estado de Mesa {mesa.Numero} cambiado a {nuevoEstado}");

        return Json(new 
     { 
   exitoso = true, 
       mensaje = $"Estado cambiado a {nuevoEstado} exitosamente",
         nuevoEstado = nuevoEstado
       });
        }
            catch (Exception ex)
      {
         _logger.LogError(ex, "Error al cambiar estado de mesa");
      return Json(new { exitoso = false, mensaje = $"Error: {ex.Message}" });
            }
        }

        // GET: Mesas/Details/5
  public async Task<IActionResult> Details(int id)
      {
          try
 {
         var mesa = await _unitOfWork.Mesas.GetByIdAsync(id);

     if (mesa == null)
      {
       TempData["error"] = "Mesa no encontrada";
              return NotFound();
      }

                // Obtener reservas de la mesa
                var reservas = await _unitOfWork.Reservas.GetReservasPorMesaAsync(id);
         var reservasDto = _mapper.Map<IEnumerable<ReservaDto>>(reservas);

   ViewBag.Reservas = reservasDto;

          var mesaDto = _mapper.Map<MesaDto>(mesa);
       return View(mesaDto);
    }
      catch (Exception ex)
        {
      _logger.LogError(ex, "Error al obtener detalles de la mesa");
          TempData["error"] = "Error al cargar los detalles de la mesa";
     return RedirectToAction(nameof(Index));
        }
        }
    }
}
