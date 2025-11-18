using System.Collections.Generic;
using System.Threading.Tasks;
using RestaurantReservationSystem.Domain.Entities;

namespace RestaurantReservationSystem.Domain.Repositories
{
    public interface IUsuarioRepository : IRepository<Usuario>
    {
        Task<Usuario> GetByEmailAsync(string email);
        Task<Usuario> GetByEmailWithRolAsync(string email);
        Task<IEnumerable<Usuario>> GetUsuariosPorRolAsync(string nombreRol);
        Task<int?> GetRolIdByNombreAsync(string nombreRol);
    }
}
