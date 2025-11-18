using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using RestaurantReservationSystem.Domain.Entities;
using RestaurantReservationSystem.Domain.Repositories;

namespace RestaurantReservationSystem.Infrastructure.Persistence.Repositories
{
    public class ClienteRepository : Repository<Cliente>, IClienteRepository
    {
        public ClienteRepository(RestaurantDbContext context) : base(context)
        {
        }

        public async Task<Cliente> GetByEmailAsync(string email)
  {
       try
            {
      if (string.IsNullOrWhiteSpace(email))
      return null;

         return await _dbSet
     .Where(c => c.Email.ToLower() == email.ToLower() && c.IsActive)
   .FirstOrDefaultAsync();
        }
     catch (Exception ex)
 {
         throw new Exception($"Error al buscar cliente por email: {email}", ex);
            }
        }

      public async Task<Cliente> GetByTelefonoAsync(string telefono)
    {
         try
       {
  if (string.IsNullOrWhiteSpace(telefono))
             return null;

return await _dbSet
         .Where(c => c.Telefono == telefono && c.IsActive)
   .FirstOrDefaultAsync();
 }
            catch (Exception ex)
  {
       throw new Exception($"Error al buscar cliente por teléfono: {telefono}", ex);
     }
        }

        public async Task<IEnumerable<Cliente>> GetClientesConReservasAsync(int mes, int año)
 {
            try
   {
return await _dbSet
      .Include(c => c.Reservas)
         .Where(c => c.IsActive && 
         c.Reservas.Any(r => r.FechaReserva.Month == mes && 
       r.FechaReserva.Year == año &&
      r.IsActive))
           .ToListAsync();
    }
        catch (Exception ex)
      {
    throw new Exception($"Error al obtener clientes con reservas para {mes}/{año}", ex);
    }
 }

      public async Task<Cliente> GetClienteFreuenteAsync()
  {
   try
            {
        // Obtener el cliente con más reservas
                var clienteConMasReservas = await _dbSet
 .Include(c => c.Reservas)
         .Where(c => c.IsActive)
      .Select(c => new
    {
        Cliente = c,
    CantidadReservas = c.Reservas.Count(r => r.IsActive)
         })
   .OrderByDescending(x => x.CantidadReservas)
    .FirstOrDefaultAsync();

     return clienteConMasReservas?.Cliente;
        }
      catch (Exception ex)
        {
       throw new Exception("Error al obtener el cliente frecuente", ex);
   }
        }
    }
}
