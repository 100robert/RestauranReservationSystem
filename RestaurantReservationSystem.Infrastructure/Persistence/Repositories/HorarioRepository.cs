using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using RestaurantReservationSystem.Domain.Entities;
using RestaurantReservationSystem.Domain.Repositories;

namespace RestaurantReservationSystem.Infrastructure.Persistence.Repositories
{
    public class HorarioRepository : Repository<Horario>, IHorarioRepository
  {
        public HorarioRepository(RestaurantDbContext context) : base(context)
        {
    }

        public async Task<Horario> GetHorarioPorDiaAsync(DayOfWeek dia)
   {
   try
   {
    return await _dbSet
      .Where(h => h.Dia == dia && h.IsActive)
.FirstOrDefaultAsync();
   }
  catch (Exception ex)
    {
    throw new Exception($"Error al obtener horario para el día: {dia}", ex);
   }
     }

        public async Task<int> GetCapacidadDisponibleAsync(DayOfWeek dia)
        {
     try
      {
 var horario = await GetHorarioPorDiaAsync(dia);
         
  if (horario == null)
  return 0;

        return horario.CapacidadMaxima;
            }
  catch (Exception ex)
       {
     throw new Exception($"Error al obtener capacidad disponible para el día: {dia}", ex);
    }
  }
    }
}
