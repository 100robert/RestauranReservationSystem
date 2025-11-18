using System.ComponentModel.DataAnnotations;

namespace RestaurantReservationSystem.Web.Models
{
    /// <summary>
    /// ViewModel para registro de usuarios
    /// </summary>
    public class RegisterViewModel
    {
 [Required(ErrorMessage = "El email es requerido")]
     [EmailAddress(ErrorMessage = "Email inválido")]
  [Display(Name = "Email")]
public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es requerida")]
        [StringLength(100, ErrorMessage = "La {0} debe tener al menos {2} y máximo {1} caracteres.", MinimumLength = 6)]
        [DataType(DataType.Password)]
 [Display(Name = "Contraseña")]
     public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirmar contraseña")]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden")]
     public string ConfirmPassword { get; set; } = string.Empty;
    }

    /// <summary>
 /// ViewModel para inicio de sesión
    /// </summary>
    public class LoginViewModel
    {
  [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "Email inválido")]
 [Display(Name = "Email")]
public string Email { get; set; } = string.Empty;

   [Required(ErrorMessage = "La contraseña es requerida")]
        [DataType(DataType.Password)]
 [Display(Name = "Contraseña")]
     public string Password { get; set; } = string.Empty;

  [Display(Name = "Recordarme")]
      public bool RememberMe { get; set; }
    }

    /// <summary>
    /// ViewModel para perfil de usuario
    /// </summary>
public class ProfileViewModel
    {
        public string? Email { get; set; }
  public string? UserName { get; set; }
        public bool EmailConfirmed { get; set; }
    public string? PhoneNumber { get; set; }
   public bool TwoFactorEnabled { get; set; }
    }

    /// <summary>
    /// ViewModel para editar perfil
    /// </summary>
    public class EditProfileViewModel
 {
        [Display(Name = "Nombre de Usuario")]
     public string? UserName { get; set; }

  [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string? Email { get; set; }

        [Display(Name = "Teléfono")]
        [Phone(ErrorMessage = "Número de teléfono inválido")]
        public string? PhoneNumber { get; set; }
    }

    /// <summary>
/// ViewModel para cambio de contraseña
  /// </summary>
    public class ChangePasswordViewModel
 {
        [Required(ErrorMessage = "La contraseña actual es requerida")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña actual")]
    public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "La nueva contraseña es requerida")]
     [StringLength(100, ErrorMessage = "La {0} debe tener al menos {2} y máximo {1} caracteres.", MinimumLength = 6)]
   [DataType(DataType.Password)]
  [Display(Name = "Nueva contraseña")]
 public string NewPassword { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirmar nueva contraseña")]
        [Compare("NewPassword", ErrorMessage = "Las contraseñas no coinciden")]
      public string ConfirmPassword { get; set; } = string.Empty;
  }
}
