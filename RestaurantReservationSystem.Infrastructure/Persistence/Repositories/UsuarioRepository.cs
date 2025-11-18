using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using RestaurantReservationSystem.Domain.Entities;
using RestaurantReservationSystem.Domain.Repositories;

namespace RestaurantReservationSystem.Infrastructure.Persistence.Repositories
{
    public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
    {
        public UsuarioRepository(RestaurantDbContext context) : base(context)
   {
        }

     public async Task<Usuario> GetByEmailAsync(string email)
        {
       try
     {
if (string.IsNullOrWhiteSpace(email))
         return null;

        return await _dbSet
     .Include(u => u.Rol)
       .Where(u => u.Email.ToLower() == email.ToLower() && u.IsActive)
    .FirstOrDefaultAsync();
  }
    catch (Exception ex)
{
    throw new Exception($"Error al buscar usuario por email: {email}", ex);
      }
        }

        public async Task<Usuario> GetByEmailWithRolAsync(string email)
        {
   try
       {
     if (string.IsNullOrWhiteSpace(email))
        return null;

   return await _dbSet
         .Include(u => u.Rol)
      .Where(u => u.Email.ToLower() == email.ToLower() && u.IsActive)
     .FirstOrDefaultAsync();
  }
   catch (Exception ex)
      {
     throw new Exception($"Error al buscar usuario con rol por email: {email}", ex);
  }
   }

        public async Task<IEnumerable<Usuario>> GetUsuariosPorRolAsync(string nombreRol)
        {
     try
  {
  if (string.IsNullOrWhiteSpace(nombreRol))
            return new List<Usuario>();

    return await _dbSet
     .Include(u => u.Rol)
      .Where(u => u.IsActive && u.Rol.Nombre == nombreRol)
   .ToListAsync();
 }
            catch (Exception ex)
   {
    throw new Exception($"Error al obtener usuarios por rol: {nombreRol}", ex);
 }
        }

   public async Task<int?> GetRolIdByNombreAsync(string nombreRol)
{
    try
    {
        if (string.IsNullOrWhiteSpace(nombreRol)) return null;

        var rol = await _context.Roles
            .Where(r => r.IsActive && r.Nombre == nombreRol)
            .FirstOrDefaultAsync();

        return rol?.Id;
    }
    catch (Exception ex)
    {
        throw new Exception($"Error al obtener RolId por nombre de rol: {nombreRol}", ex);
    }
}

  public override async Task<Usuario> AddAsync(Usuario entity)
 {
    try
 {
      if (entity == null)
     throw new ArgumentNullException(nameof(entity));

      // Validar que no exista otro usuario con el mismo email
    var existeEmail = await _dbSet
     .AnyAsync(u => u.Email.ToLower() == entity.Email.ToLower() && u.IsActive);

       if (existeEmail)
  throw new InvalidOperationException($"Ya existe un usuario con el email: {entity.Email}");

    return await base.AddAsync(entity);
   }
catch (InvalidOperationException)
          {
       throw;
  }
  catch (Exception ex)
      {
      throw new Exception("Error al agregar usuario", ex);
     }
        }
    }
}
