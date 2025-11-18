using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RestaurantReservationSystem.Domain.Entities;

namespace RestaurantReservationSystem.Domain.Repositories
{
    public interface IReservaRepository : IRepository<Reserva>
    {
 Task<IEnumerable<Reserva>> GetReservasPorClienteAsync(int clienteId);
        Task<IEnumerable<Reserva>> GetReservasPorMesaAsync(int mesaId);
        Task<IEnumerable<Reserva>> GetReservasPorFechaAsync(DateTime fecha);
        Task<IEnumerable<Reserva>> GetReservasConfirmadasAsync(DateTime fecha);
      Task<bool> HayConflictoAsync(int mesaId, DateTime fecha, TimeSpan hora);
        Task<IEnumerable<Reserva>> GetReservasDelMesAsync(int mes, int año);
    }
}
