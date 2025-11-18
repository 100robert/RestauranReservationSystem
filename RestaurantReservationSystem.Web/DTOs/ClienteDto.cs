using System.ComponentModel.DataAnnotations;

namespace RestaurantReservationSystem.Web.DTOs
{
    /// <summary>
    /// DTO para mostrar información de un cliente
    /// </summary>
    public class ClienteDto
  {
        public int Id { get; set; }
   
   public string Nombre { get; set; }
        
        public string Email { get; set; }
        
        public string Telefono { get; set; }
        
        public string Observaciones { get; set; }
    }
}
