using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantReservationSystem.Domain.Entities;
using RestaurantReservationSystem.Domain.Repositories;
using RestaurantReservationSystem.Domain.Services;
using RestaurantReservationSystem.Web.DTOs;
using RestaurantReservationSystem.Web.ViewModels;
using X.PagedList;
using X.PagedList.Extensions;

namespace RestaurantReservationSystem.Web.Controllers
{
    [Authorize] // autenticación requerida
    public class ReservasController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IReservaService _reservaService;
        private readonly IMesaService _mesaService;
        private readonly IClienteService _clienteService;
        private readonly IMapper _mapper;
        private readonly ILogger<ReservasController> _logger;

        // Constantes para estados
        private readonly List<string> Estados = new() { "Confirmada", "Cancelada", "Completada", "NoAsistio" };

        public ReservasController(
            IUnitOfWork unitOfWork,
            IReservaService reservaService,
            IMesaService mesaService,
            IClienteService clienteService,
            IMapper mapper,
            ILogger<ReservasController> logger)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _reservaService = reservaService ?? throw new ArgumentNullException(nameof(reservaService));
            _mesaService = mesaService ?? throw new ArgumentNullException(nameof(mesaService));
            _clienteService = clienteService ?? throw new ArgumentNullException(nameof(clienteService));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // GET: Reservas
        [Authorize(Roles = "Administrador,Mesero")] // listado para staff
        public async Task<IActionResult> Index(int? page, string? estado)
        {
            try
            {
                int pageNumber = page ?? 1;
                int pageSize = 10;

                IEnumerable<Reserva> reservas;

                // Filtrar por estado si se proporciona
                if (!string.IsNullOrWhiteSpace(estado))
                {
                    if (estado == "Confirmada")
                    {
                        // Obtener todas las reservas y filtrar por estado
                        var todasReservas = await _unitOfWork.Reservas.GetAllAsync();
                        reservas = todasReservas.Where(r => r.Estado == "Confirmada");
                    }
                    else
                    {
                        var todasReservas = await _unitOfWork.Reservas.GetAllAsync();
                        reservas = todasReservas.Where(r => r.Estado == estado);
                    }
                    ViewBag.EstadoActual = estado;
                }
                else
                {
                    reservas = await _unitOfWork.Reservas.GetAllAsync();
                    ViewBag.EstadoActual = "Todos";
                }

                var reservasDto = _mapper.Map<IEnumerable<ReservaDto>>(reservas);
                var pagedReservas = reservasDto.OrderByDescending(r => r.FechaReserva).ToPagedList(pageNumber, pageSize);

                // ViewBag para filtros
                ViewBag.Estados = Estados;

                return View(pagedReservas);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de reservas");
                TempData["error"] = "Error al cargar la lista de reservas";
                return View(new List<ReservaDto>().ToPagedList(1, 10));
            }
        }

