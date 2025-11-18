using System;
using System.Data;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using RestaurantReservationSystem.Domain.Repositories;

namespace RestaurantReservationSystem.Web.Controllers
{
 [Authorize(Roles = "Administrador")]
 public class DiagnosticsController : Controller
 {
 private readonly ILogger<DiagnosticsController> _logger;
 private readonly RoleManager<IdentityRole> _roleManager;
 private readonly UserManager<IdentityUser> _userManager;
 private readonly IUnitOfWork _uow;

 public DiagnosticsController(
 ILogger<DiagnosticsController> logger,
 RoleManager<IdentityRole> roleManager,
 UserManager<IdentityUser> userManager,
 IUnitOfWork uow)
 {
 _logger = logger;
 _roleManager = roleManager;
 _userManager = userManager;
 _uow = uow;
 }

 public async Task<IActionResult> Index()
 {
 var model = new DiagnosticsViewModel();

 // Identity checks
 try
 {
 model.IdentityOk = true;
 model.IdentityRoles = new()
 {
 ("Administrador", await _roleManager.RoleExistsAsync("Administrador")),
 ("Mesero", await _roleManager.RoleExistsAsync("Mesero")),
 ("Cliente", await _roleManager.RoleExistsAsync("Cliente"))
 };
 var admin = await _userManager.FindByEmailAsync("admin@demo.com");
 model.DemoAdminExists = admin != null;
 }
 catch (Exception ex)
 {
 _logger.LogError(ex, "Error comprobando Identity");
 model.IdentityOk = false;
 model.Errors.Add($"Identity: {ex.Message}");
 }

 // EF6 checks
 try
 {
 // basic connectivity and counts
 var clientes = await _uow.Clientes.CountAsync();
 var mesas = await _uow.Mesas.CountAsync();
 var reservas = await _uow.Reservas.CountAsync();
 var usuarios = await _uow.Usuarios.CountAsync();
 model.Clientes = clientes;
 model.Mesas = mesas;
 model.Reservas = reservas;
 model.Usuarios = usuarios;
 // query today confirmed reservas
 var hoy = DateTime.Today;
 var confirmadasHoy = await _uow.Reservas.GetReservasConfirmadasAsync(hoy);
 model.ConfirmadasHoy = confirmadasHoy == null ?0 : System.Linq.Enumerable.Count(confirmadasHoy);
 model.Ef6Ok = true;
 }
 catch (Exception ex)
 {
 _logger.LogError(ex, "Error comprobando EF6 dominio");
 model.Ef6Ok = false;
 model.Errors.Add($"EF6: {ex.Message}");
 }

 return View(model);
 }
 }

 public class DiagnosticsViewModel
 {
 public bool IdentityOk { get; set; }
 public bool Ef6Ok { get; set; }
 public bool DemoAdminExists { get; set; }
 public System.Collections.Generic.List<(string role, bool exists)> IdentityRoles { get; set; } = new();
 public int Clientes { get; set; }
 public int Mesas { get; set; }
 public int Reservas { get; set; }
 public int Usuarios { get; set; }
 public int ConfirmadasHoy { get; set; }
 public System.Collections.Generic.List<string> Errors { get; set; } = new();
 }
}
