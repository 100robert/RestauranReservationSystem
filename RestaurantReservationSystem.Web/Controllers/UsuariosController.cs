using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RestaurantReservationSystem.Domain.Repositories;
using RestaurantReservationSystem.Web.DTOs;
using X.PagedList;
using X.PagedList.Extensions;

namespace RestaurantReservationSystem.Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuariosController : Controller
{
        private readonly ILogger<UsuariosController> _logger;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IUnitOfWork _unitOfWork;

        public UsuariosController(
            ILogger<UsuariosController> logger,
            UserManager<IdentityUser> userManager,
          RoleManager<IdentityRole> roleManager,
            IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _userManager = userManager;
   _roleManager = roleManager;
            _unitOfWork = unitOfWork;
        }

  // GET: Usuarios
public async Task<IActionResult> Index(string? rol, string? estado, string? q, int? page)
        {
      try
      {
    var pageNumber = page ?? 1;
var pageSize = 10;

        // Obtener todos los usuarios de Identity
            var allUsers = _userManager.Users.ToList();

      // Construir lista dinámica con información completa
        var usuariosCompletos = new List<dynamic>();

             foreach (var user in allUsers)
      {
     var roles = await _userManager.GetRolesAsync(user);
       var roleName = roles.FirstOrDefault() ?? "Sin Rol";
    var isActive = user.LockoutEnd == null || user.LockoutEnd <= DateTimeOffset.UtcNow;

         usuariosCompletos.Add(new
   {
       Id = user.Id,
  UserName = user.UserName,
      Nombre = user.UserName, // Identity no tiene NombreCompleto por defecto
         Email = user.Email,
   Rol = roleName,
    Role = roleName, // alias para la vista
           Activo = isActive,
            IsActive = isActive, // alias
         UltimoAcceso = user.LockoutEnd,
          LastAccessAt = user.LockoutEnd // alias
      });
         }

     // Filtrar por rol
        if (!string.IsNullOrEmpty(rol))
         {
     usuariosCompletos = usuariosCompletos.Where(u => u.Rol == rol).ToList();
     }

            // Filtrar por estado
   if (!string.IsNullOrEmpty(estado))
      {
  bool activo = estado == "Activo";
          usuariosCompletos = usuariosCompletos.Where(u => u.Activo == activo).ToList();
         }

 // Filtrar por búsqueda
                if (!string.IsNullOrEmpty(q))
          {
          usuariosCompletos = usuariosCompletos.Where(u =>
            u.Nombre.Contains(q, StringComparison.OrdinalIgnoreCase) ||
   u.Email.Contains(q, StringComparison.OrdinalIgnoreCase)
         ).ToList();
 }

        // Paginar
      var pagedList = usuariosCompletos.ToPagedList(pageNumber, pageSize);

        // Pasar roles disponibles a ViewBag
          ViewBag.Roles = new[] { "Administrador", "Mesero", "Cliente" };

          return View(pagedList);
      }
       catch (Exception ex)
          {
    _logger.LogError(ex, "Error al cargar usuarios");
                TempData["error"] = "Error al cargar la lista de usuarios";
         return View(new List<dynamic>().ToPagedList(1, 10));
       }
        }

        // GET: Usuarios/Details/5
        public async Task<IActionResult> Details(string id)
        {
   if (string.IsNullOrEmpty(id))
     {
      return NotFound();
            }

   try
   {
      var user = await _userManager.FindByIdAsync(id);
     if (user == null)
     {
             return NotFound();
         }

         var roles = await _userManager.GetRolesAsync(user);
    var isActive = user.LockoutEnd == null || user.LockoutEnd <= DateTimeOffset.UtcNow;

     ViewBag.Usuario = user;
ViewBag.Roles = roles;
                ViewBag.IsActive = isActive;

return View();
            }
     catch (Exception ex)
    {
            _logger.LogError(ex, "Error al cargar detalles del usuario {UserId}", id);
     TempData["error"] = "Error al cargar los detalles del usuario";
          return RedirectToAction(nameof(Index));
      }
    }

 // GET: Usuarios/Create
        public IActionResult Create()
   {
        ViewBag.Roles = new[] { "Administrador", "Mesero", "Cliente" };
      return View();
        }

