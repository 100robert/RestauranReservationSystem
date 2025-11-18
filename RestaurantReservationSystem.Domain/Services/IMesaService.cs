using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RestaurantReservationSystem.Domain.Services
{
    public interface IMesaService
    {
   /// <summary>
        /// Obtiene las mesas disponibles para una fecha, hora y capacidad específica.
  /// </summary>
        /// <returns>Lista con: mesaId, numero, capacidad, zona</returns>
   Task<IEnumerable<dynamic>> ObtenerMesasDisponiblesAsync(
   DateTime fecha, 
     TimeSpan hora, 
   int capacidad);

        /// <summary>
        /// Valida si una mesa existe, está activa y tiene la capacidad adecuada.
        /// </summary>
        Task<bool> EsMesaValidaAsync(int mesaId, int capacidad);

 /// <summary>
   /// Marca una mesa como ocupada.
        /// </summary>
        /// <returns>Tupla con: exitoso, mensaje descriptivo</returns>
        Task<(bool exitoso, string mensaje)> MarcarMesaOcupadaAsync(int mesaId);

      /// <summary>
   /// Libera una mesa marcándola como disponible.
     /// </summary>
   /// <returns>Tupla con: exitoso, mensaje descriptivo</returns>
   Task<(bool exitoso, string mensaje)> LiberarMesaAsync(int mesaId);
    }
}
