using System;
using System.Threading.Tasks;
using RestaurantReservationSystem.Domain.Entities;

namespace RestaurantReservationSystem.Domain.Repositories
{
  public interface IHorarioRepository : IRepository<Horario>
    {
        Task<Horario> GetHorarioPorDiaAsync(DayOfWeek dia);
        Task<int> GetCapacidadDisponibleAsync(DayOfWeek dia);
    }
}
