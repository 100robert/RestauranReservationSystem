using System;
using System.Threading.Tasks;

namespace RestaurantReservationSystem.Domain.Services
{
    public interface IHorarioService
    {
   /// <summary>
   /// Valida si la fecha y hora están dentro de los horarios de operación del restaurante.
    /// </summary>
    Task<bool> EstaDentroDeHorariosAsync(DateTime fecha, TimeSpan hora);

        /// <summary>
        /// Obtiene la capacidad máxima disponible para una fecha y hora específica.
     /// </summary>
        Task<int> ObtenerCapacidadDisponibleAsync(DateTime fecha, TimeSpan hora);

     /// <summary>
     /// Obtiene los horarios de apertura y cierre para un día específico.
 /// </summary>
        /// <returns>Tupla con: apertura, cierre</returns>
        Task<(TimeSpan apertura, TimeSpan cierre)> GetHorariosOperacionAsync(DayOfWeek dia);
    }
}
