using System;
using System.Threading.Tasks;
using RestaurantReservationSystem.Domain.Repositories;
using RestaurantReservationSystem.Domain.Services;

namespace RestaurantReservationSystem.Infrastructure.Services
{
    public class HorarioService : IHorarioService
    {
private readonly IUnitOfWork _unitOfWork;

 public HorarioService(IUnitOfWork unitOfWork)
        {
   _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
 }

   public async Task<bool> EstaDentroDeHorariosAsync(DateTime fecha, TimeSpan hora)
  {
       try
 {
  // Obtener el día de la semana de la fecha
      var diaSemana = fecha.DayOfWeek;

  // Obtener el horario configurado para ese día
     var horario = await _unitOfWork.Horarios.GetHorarioPorDiaAsync(diaSemana);

        // Si no hay horario configurado para ese día, el restaurante no opera
     if (horario == null)
     return false;

       // Validar que la hora esté dentro del rango
      if (hora < horario.HoraApertura)
       return false;

      if (hora > horario.HoraCierre)
   return false;

   return true;
   }
            catch (Exception ex)
  {
       throw new Exception($"Error al validar horarios para fecha {fecha:yyyy-MM-dd} hora {hora}: {ex.Message}", ex);
       }
        }

   public async Task<int> ObtenerCapacidadDisponibleAsync(DateTime fecha, TimeSpan hora)
   {
try
  {
      // Validar primero que esté dentro de horarios
      bool dentroDeHorario = await EstaDentroDeHorariosAsync(fecha, hora);
        if (!dentroDeHorario)
 return 0;

  // Obtener el día de la semana
        var diaSemana = fecha.DayOfWeek;

      // Obtener capacidad del horario
     int capacidad = await _unitOfWork.Horarios.GetCapacidadDisponibleAsync(diaSemana);

    return capacidad;
   }
    catch (Exception ex)
     {
   throw new Exception($"Error al obtener capacidad disponible para fecha {fecha:yyyy-MM-dd} hora {hora}: {ex.Message}", ex);
  }
        }

   public async Task<(TimeSpan apertura, TimeSpan cierre)> GetHorariosOperacionAsync(DayOfWeek dia)
     {
    try
   {
   // Obtener el horario configurado para el día
    var horario = await _unitOfWork.Horarios.GetHorarioPorDiaAsync(dia);

 if (horario == null)
       throw new Exception($"No hay horario configurado para el día {dia}");

  return (horario.HoraApertura, horario.HoraCierre);
  }
   catch (Exception ex)
   {
   throw new Exception($"Error al obtener horarios de operación para el día {dia}: {ex.Message}", ex);
    }
        }
    }
}
