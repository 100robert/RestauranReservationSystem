using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using RestaurantReservationSystem.Domain.Entities;
using RestaurantReservationSystem.Domain.Repositories;

namespace RestaurantReservationSystem.Infrastructure.Persistence.Repositories
{
    public class ReservaRepository : Repository<Reserva>, IReservaRepository
    {
        public ReservaRepository(RestaurantDbContext context) : base(context)
  {
        }

    public async Task<IEnumerable<Reserva>> GetReservasPorClienteAsync(int clienteId)
        {
  try
     {
    return await _dbSet
  .Include(r => r.Cliente)
   .Include(r => r.Mesa)
    .Where(r => r.ClienteId == clienteId && r.IsActive)
    .OrderByDescending(r => r.FechaReserva)
       .ToListAsync();
  }
   catch (Exception ex)
          {
       throw new Exception($"Error al obtener reservas del cliente ID: {clienteId}", ex);
          }
  }

    public async Task<IEnumerable<Reserva>> GetReservasPorMesaAsync(int mesaId)
        {
        try
   {
    return await _dbSet
       .Include(r => r.Cliente)
    .Include(r => r.Mesa)
       .Where(r => r.MesaId == mesaId && r.IsActive)
.OrderByDescending(r => r.FechaReserva)
    .ToListAsync();
  }
    catch (Exception ex)
      {
    throw new Exception($"Error al obtener reservas de la mesa ID: {mesaId}", ex);
      }
     }

  public async Task<IEnumerable<Reserva>> GetReservasPorFechaAsync(DateTime fecha)
     {
            try
            {
    return await _dbSet
       .Include(r => r.Cliente)
   .Include(r => r.Mesa)
      .Where(r => r.IsActive &&
          r.FechaReserva.Year == fecha.Year &&
     r.FechaReserva.Month == fecha.Month &&
      r.FechaReserva.Day == fecha.Day)
     .OrderBy(r => r.HoraReserva)
         .ToListAsync();
   }
  catch (Exception ex)
       {
  throw new Exception($"Error al obtener reservas para la fecha {fecha:yyyy-MM-dd}", ex);
  }
 }

        public async Task<IEnumerable<Reserva>> GetReservasConfirmadasAsync(DateTime fecha)
    {
   try
     {
     return await _dbSet
    .Include(r => r.Cliente)
       .Include(r => r.Mesa)
         .Where(r => r.IsActive &&
            r.Estado == "Confirmada" &&
 r.FechaReserva.Year == fecha.Year &&
    r.FechaReserva.Month == fecha.Month &&
            r.FechaReserva.Day == fecha.Day)
      .OrderBy(r => r.HoraReserva)
            .ToListAsync();
            }
      catch (Exception ex)
   {
   throw new Exception($"Error al obtener reservas confirmadas para la fecha {fecha:yyyy-MM-dd}", ex);
            }
 }

        public async Task<bool> HayConflictoAsync(int mesaId, DateTime fecha, TimeSpan hora)
        {
    try
 {
    // Verificar si existe alguna reserva confirmada para la misma mesa, fecha y hora
    var conflicto = await _dbSet
        .AnyAsync(r => r.IsActive &&
r.MesaId == mesaId &&
     r.FechaReserva.Year == fecha.Year &&
            r.FechaReserva.Month == fecha.Month &&
      r.FechaReserva.Day == fecha.Day &&
    r.HoraReserva == hora &&
    (r.Estado == "Confirmada" || r.Estado == "Ocupada"));

   return conflicto;
     }
    catch (Exception ex)
            {
      throw new Exception($"Error al verificar conflicto para mesa {mesaId} en fecha {fecha:yyyy-MM-dd} hora {hora}", ex);
  }
  }

        public async Task<IEnumerable<Reserva>> GetReservasDelMesAsync(int mes, int año)
        {
   try
{
   return await _dbSet
    .Include(r => r.Cliente)
          .Include(r => r.Mesa)
    .Include(r => r.Usuario)
       .Where(r => r.IsActive &&
        r.FechaReserva.Month == mes &&
   r.FechaReserva.Year == año)
  .OrderBy(r => r.FechaReserva)
     .ThenBy(r => r.HoraReserva)
    .ToListAsync();
  }
  catch (Exception ex)
            {
             throw new Exception($"Error al obtener reservas del mes {mes}/{año}", ex);
       }
        }
    }
}
