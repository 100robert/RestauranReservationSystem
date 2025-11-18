using System;

namespace RestaurantReservationSystem.Domain.Entities
{
public class Reserva : BaseEntity
    {
     public int ClienteId { get; set; }
        public int MesaId { get; set; }
        public int UsuarioId { get; set; }
        public DateTime FechaReserva { get; set; }
        public TimeSpan HoraReserva { get; set; }
        public int NumeroPersonas { get; set; }
        public string Estado { get; set; }
      public string Observaciones { get; set; }

  // Navigation properties
        public virtual Cliente Cliente { get; set; }
     public virtual Mesa Mesa { get; set; }
        public virtual Usuario Usuario { get; set; }

        public Reserva()
        {
    Estado = string.Empty;
 }
    }
}
