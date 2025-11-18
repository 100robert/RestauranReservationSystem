using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RestaurantReservationSystem.Domain.Repositories;
using RestaurantReservationSystem.Domain.Services;

namespace RestaurantReservationSystem.Infrastructure.Services
{
    public class MesaService : IMesaService
    {
   private readonly IUnitOfWork _unitOfWork;

    public MesaService(IUnitOfWork unitOfWork)
        {
   _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
  }

        public async Task<IEnumerable<dynamic>> ObtenerMesasDisponiblesAsync(
  DateTime fecha, 
    TimeSpan hora, 
   int capacidad)
  {
   try
    {
    if (capacidad <= 0)
     throw new ArgumentException("La capacidad debe ser mayor a cero", nameof(capacidad));

     var mesas = await _unitOfWork.Mesas.GetMesasDisponiblesAsync(fecha, hora, capacidad);

                // Usar propiedades que el JS de la vista espera: id, numero, capacidad, zona, estado
                var resultado = mesas.Select(m => new
    {
    id = m.Id,
          numero = m.Numero,
       capacidad = m.Capacidad,
    zona = m.Zona,
 estado = m.Estado
     }).ToList();

    return resultado;
  }
      catch (Exception ex)
     {
    throw new Exception($"Error al obtener mesas disponibles: {ex.Message}", ex);
      }
        }

   public async Task<bool> EsMesaValidaAsync(int mesaId, int capacidad)
        {
  try
   {
     if (capacidad <= 0)
     return false;

    var mesa = await _unitOfWork.Mesas.GetByIdAsync(mesaId);

        if (mesa == null)
       return false;

 if (!mesa.IsActive)
       return false;

       if (mesa.Estado == "Mantenimiento")
       return false;

      if (mesa.Capacidad < capacidad)
      return false;

       return true;
       }
   catch (Exception)
 {
   return false;
      }
        }

    public async Task<(bool exitoso, string mensaje)> MarcarMesaOcupadaAsync(int mesaId)
        {
   try
     {
        // 1. Obtener la mesa
 var mesa = await _unitOfWork.Mesas.GetByIdAsync(mesaId);
    if (mesa == null)
    return (false, "La mesa no existe o está inactiva");

       // 2. Validar estado actual
 if (mesa.Estado == "Ocupada")
    return (false, "La mesa ya está ocupada");

  if (mesa.Estado == "Mantenimiento")
    return (false, "La mesa está en mantenimiento y no puede ser ocupada");

      // 3. Cambiar estado
        mesa.Estado = "Ocupada";
  mesa.UpdatedAt = DateTime.Now;
    await _unitOfWork.Mesas.UpdateAsync(mesa);
  await _unitOfWork.SaveChangesAsync();

    return (true, "Mesa marcada como ocupada exitosamente");
   }
            catch (Exception ex)
   {
  return (false, $"Error al marcar mesa como ocupada: {ex.Message}");
   }
        }

   public async Task<(bool exitoso, string mensaje)> LiberarMesaAsync(int mesaId)
 {
  try
     {
  // 1. Obtener la mesa
   var mesa = await _unitOfWork.Mesas.GetByIdAsync(mesaId);
    if (mesa == null)
    return (false, "La mesa no existe o está inactiva");

 // 2. Validar estado actual
    if (mesa.Estado == "Disponible")
       return (false, "La mesa ya está disponible");

      if (mesa.Estado == "Mantenimiento")
   return (false, "La mesa está en mantenimiento y debe ser revisada antes de liberarla");

       // 3. Cambiar estado
    mesa.Estado = "Disponible";
  mesa.UpdatedAt = DateTime.Now;
       await _unitOfWork.Mesas.UpdateAsync(mesa);
  await _unitOfWork.SaveChangesAsync();

     return (true, "Mesa liberada exitosamente");
  }
      catch (Exception ex)
  {
      return (false, $"Error al liberar mesa: {ex.Message}");
   }
        }
    }
}
