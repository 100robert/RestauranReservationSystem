using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using RestaurantReservationSystem.Domain.Entities;
using RestaurantReservationSystem.Domain.Repositories;

namespace RestaurantReservationSystem.Infrastructure.Persistence.Repositories
{
    public class MesaRepository : Repository<Mesa>, IMesaRepository
    {
        public MesaRepository(RestaurantDbContext context) : base(context)
  {
        }

        public async Task<IEnumerable<Mesa>> GetMesasDisponiblesAsync(DateTime fecha, TimeSpan hora, int capacidad)
        {
      try
         {
                // Obtener IDs de mesas que tienen reservas confirmadas en esa fecha/hora
            var mesasReservadas = await _context.Reservas
                  .Where(r => r.IsActive &&
 r.FechaReserva.Year == fecha.Year &&
       r.FechaReserva.Month == fecha.Month &&
          r.FechaReserva.Day == fecha.Day &&
       r.HoraReserva == hora &&
       (r.Estado == "Confirmada" || r.Estado == "Ocupada"))
     .Select(r => r.MesaId)
    .ToListAsync();

                // Obtener mesas disponibles que no estén en la lista de reservadas
  return await _dbSet
          .Where(m => m.IsActive &&
      m.Estado == "Disponible" &&
        m.Capacidad >= capacidad &&
    !mesasReservadas.Contains(m.Id))
 .ToListAsync();
            }
  catch (Exception ex)
            {
      throw new Exception($"Error al obtener mesas disponibles para fecha {fecha:yyyy-MM-dd} hora {hora}", ex);
     }
        }

      public async Task<IEnumerable<Mesa>> GetMesasPorZonaAsync(string zona)
    {
  try
  {
       if (string.IsNullOrWhiteSpace(zona))
   return new List<Mesa>();

         return await _dbSet
     .Where(m => m.Zona == zona && m.IsActive)
    .ToListAsync();
         }
      catch (Exception ex)
  {
    throw new Exception($"Error al obtener mesas por zona: {zona}", ex);
       }
    }

        public async Task<int> GetCapacidadTotalAsync()
 {
      try
  {
           return await _dbSet
    .Where(m => m.IsActive)
   .SumAsync(m => m.Capacidad);
       }
   catch (Exception ex)
     {
   throw new Exception("Error al calcular capacidad total de mesas", ex);
   }
        }

        public async Task<IEnumerable<Mesa>> GetMesasOcupadasAsync(DateTime fecha)
   {
   try
  {
         // Obtener mesas que tienen el estado "Ocupada"
    // o que tienen una reserva confirmada para esa fecha
   var mesasConReserva = await _context.Reservas
           .Where(r => r.IsActive &&
      r.FechaReserva.Year == fecha.Year &&
           r.FechaReserva.Month == fecha.Month &&
        r.FechaReserva.Day == fecha.Day &&
     (r.Estado == "Confirmada" || r.Estado == "Ocupada"))
  .Select(r => r.MesaId)
    .Distinct()
          .ToListAsync();

                return await _dbSet
    .Where(m => m.IsActive &&
  (m.Estado == "Ocupada" || mesasConReserva.Contains(m.Id)))
        .ToListAsync();
    }
            catch (Exception ex)
  {
      throw new Exception($"Error al obtener mesas ocupadas para fecha {fecha:yyyy-MM-dd}", ex);
            }
        }
    }
}
