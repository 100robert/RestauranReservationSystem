using System;

namespace RestaurantReservationSystem.Web.DTOs
{
    /// <summary>
    /// DTO para mostrar información de un horario
    /// </summary>
    public class HorarioDto
    {
  public int Id { get; set; }
        
     public TimeSpan HoraApertura { get; set; }
   
   public TimeSpan HoraCierre { get; set; }
      
  public int CapacidadMaximaDisponible { get; set; }
      
        public string Dia { get; set; }
    }
}
