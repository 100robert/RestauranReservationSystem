using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using RestaurantReservationSystem.Domain.Entities;
using RestaurantReservationSystem.Domain.Repositories;

namespace RestaurantReservationSystem.Infrastructure.Persistence.Repositories
{
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
     protected readonly RestaurantDbContext _context;
    protected readonly DbSet<T> _dbSet;

        public Repository(RestaurantDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
   _dbSet = _context.Set<T>();
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
  try
 {
       return await _dbSet
          .Where(e => e.IsActive)
     .ToListAsync();
          }
     catch (Exception ex)
 {
           throw new Exception($"Error al obtener todos los registros de {typeof(T).Name}", ex);
    }
        }

        public virtual async Task<T> GetByIdAsync(int id)
        {
            try
            {
      var entity = await _dbSet.FindAsync(id);
          
    if (entity != null && !entity.IsActive)
          return null;

    return entity;
            }
  catch (Exception ex)
         {
     throw new Exception($"Error al obtener el registro con ID {id} de {typeof(T).Name}", ex);
            }
  }

        public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
  try
       {
        return await _dbSet
          .Where(predicate)
         .Where(e => e.IsActive)
            .ToListAsync();
            }
  catch (Exception ex)
            {
                throw new Exception($"Error al buscar registros en {typeof(T).Name}", ex);
  }
        }

        public virtual async Task<T> AddAsync(T entity)
        {
            try
     {
              if (entity == null)
      throw new ArgumentNullException(nameof(entity));

  entity.CreatedAt = DateTime.Now;
 entity.UpdatedAt = DateTime.Now;
          entity.IsActive = true;

     _dbSet.Add(entity);
  await _context.SaveChangesAsync();

      return entity;
       }
   catch (Exception ex)
            {
         throw new Exception($"Error al agregar registro en {typeof(T).Name}", ex);
            }
        }

     public virtual async Task UpdateAsync(T entity)
  {
            try
          {
        if (entity == null)
          throw new ArgumentNullException(nameof(entity));

                entity.UpdatedAt = DateTime.Now;

         _context.Entry(entity).State = EntityState.Modified;
   await _context.SaveChangesAsync();
   }
      catch (Exception ex)
            {
         throw new Exception($"Error al actualizar registro en {typeof(T).Name}", ex);
    }
        }

        public virtual async Task DeleteAsync(T entity)
  {
            try
      {
        if (entity == null)
 throw new ArgumentNullException(nameof(entity));

    // Soft delete - solo marca como inactivo
       entity.IsActive = false;
           entity.UpdatedAt = DateTime.Now;

      _context.Entry(entity).State = EntityState.Modified;
      await _context.SaveChangesAsync();
    }
         catch (Exception ex)
  {
  throw new Exception($"Error al eliminar (soft delete) registro en {typeof(T).Name}", ex);
            }
 }

    public virtual async Task<int> CountAsync()
        {
            try
  {
    return await _dbSet
              .Where(e => e.IsActive)
   .CountAsync();
   }
            catch (Exception ex)
            {
        throw new Exception($"Error al contar registros en {typeof(T).Name}", ex);
    }
 }
    }
}
