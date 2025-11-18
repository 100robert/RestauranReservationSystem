using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RestaurantReservationSystem.Web.Models;

namespace RestaurantReservationSystem.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
         UserManager<IdentityUser> userManager,
     SignInManager<IdentityUser> signInManager,
  ILogger<AccountController> logger)
     {
 _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _signInManager = signInManager ?? throw new ArgumentNullException(nameof(signInManager));
          _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // GET: Account/Register
        [HttpGet]
 [AllowAnonymous]
        public IActionResult Register(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
   return View();
        }

        // POST: Account/Register
        [HttpPost]
        [AllowAnonymous]
   [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

    if (!ModelState.IsValid)
            {
 return View(model);
   }

            // Crear usuario con email como username
   var user = new IdentityUser
  {
        UserName = model.Email,
       Email = model.Email,
        EmailConfirmed = true // Auto-confirmar para simplificar
    };

   var result = await _userManager.CreateAsync(user, model.Password);

if (result.Succeeded)
          {
     _logger.LogInformation("Usuario creado exitosamente: {Email}", user.Email);

     // Asignar rol Cliente por defecto
             if (!await _userManager.IsInRoleAsync(user, "Cliente"))
       {
            await _userManager.AddToRoleAsync(user, "Cliente");
       }

     // Iniciar sesión automáticamente después del registro
             await _signInManager.SignInAsync(user, isPersistent: false);

         TempData["success"] = "¡Cuenta creada exitosamente! Bienvenido al sistema.";

    // Redirigir a dashboard cliente directamente
             return RedirectToAction("DashboardCliente", "Home");
       }

            // Si hubo errores, agregarlos al ModelState
         foreach (var error in result.Errors)
            {
      ModelState.AddModelError(string.Empty, error.Description);
            }

      return View(model);
        }

        // GET: Account/Login
        [HttpGet]
        [AllowAnonymous]
  public IActionResult Login(string? returnUrl = null)
     {
    ViewData["ReturnUrl"] = returnUrl;
   return View();
        }

  // POST: Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
  {
            ViewData["ReturnUrl"] = returnUrl;

 if (!ModelState.IsValid)
   {
      return View(model);
        }

            // Intentar iniciar sesión with email
 var result = await _signInManager.PasswordSignInAsync(
                model.Email,
model.Password,
      model.RememberMe,
     lockoutOnFailure: true);

      if (result.Succeeded)
            {
   _logger.LogInformation("Usuario inició sesión: {Email}", model.Email);
     TempData["success"] = $"¡Bienvenido de nuevo, {model.Email}!";

     var user = await _userManager.FindByEmailAsync(model.Email);
            if (user != null)
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (roles.Contains("Administrador")) return RedirectToAction("DashboardAdmin", "Home");
                if (roles.Contains("Mesero")) return RedirectToAction("DashboardMesero", "Home");
                if (roles.Contains("Cliente")) return RedirectToAction("DashboardCliente", "Home");
            }

      return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
     {
                _logger.LogWarning("Cuenta bloqueada: {Email}", model.Email);
        ModelState.AddModelError(string.Empty, "Cuenta bloqueada por múltiples intentos fallidos. Intente más tarde.");
          return View(model);
    }

         // Login fallido
      ModelState.AddModelError(string.Empty, "Email o contraseña incorrectos.");
            return View(model);
    }

        // POST: Account/Logout
    [HttpPost]
      [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
         await _signInManager.SignOutAsync();
 _logger.LogInformation("Usuario cerró sesión");
     TempData["success"] = "Sesión cerrada exitosamente";
       return RedirectToAction("Index", "Home");
        }

        // GET: Account/AccessDenied
        [HttpGet]
        public IActionResult AccessDenied()
      {
      return View();
  }

 // GET: Account/Profile
        [HttpGet]
        [Authorize]
  public async Task<IActionResult> Profile()
        {
     var user = await _userManager.GetUserAsync(User);
    if (user == null)
{
      return NotFound();
            }

  var model = new ProfileViewModel
 {
   Email = user.Email,
    UserName = user.UserName,
   EmailConfirmed = user.EmailConfirmed,
       PhoneNumber = user.PhoneNumber,
          TwoFactorEnabled = user.TwoFactorEnabled
 };

        return View(model);
  }

    // GET: Account/EditProfile
        [HttpGet]
  [Authorize]
 public async Task<IActionResult> EditProfile()
        {
       var user = await _userManager.GetUserAsync(User);
            if (user == null)
   {
    return NotFound();
 }

   var model = new EditProfileViewModel
 {
            UserName = user.UserName,
    Email = user.Email,
    PhoneNumber = user.PhoneNumber
   };

            return View(model);
        }

   // POST: Account/EditProfile
   [HttpPost]
 [Authorize]
[ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(EditProfileViewModel model)
   {
if (!ModelState.IsValid)
 {
 return View(model);
 }

var user = await _userManager.GetUserAsync(User);
            if (user == null)
   {
         return NotFound();
   }

      // Actualizar campos
            user.PhoneNumber = model.PhoneNumber;
      // El email y username no se pueden cambiar fácilmente con Identity,
   // requeriría reconfirmación

       var result = await _userManager.UpdateAsync(user);

     if (result.Succeeded)
   {
      TempData["success"] = "Perfil actualizado exitosamente";
     return RedirectToAction(nameof(Profile));
            }

       foreach (var error in result.Errors)
    {
     ModelState.AddModelError(string.Empty, error.Description);
   }

            return View(model);
    }

        // GET: Account/ChangePassword
   [HttpGet]
     [Authorize]
     public IActionResult ChangePassword()
  {
     return View();
 }

        // POST: Account/ChangePassword
      [HttpPost]
      [Authorize]
 [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
   if (!ModelState.IsValid)
      {
                return View(model);
   }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
    {
        return NotFound();
       }

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);

  if (result.Succeeded)
   {
await _signInManager.RefreshSignInAsync(user);
      _logger.LogInformation("Usuario cambió su contraseña: {Email}", user.Email);
    TempData["success"] = "Contraseña cambiada exitosamente";
     return RedirectToAction(nameof(Profile));
     }

        foreach (var error in result.Errors)
      {
  ModelState.AddModelError(string.Empty, error.Description);
    }

       return View(model);
        }
    }
}