        // GET: Reservas/Create
        [Authorize] // Todos los usuarios autenticados pueden crear reservas
        public async Task<IActionResult> Create()
        {
            var vm = new ReservaCreateViewModel
            {
                FechaReserva = DateTime.Now.Date,
                HoraReserva = new TimeSpan(19, 0, 0) // Hora por defecto: 7 PM
            };

            try
            {
                // Si es cliente, autocompletar su información
                if (User.IsInRole("Cliente"))
                {
                    var userEmail = User?.Identity?.Name;
                    if (!string.IsNullOrEmpty(userEmail))
                    {
                        var clientes = await _unitOfWork.Clientes.FindAsync(c => c.Email == userEmail);
                        var cliente = clientes.FirstOrDefault();

                        if (cliente != null)
                        {
                            vm.ClienteId = cliente.Id;
                            vm.Clientes = new List<ClienteOptionViewModel>
                            {
                                new ClienteOptionViewModel
                                {
                                    Id = cliente.Id,
                                    Email = cliente.Email ?? string.Empty,
                                    Telefono = cliente.Telefono ?? string.Empty,
                                    Text = $"{cliente.Nombre} - {cliente.Email}"
                                }
                            };
                        }
                    }
                }
                else
                {
                    // Admin y Mesero ven todos los clientes
                    var clientes = await _unitOfWork.Clientes.GetAllAsync();
                    vm.Clientes = clientes.Select(c => new ClienteOptionViewModel
                    {
                        Id = c.Id,
                        Email = c.Email ?? string.Empty,
                        Telefono = c.Telefono ?? string.Empty,
                        Text = $"{c.Nombre} - {c.Email}"
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar lista de clientes para crear reserva");
                vm.Clientes = Enumerable.Empty<ClienteOptionViewModel>();
                TempData["error"] = "No se pudo cargar la lista de clientes";
            }

            ViewBag.Estados = Estados;
            return View(vm);
        }

        // GET: Reservas/Disponibilidad (AJAX)
        [HttpGet]
        [Authorize] // Todos los usuarios autenticados pueden consultar disponibilidad
        public async Task<IActionResult> Disponibilidad(DateTime fecha, TimeSpan hora, int personas)
        {
            try
            {
                // Validar parámetros
                if (fecha == default || personas <= 0)
                {
                    return Json(new { exitoso = false, mensaje = "Parámetros inválidos" });
                }

                // Obtener mesas disponibles
                var mesasDisponibles = await _mesaService.ObtenerMesasDisponiblesAsync(fecha, hora, personas);

                if (mesasDisponibles == null || !mesasDisponibles.Any())
                {
                    return Json(new
                    {
                        exitoso = false,
                        mensaje = "No hay mesas disponibles para la fecha, hora y número de personas seleccionadas"
                    });
                }

                return Json(new
                {
                    exitoso = true,
                    mesas = mesasDisponibles
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener disponibilidad de mesas");
                return Json(new { exitoso = false, mensaje = $"Error: {ex.Message}" });
            }
        }

        // POST: Reservas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize] // Todos los usuarios autenticados pueden crear reservas
        public async Task<IActionResult> Create(ReservaCreateViewModel vm)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await RellenarClientes(vm);
                    ViewBag.Estados = Estados;
                    return View(vm);
                }

                // Si es cliente, forzar que solo pueda crear reservas para sí mismo
                if (User.IsInRole("Cliente"))
                {
                    var clienteEmail = User?.Identity?.Name;
                    if (!string.IsNullOrEmpty(clienteEmail))
                    {
                        var clientes = await _unitOfWork.Clientes.FindAsync(c => c.Email == clienteEmail);
                        var cliente = clientes.FirstOrDefault();
            
                        if (cliente != null)
                        {
                            vm.ClienteId = cliente.Id; // Forzar el ID del cliente logueado
                        }
                        else
                        {
                            TempData["error"] = "No se encontró tu perfil de cliente. Contacta al administrador.";
                            await RellenarClientes(vm);
                            ViewBag.Estados = Estados;
                            return View(vm);
                        }
                    }
                }

                // Validaciones adicionales del lado del servidor
                if (vm.FechaReserva.Date < DateTime.Now.Date)
                {
                    ModelState.AddModelError("FechaReserva", "La fecha debe ser hoy o en el futuro");
                    await RellenarClientes(vm);
                    ViewBag.Estados = Estados;
                    return View(vm);
                }

                if (vm.NumeroPersonas <= 0)
                {
                    ModelState.AddModelError("NumeroPersonas", "El número de personas debe ser mayor a cero");
                    await RellenarClientes(vm);
                    ViewBag.Estados = Estados;
                    return View(vm);
                }

                // Crear reserva utilizando el servicio
                var userEmail = User?.Identity?.Name; // email del Identity User
                string userRole = User.IsInRole("Administrador") ? "Administrador" : User.IsInRole("Mesero") ? "Mesero" : User.IsInRole("Cliente") ? "Cliente" : null;
                var (exitoso, mensaje, reservaId) = await _reservaService.CrearReservaAsync(
                    vm.ClienteId, vm.MesaId, vm.FechaReserva, vm.HoraReserva, vm.NumeroPersonas, vm.Observaciones, userEmail, userRole);

                if (exitoso && reservaId.HasValue)
                {
                    TempData["success"] = mensaje;

                    // Redirigir según el rol
                    if (User.IsInRole("Cliente"))
                    {
                        return RedirectToAction("DashboardCliente", "Home");
                    }
                    else
                    {
                        return RedirectToAction(nameof(Details), new { id = reservaId.Value });
                    }
                }
                else
                {
                    TempData["error"] = mensaje;
                    await RellenarClientes(vm);
                    ViewBag.Estados = Estados;
                    return View(vm);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear reserva");
                TempData["error"] = $"Error al crear reserva: {ex.Message}";
                await RellenarClientes(vm);
                ViewBag.Estados = Estados;
                return View(vm);
            }
        }

        private async Task RellenarClientes(ReservaCreateViewModel vm)
        {
            if (User.IsInRole("Cliente"))
            {
                // Cliente solo ve su propia información
                var userEmail = User?.Identity?.Name;
                if (!string.IsNullOrEmpty(userEmail))
                {
                    var clientes = await _unitOfWork.Clientes.FindAsync(c => c.Email == userEmail);
                    var cliente = clientes.FirstOrDefault();

                    if (cliente != null)
                    {
                        vm.Clientes = new List<ClienteOptionViewModel>
                        {
                            new ClienteOptionViewModel
                            {
                                Id = cliente.Id,
                                Email = cliente.Email ?? string.Empty,
                                Telefono = cliente.Telefono ?? string.Empty,
                                Text = $"{cliente.Nombre} - {cliente.Email}"
                            }
                        };
                        return;
                    }
                }
            }

            // Admin y Mesero ven todos los clientes
            var todosClientes = await _unitOfWork.Clientes.GetAllAsync();
            vm.Clientes = todosClientes.Select(c => new ClienteOptionViewModel
            {
                Id = c.Id,
                Email = c.Email ?? string.Empty,
                Telefono = c.Telefono ?? string.Empty,
                Text = $"{c.Nombre} - {c.Email}"
            }).ToList();
        }

        // GET: Reservas/Details/5
        [Authorize(Roles = "Administrador,Mesero")] // staff ve detalles
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var reserva = await _unitOfWork.Reservas.GetByIdAsync(id);

                if (reserva == null)
                {
                    TempData["error"] = "Reserva no encontrada";
                    return NotFound();
                }

                var reservaDto = _mapper.Map<ReservaDto>(reserva);
                return View(reservaDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener detalles de la reserva");
                TempData["error"] = "Error al cargar los detalles de la reserva";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Reservas/Edit/5
        [Authorize(Roles = "Administrador,Mesero")] // staff edita
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var reserva = await _unitOfWork.Reservas.GetByIdAsync(id);

                if (reserva == null)
                {
                    TempData["error"] = "Reserva no encontrada";
                    return NotFound();
                }

                // Solo permite editar si NO está completada
                if (reserva.Estado == "Completada")
                {
                    TempData["error"] = "No se puede editar una reserva completada";
                    return RedirectToAction(nameof(Details), new { id });
                }

                var reservaDto = _mapper.Map<ReservaCreateDto>(reserva);

                var clientes = await _unitOfWork.Clientes.GetAllAsync();
                ViewBag.Clientes = clientes.Select(c => new { c.Id, c.Email, c.Telefono, Text = $"{c.Nombre} - {c.Email}" });
                ViewBag.Estados = Estados;

                return View(reservaDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener reserva para editar");
                TempData["error"] = "Error al cargar la reserva";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Reservas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Mesero")] // staff edita
        public async Task<IActionResult> Edit(int id, ReservaCreateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var clientes = await _unitOfWork.Clientes.GetAllAsync();
                    ViewBag.Clientes = clientes.Select(c => new { c.Id, c.Email, c.Telefono, Text = $"{c.Nombre} - {c.Email}" });
                    ViewBag.Estados = Estados;
                    return View(dto);
                }

                var reserva = await _unitOfWork.Reservas.GetByIdAsync(id);

                if (reserva == null)
                {
                    TempData["error"] = "Reserva no encontrada";
                    return NotFound();
                }

                if (reserva.Estado == "Completada")
                {
                    TempData["error"] = "No se puede editar una reserva completada";
                    return RedirectToAction(nameof(Details), new { id });
                }

                // Validar que la nueva fecha/hora estén disponibles
                if (reserva.MesaId != dto.MesaId || reserva.FechaReserva != dto.FechaReserva || reserva.HoraReserva != dto.HoraReserva)
                {
                    var hayConflicto = await _unitOfWork.Reservas.HayConflictoAsync(dto.MesaId, dto.FechaReserva, dto.HoraReserva);
                    if (hayConflicto)
                    {
                        TempData["error"] = "La mesa ya está reservada en ese horario";
                        var clientes = await _unitOfWork.Clientes.GetAllAsync();
                        ViewBag.Clientes = clientes.Select(c => new { c.Id, c.Email, c.Telefono, Text = $"{c.Nombre} - {c.Email}" });
                        ViewBag.Estados = Estados;
                        return View(dto);
                    }
                }

                // Actualizar propiedades
                reserva.ClienteId = dto.ClienteId;
                reserva.MesaId = dto.MesaId;
                reserva.FechaReserva = dto.FechaReserva;
                reserva.HoraReserva = dto.HoraReserva;
                reserva.NumeroPersonas = dto.NumeroPersonas;
                reserva.Observaciones = dto.Observaciones;
                reserva.UpdatedAt = DateTime.Now;

                await _unitOfWork.Reservas.UpdateAsync(reserva);
                await _unitOfWork.SaveChangesAsync();

                TempData["success"] = "Reserva actualizada exitosamente";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar reserva");
                TempData["error"] = $"Error al actualizar reserva: {ex.Message}";
                var clientes = await _unitOfWork.Clientes.GetAllAsync();
                ViewBag.Clientes = clientes.Select(c => new { c.Id, c.Email, c.Telefono, Text = $"{c.Nombre} - {c.Email}" });
                ViewBag.Estados = Estados;
                return View(dto);
            }
        }

        // POST: Reservas/Cancelar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Mesero")] // staff cancela
        public async Task<IActionResult> Cancelar(int id)
        {
            try
            {
                var (exitoso, mensaje) = await _reservaService.CancelarReservaAsync(id);

                if (exitoso)
                {
                    TempData["success"] = mensaje;
                }
                else
                {
                    TempData["error"] = mensaje;
                }

                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cancelar reserva");
                TempData["error"] = $"Error al cancelar reserva: {ex.Message}";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        // GET: Reservas/ReporteMes
        [Authorize(Roles = "Administrador")] // solo admin reportes
        public async Task<IActionResult> ReporteMes(int? mes, int? año)
        {
            try
            {
                // Usar mes y año actuales si no se proporcionan
                int mesActual = mes ?? DateTime.Now.Month;
                int añoActual = año ?? DateTime.Now.Year;

                ViewBag.MesSeleccionado = mesActual;
                ViewBag.AñoSeleccionado = añoActual;
                ViewBag.NombreMes = new DateTime(añoActual, mesActual, 1).ToString("MMMM yyyy");

                var reservasReporte = await _reservaService.GetReporteMesesAsync(mesActual, añoActual);

                // Calcular estadísticas
                var totalReservas = reservasReporte.Count();
                var totalPersonas = reservasReporte.Sum(r => (int)r.GetType().GetProperty("personas").GetValue(r, null));
                var reservasConfirmadas = reservasReporte.Count(r => r.GetType().GetProperty("estado").GetValue(r, null).ToString() == "Confirmada");
                var reservasCanceladas = reservasReporte.Count(r => r.GetType().GetProperty("estado").GetValue(r, null).ToString() == "Cancelada");

                ViewBag.TotalReservas = totalReservas;
                ViewBag.TotalPersonas = totalPersonas;
                ViewBag.ReservasConfirmadas = reservasConfirmadas;
                ViewBag.ReservasCanceladas = reservasCanceladas;
                ViewBag.PorcentajeOcupacion = totalReservas > 0 ? (reservasConfirmadas * 100 / totalReservas) : 0;

                return View(reservasReporte);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al generar reporte mensual");
                TempData["error"] = "Error al generar el reporte";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Reservas/Delete/5
        [Authorize(Roles = "Administrador")] // solo admin
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var reserva = await _unitOfWork.Reservas.GetByIdAsync(id);

                if (reserva == null)
                {
                    TempData["error"] = "Reserva no encontrada";
                    return NotFound();
                }

                var reservaDto = _mapper.Map<ReservaDto>(reserva);
                return View(reservaDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener reserva para eliminar");
                TempData["error"] = "Error al cargar la reserva";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Reservas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")] // solo admin
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var reserva = await _unitOfWork.Reservas.GetByIdAsync(id);

                if (reserva == null)
                {
                    TempData["error"] = "Reserva no encontrada";
                    return NotFound();
                }

                await _unitOfWork.Reservas.DeleteAsync(reserva);
                await _unitOfWork.SaveChangesAsync();

                TempData["success"] = "Reserva eliminada exitosamente";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar reserva");
                TempData["error"] = $"Error al eliminar reserva: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // ========== VALIDACIONES AJAX ==========

        /// <summary>
        /// Valida si una mesa está disponible para una fecha/hora específica
        /// </summary>
        [HttpGet]
        [Authorize] // Todos los usuarios autenticados pueden validar
        public async Task<IActionResult> ValidarDisponibilidad(int mesaId, string fecha, string hora, int reservaId = 0)
        {
            try
            {
                if (mesaId <= 0 || string.IsNullOrWhiteSpace(fecha) || string.IsNullOrWhiteSpace(hora))
                {
                    return Json(new
                    {
                        disponible = false,
                        mensaje = "Datos incompletos para validar disponibilidad"
                    });
                }

                // Parsear fecha y hora
                if (!DateTime.TryParse(fecha, out DateTime fechaReserva))
                {
                    return Json(new
                    {
                        disponible = false,
                        mensaje = "Formato de fecha inválido"
                    });
                }

                if (!TimeSpan.TryParse(hora, out TimeSpan horaReserva))
                {
                    return Json(new
                    {
                        disponible = false,
                        mensaje = "Formato de hora inválido"
                    });
                }

                // Validar que la hora esté en horario válido (12:00 - 23:00)
                if (horaReserva.Hours < 12 || horaReserva.Hours >= 23)
                {
                    return Json(new
                    {
                        disponible = false,
                        mensaje = "El horario debe estar entre 12:00 y 23:00"
                    });
                }

                // Validar conflicto de horario
                var hayConflicto = await _unitOfWork.Reservas.HayConflictoAsync(mesaId, fechaReserva, horaReserva);

                // Si estamos editando, excluir la reserva actual
                if (reservaId > 0 && hayConflicto)
                {
                    var reservaActual = await _unitOfWork.Reservas.GetByIdAsync(reservaId);
                    if (reservaActual != null &&
                        reservaActual.MesaId == mesaId &&
                        reservaActual.FechaReserva.Date == fechaReserva.Date &&
                        reservaActual.HoraReserva == horaReserva)
                    {
                        hayConflicto = false;
                    }
                }

                if (hayConflicto)
                {
                    return Json(new
                    {
                        disponible = false,
                        mensaje = "La mesa ya está reservada para esa fecha y hora"
                    });
                }

                // Obtener información de la mesa
                var mesa = await _unitOfWork.Mesas.GetByIdAsync(mesaId);
                if (mesa == null)
                {
                    return Json(new
                    {
                        disponible = false,
                        mensaje = "Mesa no encontrada"
                    });
                }

                // Validar estado de la mesa
                if (mesa.Estado != "Disponible")
                {
                    return Json(new
                    {
                        disponible = false,
                        mensaje = $"La mesa está en estado: {mesa.Estado}"
                    });
                }

                return Json(new
                {
                    disponible = true,
                    mensaje = $"Mesa {mesa.Numero} disponible (Capacidad: {mesa.Capacidad} personas)"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al validar disponibilidad de mesa");
                return Json(new
                {
                    disponible = false,
                    mensaje = "Error al validar disponibilidad",
                    error = true
                });
            }
        }
    }
}
