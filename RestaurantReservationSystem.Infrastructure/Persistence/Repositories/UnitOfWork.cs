using System;
using System.Data.Entity;
using System.Threading.Tasks;
using RestaurantReservationSystem.Domain.Repositories;

namespace RestaurantReservationSystem.Infrastructure.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
  {
        private readonly RestaurantDbContext _context;
        private DbContextTransaction _transaction;

        // Repositories
      private IClienteRepository _clientes;
        private IMesaRepository _mesas;
   private IReservaRepository _reservas;
        private IHorarioRepository _horarios;
        private IUsuarioRepository _usuarios;

     public UnitOfWork(RestaurantDbContext context)
      {
 _context = context ?? throw new ArgumentNullException(nameof(context));
        }

     public IClienteRepository Clientes
        {
   get
            {
       if (_clientes == null)
      _clientes = new ClienteRepository(_context);
    return _clientes;
          }
        }

    public IMesaRepository Mesas
        {
  get
      {
    if (_mesas == null)
       _mesas = new MesaRepository(_context);
   return _mesas;
      }
      }

        public IReservaRepository Reservas
        {
        get
    {
if (_reservas == null)
    _reservas = new ReservaRepository(_context);
       return _reservas;
   }
        }

        public IHorarioRepository Horarios
        {
            get
    {
        if (_horarios == null)
              _horarios = new HorarioRepository(_context);
         return _horarios;
     }
        }

        public IUsuarioRepository Usuarios
        {
          get
     {
       if (_usuarios == null)
 _usuarios = new UsuarioRepository(_context);
      return _usuarios;
 }
        }

      public async Task<int> SaveChangesAsync()
        {
    try
      {
       return await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
    throw new Exception("Error al guardar los cambios en la base de datos", ex);
            }
        }

        public async Task BeginTransactionAsync()
   {
            try
        {
      if (_transaction != null)
     throw new InvalidOperationException("Ya existe una transacción activa");

   _transaction = _context.Database.BeginTransaction();
    await Task.CompletedTask;
            }
         catch (Exception ex)
     {
    throw new Exception("Error al iniciar la transacción", ex);
      }
        }

        public async Task CommitAsync()
        {
            try
            {
        if (_transaction == null)
    throw new InvalidOperationException("No hay ninguna transacción activa para confirmar");

     await _context.SaveChangesAsync();
  _transaction.Commit();
            }
 catch (Exception ex)
            {
  await RollbackAsync();
  throw new Exception("Error al confirmar la transacción", ex);
 }
            finally
            {
      if (_transaction != null)
      {
        _transaction.Dispose();
           _transaction = null;
 }
     }
        }

        public async Task RollbackAsync()
        {
        try
{
            if (_transaction != null)
  {
          _transaction.Rollback();
         _transaction.Dispose();
           _transaction = null;
            }
              await Task.CompletedTask;
 }
 catch (Exception ex)
{
                throw new Exception("Error al revertir la transacción", ex);
     }
}

        public void Dispose()
  {
          Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
        {
    if (_transaction != null)
    {
      _transaction.Dispose();
          _transaction = null;
             }

      if (_context != null)
        {
       _context.Dispose();
    }
            }
        }
    }
}
