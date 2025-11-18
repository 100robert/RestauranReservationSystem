using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RestaurantReservationSystem.Domain.Services
{
    public interface IReservaService
    {
      /// <summary>
    /// Crea una nueva reserva validando conflictos, disponibilidad, horarios y capacidad.
        /// </summary>
        /// <returns>Tupla con: exitoso, mensaje descriptivo, reservaId si fue exitoso</returns>
        Task<(bool exitoso, string mensaje, int? reservaId)> CrearReservaAsync(
            int clienteId, 
            int mesaId, 
        DateTime fecha, 
    TimeSpan hora, 
   int personas, 
    string observaciones,
    string userEmail,
    string userRole);

      /// <summary>
     /// Cancela una reserva existente, libera la mesa y actualiza el estado.
        /// </summary>
   /// <returns>Tupla con: exitoso, mensaje descriptivo</returns>
     Task<(bool exitoso, string mensaje)> CancelarReservaAsync(int reservaId);

        /// <summary>
        /// Obtiene el reporte de reservas de un mes específico.
    /// </summary>
        /// <returns>Lista con: fecha, mesaNumero, cliente, horaReserva, personas</returns>
        Task<IEnumerable<dynamic>> GetReporteMesesAsync(int mes, int año);

        /// <summary>
    /// Obtiene todas las reservas de un día específico.
        /// </summary>
        Task<IEnumerable<dynamic>> GetReservasDelDiaAsync(DateTime fecha);
    }
}
