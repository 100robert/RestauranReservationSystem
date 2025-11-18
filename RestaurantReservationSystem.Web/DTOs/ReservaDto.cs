using System;

namespace RestaurantReservationSystem.Web.DTOs
{
    /// <summary>
    /// DTO para mostrar información de una reserva
    /// </summary>
    public class ReservaDto
    {
        public int Id { get; set; }
        
 public string ClienteNombre { get; set; }
   
        public int MesaNumero { get; set; }
     
        public DateTime FechaReserva { get; set; }
    
     public TimeSpan HoraReserva { get; set; }
        
     public int NumeroPersonas { get; set; }
      
        public string Estado { get; set; }
      
    public string Observaciones { get; set; }
    }
}
