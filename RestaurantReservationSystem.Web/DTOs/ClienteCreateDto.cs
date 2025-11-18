using System.ComponentModel.DataAnnotations;

namespace RestaurantReservationSystem.Web.DTOs
{
    /// <summary>
    /// DTO para crear un nuevo cliente
    /// </summary>
    public class ClienteCreateDto
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        [MinLength(3, ErrorMessage = "El nombre debe tener al menos 3 caracteres")]
   [StringLength(200, ErrorMessage = "El nombre no puede exceder 200 caracteres")]
      public string Nombre { get; set; }

[Required(ErrorMessage = "El email es requerido")]
   [EmailAddress(ErrorMessage = "El formato del email no es válido")]
 [StringLength(255, ErrorMessage = "El email no puede exceder 255 caracteres")]
 public string Email { get; set; }

        [Required(ErrorMessage = "El teléfono es requerido")]
   [RegularExpression(@"^\+?\d{7,15}$", ErrorMessage = "El teléfono debe tener 7 a 15 dígitos y opcionalmente comenzar con +")]
     [StringLength(20, ErrorMessage = "El teléfono no puede exceder 20 caracteres")]
        public string Telefono { get; set; }

  [StringLength(1000, ErrorMessage = "Las observaciones no pueden exceder 1000 caracteres")]
   public string Observaciones { get; set; }
    }
}
