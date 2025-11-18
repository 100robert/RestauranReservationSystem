using System;

namespace RestaurantReservationSystem.Domain.Entities
{
    public class Horario : BaseEntity
    {
        public TimeSpan HoraApertura { get; set; }
        public TimeSpan HoraCierre { get; set; }
        public int CapacidadMaxima { get; set; }
        public DayOfWeek Dia { get; set; }
    }
}
