using System.Collections.Generic;
using System.Threading.Tasks;

namespace RestaurantReservationSystem.Domain.Services
{
    public interface IClienteService
    {
        /// <summary>
        /// Crea un nuevo cliente validando email único y formato de teléfono.
 /// </summary>
        /// <returns>Tupla con: exitoso, mensaje descriptivo, clienteId si fue exitoso</returns>
  Task<(bool exitoso, string mensaje, int? clienteId)> CrearClienteAsync(
   string nombre, 
     string email, 
    string telefono, 
            string observaciones);

        /// <summary>
        /// Obtiene el historial completo de reservas de un cliente.
 /// </summary>
   /// <returns>Lista con: fechaReserva, hora, mesa, personas, estado</returns>
     Task<IEnumerable<dynamic>> GetHistorialReservasAsync(int clienteId);
    }
}