     // POST: Usuarios/Create
        [HttpPost]
      [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string email, string password, string rol, string nombre, string telefono)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(rol))
  {
            TempData["error"] = "Todos los campos son obligatorios";
                ViewBag.Roles = new[] { "Administrador", "Mesero", "Cliente" };
                return View();
            }

   try
            {
        var user = new IdentityUser
        {
           UserName = email,
         Email = email,
      EmailConfirmed = true,
        PhoneNumber = telefono
       };

         var result = await _userManager.CreateAsync(user, password);

           if (result.Succeeded)
       {
        // Asignar rol
            if (!string.IsNullOrEmpty(rol))
         {
            await _userManager.AddToRoleAsync(user, rol);
         }

 TempData["success"] = "Usuario creado exitosamente";
          return RedirectToAction(nameof(Index));
     }

        foreach (var error in result.Errors)
         {
          ModelState.AddModelError(string.Empty, error.Description);
            }

          ViewBag.Roles = new[] { "Administrador", "Mesero", "Cliente" };
                return View();
            }
            catch (Exception ex)
        {
                _logger.LogError(ex, "Error al crear usuario");
   TempData["error"] = "Error al crear el usuario";
              ViewBag.Roles = new[] { "Administrador", "Mesero", "Cliente" };
     return View();
      }
        }

        // GET: Usuarios/Edit/5
        public async Task<IActionResult> Edit(string id)
     {
  if (string.IsNullOrEmpty(id))
            {
              return NotFound();
            }

         try
  {
           var user = await _userManager.FindByIdAsync(id);
                if (user == null)
  {
      return NotFound();
    }

                var roles = await _userManager.GetRolesAsync(user);

       ViewBag.Usuario = user;
                ViewBag.RolActual = roles.FirstOrDefault() ?? "";
     ViewBag.Roles = new[] { "Administrador", "Mesero", "Cliente" };

        return View();
    }
          catch (Exception ex)
            {
             _logger.LogError(ex, "Error al cargar usuario para editar {UserId}", id);
        TempData["error"] = "Error al cargar el usuario";
                return RedirectToAction(nameof(Index));
      }
      }

  // POST: Usuarios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, string email, string telefono)
        {
 if (string.IsNullOrEmpty(id))
            {
         return NotFound();
  }

 try
  {
       var user = await _userManager.FindByIdAsync(id);
     if (user == null)
       {
            return NotFound();
        }

    user.Email = email;
  user.UserName = email;
     user.PhoneNumber = telefono;

        var result = await _userManager.UpdateAsync(user);

     if (result.Succeeded)
        {
          TempData["success"] = "Usuario actualizado exitosamente";
      return RedirectToAction(nameof(Index));
   }

         foreach (var error in result.Errors)
   {
          ModelState.AddModelError(string.Empty, error.Description);
   }

      return View();
            }
      catch (Exception ex)
          {
       _logger.LogError(ex, "Error al actualizar usuario {UserId}", id);
          TempData["error"] = "Error al actualizar el usuario";
      return RedirectToAction(nameof(Index));
      }
        }

     // GET: Usuarios/CambiarRol/5
        public async Task<IActionResult> CambiarRol(string id)
        {
       if (string.IsNullOrEmpty(id))
            {
     return NotFound();
      }

          try
     {
      var user = await _userManager.FindByIdAsync(id);
    if (user == null)
 {
        return NotFound();
      }

      var roles = await _userManager.GetRolesAsync(user);

      ViewBag.Usuario = user;
           ViewBag.RolActual = roles.FirstOrDefault() ?? "";
        ViewBag.Roles = new[] { "Administrador", "Mesero", "Cliente" };

         return View();
        }
        catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar cambio de rol {UserId}", id);
  TempData["error"] = "Error al cargar el cambio de rol";
        return RedirectToAction(nameof(Index));
     }
        }

 // POST: Usuarios/CambiarRol/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarRol(string id, string nuevoRol)
        {
      if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(nuevoRol))
   {
     TempData["error"] = "Datos inválidos";
     return RedirectToAction(nameof(Index));
            }

            try
 {
           var user = await _userManager.FindByIdAsync(id);
     if (user == null)
         {
          return NotFound();
      }

    // Remover roles actuales
      var currentRoles = await _userManager.GetRolesAsync(user);
      await _userManager.RemoveFromRolesAsync(user, currentRoles);

   // Agregar nuevo rol
    await _userManager.AddToRoleAsync(user, nuevoRol);

  TempData["success"] = $"Rol cambiado a '{nuevoRol}' exitosamente";
                return RedirectToAction(nameof(Index));
    }
     catch (Exception ex)
  {
                _logger.LogError(ex, "Error al cambiar rol del usuario {UserId}", id);
      TempData["error"] = "Error al cambiar el rol";
        return RedirectToAction(nameof(Index));
            }
        }

        // POST: Usuarios/ToggleEstado/5
        [HttpPost]
    public async Task<IActionResult> ToggleEstado(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
  return Json(new { success = false, message = "ID inválido" });
     }

            try
    {
          var user = await _userManager.FindByIdAsync(id);
    if (user == null)
  {
        return Json(new { success = false, message = "Usuario no encontrado" });
   }

              // Toggle lockout
    var isCurrentlyLocked = user.LockoutEnd != null && user.LockoutEnd > DateTimeOffset.UtcNow;

         if (isCurrentlyLocked)
         {
           // Desbloquear
               await _userManager.SetLockoutEndDateAsync(user, null);
   }
              else
        {
    // Bloquear (lockout permanente hasta el año 2100)
     await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
       }

    return Json(new { success = true });
            }
       catch (Exception ex)
   {
    _logger.LogError(ex, "Error al cambiar estado del usuario {UserId}", id);
   return Json(new { success = false, message = "Error al cambiar estado" });
        }
   }

     // GET: Usuarios/ExportCsv
        public async Task<IActionResult> ExportCsv()
        {
            try
 {
          var allUsers = _userManager.Users.ToList();
  var csv = new System.Text.StringBuilder();
     csv.AppendLine("Email,Rol,Estado,Teléfono");

        foreach (var user in allUsers)
        {
           var roles = await _userManager.GetRolesAsync(user);
           var roleName = roles.FirstOrDefault() ?? "Sin Rol";
          var isActive = user.LockoutEnd == null || user.LockoutEnd <= DateTimeOffset.UtcNow;
         var estado = isActive ? "Activo" : "Inactivo";

        csv.AppendLine($"{user.Email},{roleName},{estado},{user.PhoneNumber ?? ""}");
       }

     var bytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
      return File(bytes, "text/csv", $"usuarios_{DateTime.Now:yyyyMMdd}.csv");
  }
       catch (Exception ex)
       {
       _logger.LogError(ex, "Error al exportar usuarios a CSV");
       TempData["error"] = "Error al exportar usuarios";
        return RedirectToAction(nameof(Index));
            }
        }
 }
}
