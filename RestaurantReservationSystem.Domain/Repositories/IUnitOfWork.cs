using System;
using System.Threading.Tasks;

namespace RestaurantReservationSystem.Domain.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
   // Repositories
   IClienteRepository Clientes { get; }
    IMesaRepository Mesas { get; }
   IReservaRepository Reservas { get; }
  IHorarioRepository Horarios { get; }
     IUsuarioRepository Usuarios { get; }

        // Unit of Work methods
        Task<int> SaveChangesAsync();
      Task BeginTransactionAsync();
   Task CommitAsync();
        Task RollbackAsync();
    }
}
