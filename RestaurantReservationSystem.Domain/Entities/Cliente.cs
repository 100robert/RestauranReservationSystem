using System.Collections.Generic;

namespace RestaurantReservationSystem.Domain.Entities
{
    public class Cliente : BaseEntity
    {
  public string Nombre { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public string Observaciones { get; set; }

        // Navigation properties
        public virtual ICollection<Reserva> Reservas { get; set; }

        public Cliente()
  {
            Nombre = string.Empty;
   Email = string.Empty;
            Reservas = new List<Reserva>();
        }
 }
}
