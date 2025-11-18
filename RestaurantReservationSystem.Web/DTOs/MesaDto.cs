namespace RestaurantReservationSystem.Web.DTOs
{
    /// <summary>
    /// DTO para mostrar información de una mesa
    /// </summary>
    public class MesaDto
    {
   public int Id { get; set; }
      
        public int Numero { get; set; }
        
        public int Capacidad { get; set; }
        
        public string Zona { get; set; }

  public string Estado { get; set; }
    }
}
