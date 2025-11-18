using System.Collections.Generic;
using System.Threading.Tasks;
using RestaurantReservationSystem.Domain.Entities;

namespace RestaurantReservationSystem.Domain.Repositories
{
    public interface IClienteRepository : IRepository<Cliente>
    {
        Task<Cliente> GetByEmailAsync(string email);
     Task<Cliente> GetByTelefonoAsync(string telefono);
        Task<IEnumerable<Cliente>> GetClientesConReservasAsync(int mes, int año);
      Task<Cliente> GetClienteFreuenteAsync();
    }
}
