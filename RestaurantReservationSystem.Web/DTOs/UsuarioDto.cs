namespace RestaurantReservationSystem.Web.DTOs
{
    /// <summary>
    /// DTO para mostrar información de un usuario
    /// </summary>
    public class UsuarioDto
    {
    public int Id { get; set; }
      
   public string NombreCompleto { get; set; }
        
  public string Email { get; set; }
   
 public string Telefono { get; set; }
      
        public string RolNombre { get; set; }
    }
}
