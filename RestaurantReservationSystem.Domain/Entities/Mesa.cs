using System.Collections.Generic;

namespace RestaurantReservationSystem.Domain.Entities
{
    public class Mesa : BaseEntity
    {
        public int Numero { get; set; }
        public int Capacidad { get; set; }
        public string Zona { get; set; }
        public string Estado { get; set; }

        // Navigation properties
        public virtual ICollection<Reserva> Reservas { get; set; }

        public Mesa()
        {
            Zona = string.Empty;
            Estado = string.Empty;
            Reservas = new List<Reserva>();
        }
    }
}
