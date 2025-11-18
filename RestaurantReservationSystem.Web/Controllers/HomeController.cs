using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RestaurantReservationSystem.Domain.Entities;
using RestaurantReservationSystem.Domain.Repositories;
using RestaurantReservationSystem.Web.ViewModels;

namespace RestaurantReservationSystem.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;

    public HomeController(
        ILogger<HomeController> logger,
        UserManager<IdentityUser> userManager,
        IUnitOfWork unitOfWork)
    {
        _logger = logger;
        _userManager = userManager;
        _unitOfWork = unitOfWork;
    }

    // ========================================
    // LANDING PAGE (Pública - Antes de Login)
    // ========================================
    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var usuario = await _userManager.GetUserAsync(User);
            if (usuario != null)
            {
                // Probar conectividad con dominio (EF6). Si falla, no redirigir a dashboards
                bool dominioOk = true;
                try
                {
                    // consulta simple
                    await _unitOfWork.Clientes.CountAsync();
                }
                catch (Exception ex)
                {
                    dominioOk = false;
                    _logger.LogError(ex, "Error de acceso a datos de dominio (EF6) en Index");
                    TempData["error"] = "Datos no disponibles temporalmente. Mostrando página inicial.";
                }

                if (dominioOk)
                {
                    var roles = await _userManager.GetRolesAsync(usuario);
                    if (roles.Contains("Administrador"))
                        return RedirectToAction("DashboardAdmin");
                    if (roles.Contains("Mesero"))
                        return RedirectToAction("DashboardMesero");
                    if (roles.Contains("Cliente"))
                        return RedirectToAction("DashboardCliente");
                }
            }
        }

        var landingViewModel = new LandingPageViewModel
        {
            RestaurantName = "Restaurant Reservations",
            RestaurantDescription = "Sistema profesional de reservas para tu restaurante",
            Features = new List<FeatureViewModel>
            {
                new FeatureViewModel { Title = "Reservas Fáciles", Description = "Crea reservas en segundos con nuestro sistema intuitivo", Icon = "fa-calendar-check" },
                new FeatureViewModel { Title = "Gestión de Mesas", Description = "Administra la disponibilidad de tus mesas en tiempo real", Icon = "fa-chair" },
                new FeatureViewModel { Title = "Reportes Detallados", Description = "Obtén insights sobre ocupación y clientes", Icon = "fa-chart-bar" },
                new FeatureViewModel { Title = "Acceso24/7", Description = "Disponible en cualquier momento desde cualquier dispositivo", Icon = "fa-globe" }
            }
        };
        return View("LandingPage", landingViewModel);
    }

    // ========================================
    // DASHBOARD ADMINISTRADOR (Privado)
    // ========================================
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> DashboardAdmin()
    {
        try
        {
            var usuario = await _userManager.GetUserAsync(User);
            var hoy = DateTime.Today;
            var reservasHoy = await _unitOfWork.Reservas.GetReservasConfirmadasAsync(hoy);
            var mesas = await _unitOfWork.Mesas.GetAllAsync();
            var mesasOcupadas = mesas.Where(m => m.Estado == "Ocupada").ToList();
            var clientes = await _unitOfWork.Clientes.GetAllAsync();

            var vm = new DashboardAdminViewModel
            {
                ReservasConfirmadasHoy = reservasHoy.Count(),
                PersonasEsperadas = reservasHoy.Sum(r => r.NumeroPersonas),
                MesasOcupadas = $"{mesasOcupadas.Count()} de {mesas.Count()}",
                CapacidadDisponiblePorcentaje = mesas.Count() > 0 ? ((mesas.Count() - mesasOcupadas.Count()) * 100 / mesas.Count()) : 0,
                ProximasReservas = reservasHoy.OrderBy(r => r.HoraReserva).Take(10).ToList(),
                TotalClientes = clientes.Count(),
                AdminName = usuario?.UserName ?? "Admin"
            };
            return View(vm);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en DashboardAdmin");
            TempData["error"] = "No se pudo cargar el panel. Intenta más tarde.";
            return RedirectToAction("Index");
        }
    }

    // ========================================
    // DASHBOARD MESERO (Privado)
    // ========================================
    [Authorize(Roles = "Mesero")]
    public async Task<IActionResult> DashboardMesero()
    {
        try
        {
            var usuario = await _userManager.GetUserAsync(User);
            var hoy = DateTime.Today;
            var reservasHoy = await _unitOfWork.Reservas.GetReservasConfirmadasAsync(hoy);
            var mesas = await _unitOfWork.Mesas.GetAllAsync();

            var vm = new DashboardMeseroViewModel
            {
                MeseroName = usuario?.UserName ?? "Mesero",
                ReservasDelDia = reservasHoy.OrderBy(r => r.HoraReserva).Select(r => new ReservaResumenViewModel
                {
                    Id = r.Id,
                    Hora = r.HoraReserva,
                    ClienteNombre = r.Cliente?.Nombre ?? "—",
                    ClienteEmail = r.Cliente?.Email ?? "—",
                    ClienteTelefono = r.Cliente?.Telefono ?? "—",
                    MesaNumero = r.Mesa?.Numero ?? 0,
                    MesaZona = r.Mesa?.Zona ?? "—",
                    Personas = r.NumeroPersonas,
                    Estado = r.Estado,
                    Observaciones = r.Observaciones
                }).ToList(),
                Mesas = mesas.ToList(),
                MesasOcupadas = mesas.Count(m => m.Estado == "Ocupada"),
                MesasDisponibles = mesas.Count(m => m.Estado == "Disponible")
            };
            return View(vm);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en DashboardMesero");
            TempData["error"] = "No se pudo cargar el panel. Intenta más tarde.";
            return RedirectToAction("Index");
        }
    }

    // ========================================
    // DASHBOARD CLIENTE (Privado)
    // ========================================
    [Authorize(Roles = "Cliente")]
    public async Task<IActionResult> DashboardCliente()
    {
        try
        {
            var usuario = await _userManager.GetUserAsync(User);
            if (usuario == null)
                return RedirectToAction("Index");

            var clientes = await _unitOfWork.Clientes.FindAsync(c => c.Email == usuario.Email);
            var cliente = clientes.FirstOrDefault();
            if (cliente == null)
            {
                cliente = new Cliente
                {
                    Nombre = usuario.UserName ?? usuario.Email ?? "Cliente",
                    Email = usuario.Email ?? string.Empty,
                    Telefono = usuario.PhoneNumber ?? "No especificado"
                };
                await _unitOfWork.Clientes.AddAsync(cliente);
                await _unitOfWork.SaveChangesAsync();
            }

            var reservasCliente = await _unitOfWork.Reservas.GetReservasPorClienteAsync(cliente.Id);
            var reservasProximas = reservasCliente.Where(r => r.FechaReserva >= DateTime.Today && r.Estado == "Confirmada")
                .OrderBy(r => r.FechaReserva).Take(5).ToList();
            var reservasHistorial = reservasCliente.Where(r => r.FechaReserva < DateTime.Today || r.Estado == "Completada")
                .OrderByDescending(r => r.FechaReserva).Take(5).ToList();

            var vm = new DashboardClienteViewModel
            {
                ClienteId = cliente.Id,
                ClienteNombre = cliente.Nombre,
                ClienteEmail = cliente.Email,
                ClienteTelefono = cliente.Telefono,
                TotalReservas = reservasCliente.Count(),
                ReservasConfirmadas = reservasCliente.Count(r => r.Estado == "Confirmada"),
                ReservasCanceladas = reservasCliente.Count(r => r.Estado == "Cancelada"),
                ProximasReservas = reservasProximas,
                HistorialReservas = reservasHistorial
            };
            return View(vm);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en DashboardCliente");
            TempData["error"] = "No se pudo cargar el panel. Intenta más tarde.";
            return RedirectToAction("Index");
        }
    }

    // ========================================
    // ERROR
    // ========================================
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
