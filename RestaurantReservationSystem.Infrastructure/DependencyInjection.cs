using System;
using RestaurantReservationSystem.Domain.Repositories;
using RestaurantReservationSystem.Infrastructure.Persistence;
using RestaurantReservationSystem.Infrastructure.Persistence.Repositories;

namespace RestaurantReservationSystem.Infrastructure
{
 /// <summary>
 /// Factory para crear instancias de repositorios y Unit of Work
 /// Compatible con .NET Framework4.7.2
 /// </summary>
 public static class DependencyInjection
 {
 /// <summary>
 /// Crea una nueva instancia de RestaurantDbContext
 /// </summary>
 public static RestaurantDbContext CreateDbContext()
 {
 return new RestaurantDbContext();
 }

 /// <summary>
 /// Crea una nueva instancia de UnitOfWork
 /// </summary>
 public static IUnitOfWork CreateUnitOfWork()
 {
 var context = CreateDbContext();
 return new UnitOfWork(context);
 }

 /// <summary>
 /// Crea una nueva instancia de UnitOfWork con un contexto específico
 /// </summary>
 public static IUnitOfWork CreateUnitOfWork(RestaurantDbContext context)
 {
 if (context == null)
 throw new ArgumentNullException(nameof(context));

 return new UnitOfWork(context);
 }

 /// <summary>
 /// Crea un repositorio de clientes
 /// </summary>
 public static IClienteRepository CreateClienteRepository(RestaurantDbContext context = null)
 {
 return new ClienteRepository(context ?? CreateDbContext());
 }

 /// <summary>
 /// Crea un repositorio de mesas
 /// </summary>
 public static IMesaRepository CreateMesaRepository(RestaurantDbContext context = null)
 {
 return new MesaRepository(context ?? CreateDbContext());
 }

 /// <summary>
 /// Crea un repositorio de reservas
 /// </summary>
 public static IReservaRepository CreateReservaRepository(RestaurantDbContext context = null)
 {
 return new ReservaRepository(context ?? CreateDbContext());
 }

 /// <summary>
 /// Crea un repositorio de horarios
 /// </summary>
 public static IHorarioRepository CreateHorarioRepository(RestaurantDbContext context = null)
 {
 return new HorarioRepository(context ?? CreateDbContext());
 }

 /// <summary>
 /// Crea un repositorio de usuarios
 /// </summary>
 public static IUsuarioRepository CreateUsuarioRepository(RestaurantDbContext context = null)
 {
 return new UsuarioRepository(context ?? CreateDbContext());
 }

 #region Uso Manual (Sin contenedor DI)

 /// <summary>
 /// Ejemplo de uso manual sin contenedor de DI
 /// </summary>
 public static class ManualExample
 {
 public static void EjemploDeUso()
 {
 // Opción1: Crear UnitOfWork directamente
 using (var unitOfWork = DependencyInjection.CreateUnitOfWork())
 {
 var clientes = unitOfWork.Clientes.GetAllAsync().Result;
 // ... usar repositorios
 }

 // Opción2: Compartir contexto entre repositorios
 using (var context = DependencyInjection.CreateDbContext())
 using (var unitOfWork = DependencyInjection.CreateUnitOfWork(context))
 {
 var reserva = new Domain.Entities.Reserva
 {
 // ... propiedades
 };

 unitOfWork.Reservas.AddAsync(reserva).Wait();
 unitOfWork.SaveChangesAsync().Wait();
 }

 // Opción3: Con transacciones
 using (var unitOfWork = DependencyInjection.CreateUnitOfWork())
 {
 try
 {
 unitOfWork.BeginTransactionAsync().Wait();

 // ... operaciones

 unitOfWork.CommitAsync().Wait();
 }
 catch
 {
 unitOfWork.RollbackAsync().Wait();
 throw;
 }
 }
 }
 }

 #endregion
 }
}
