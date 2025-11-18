using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RestaurantReservationSystem.Domain.Entities;

namespace RestaurantReservationSystem.Domain.Repositories
{
  public interface IMesaRepository : IRepository<Mesa>
    {
        Task<IEnumerable<Mesa>> GetMesasDisponiblesAsync(DateTime fecha, TimeSpan hora, int capacidad);
        Task<IEnumerable<Mesa>> GetMesasPorZonaAsync(string zona);
     Task<int> GetCapacidadTotalAsync();
        Task<IEnumerable<Mesa>> GetMesasOcupadasAsync(DateTime fecha);
    }
}
