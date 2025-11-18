using System.Collections.Generic;
namespace RestaurantReservationSystem.Domain.Entities
{
    public class Usuario : BaseEntity
    {
        public string NombreUsuario { get; set; }      //  AGREGAR ESTA LÍNEA
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Telefono { get; set; }
        public int RolId { get; set; }

        // Navigation properties
        public virtual Rol Rol { get; set; }
        public virtual ICollection<Reserva> Reservas { get; set; }

        public Usuario()
        {
            NombreUsuario = string.Empty;              // AGREGAR ESTA LÍNEA
            NombreCompleto = string.Empty;
            Email = string.Empty;
            PasswordHash = string.Empty;
            Reservas = new List<Reserva>();
        }
    }
}