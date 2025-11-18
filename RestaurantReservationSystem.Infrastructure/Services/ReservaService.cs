using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RestaurantReservationSystem.Domain.Entities;
using RestaurantReservationSystem.Domain.Repositories;
using RestaurantReservationSystem.Domain.Services;

namespace RestaurantReservationSystem.Infrastructure.Services
{
    public class ReservaService : IReservaService
    {
    private readonly IUnitOfWork _unitOfWork;
      private readonly IHorarioService _horarioService;
      private readonly IUsuarioRepository _usuarioRepository;

        public ReservaService(IUnitOfWork unitOfWork, IHorarioService horarioService)
     {
       _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _horarioService = horarioService ?? throw new ArgumentNullException(nameof(horarioService));
            _usuarioRepository = unitOfWork.Usuarios; // bridge
        }

        public async Task<(bool exitoso, string mensaje, int? reservaId)> CrearReservaAsync(
  int clienteId, 
int mesaId, 
       DateTime fecha, 
            TimeSpan hora, 
 int personas, 
            string observaciones, 
            string userEmail,
            string userRole)
        {
     try
       {
    // Validar que el número de personas sea válido
           if (personas <= 0)
        return (false, "El número de personas debe ser mayor a cero", null);

     // Validar que la fecha sea futura
       if (fecha.Date < DateTime.Now.Date)
            return (false, "La fecha de reserva debe ser hoy o en el futuro", null);

   // 1. Validar que Cliente exista
    var cliente = await _unitOfWork.Clientes.GetByIdAsync(clienteId);
                if (cliente == null)
   return (false, "El cliente no existe o está inactivo", null);

   // 2. Validar que Mesa exista y tenga capacidad suficiente
      var mesa = await _unitOfWork.Mesas.GetByIdAsync(mesaId);
            if (mesa == null)
    return (false, "La mesa no existe o está inactiva", null);

        if (mesa.Capacidad < personas)
     return (false, $"La mesa solo tiene capacidad para {mesa.Capacidad} personas", null);

     if (mesa.Estado == "Mantenimiento")
   return (false, "La mesa está en mantenimiento y no está disponible", null);

    // 3. Validar que hora esté dentro de horarios de operación
     bool dentroDeHorario = await _horarioService.EstaDentroDeHorariosAsync(fecha, hora);
      if (!dentroDeHorario)
   return (false, "La hora solicitada está fuera del horario de atención del restaurante", null);

       // 4. Validar que NO haya conflicto con otra reserva
 bool hayConflicto = await _unitOfWork.Reservas.HayConflictoAsync(mesaId, fecha, hora);
             if (hayConflicto)
             return (false, "La mesa ya está reservada en ese horario", null);

        // =====================
        // Usuario de dominio
        // =====================
 int usuarioId =1; // fallback si todo falla
 if (!string.IsNullOrWhiteSpace(userEmail))
 {
 var usuarioDomain = await _usuarioRepository.GetByEmailAsync(userEmail);
 if (usuarioDomain == null)
 {
 // Intentar mapear rol recibido (Identity) a rol de dominio
 int? rolId = null;
 if (!string.IsNullOrWhiteSpace(userRole))
 {
 rolId = await _usuarioRepository.GetRolIdByNombreAsync(userRole);
 }
 // Fallbacks ordenados
 if (!rolId.HasValue)
 rolId = await _usuarioRepository.GetRolIdByNombreAsync("Cliente");
 if (!rolId.HasValue)
 rolId = await _usuarioRepository.GetRolIdByNombreAsync("Mesero");
 if (!rolId.HasValue)
 rolId = await _usuarioRepository.GetRolIdByNombreAsync("Administrador");
 // último fallback: primer rol activo
 if (!rolId.HasValue)
 {
 var anyAdmin = await _usuarioRepository.GetRolIdByNombreAsync("Administrador");
 rolId = anyAdmin ??1; //1 asume existe rol seed
 }
 var nuevoUsuario = new Usuario
 {
 NombreCompleto = userEmail,
 Email = userEmail,
 PasswordHash = string.Empty,
 Telefono = null,
 RolId = rolId.Value,
 CreatedAt = DateTime.Now,
 UpdatedAt = DateTime.Now,
 IsActive = true
 };
 await _unitOfWork.Usuarios.AddAsync(nuevoUsuario);
 await _unitOfWork.SaveChangesAsync();
 usuarioId = nuevoUsuario.Id;
 }
 else
 {
 usuarioId = usuarioDomain.Id;
 }
 }

        // =====================
        // Crear reserva
        // =====================
           await _unitOfWork.BeginTransactionAsync();

         try
         {
   var reserva = new Reserva
   {
    ClienteId = clienteId,
  MesaId = mesaId,
          UsuarioId = usuarioId,
  FechaReserva = fecha,
  HoraReserva = hora,
      NumeroPersonas = personas,
             Estado = "Confirmada",
       Observaciones = observaciones,
     CreatedAt = DateTime.Now,
      UpdatedAt = DateTime.Now,
   IsActive = true
   };

      await _unitOfWork.Reservas.AddAsync(reserva);

    // Actualizar estado de la mesa
        mesa.Estado = "Reservada";
   await _unitOfWork.Mesas.UpdateAsync(mesa);

       await _unitOfWork.CommitAsync();

            return (true, "Reserva creada exitosamente", reserva.Id);
 }
             catch (Exception)
        {
      await _unitOfWork.RollbackAsync();
       throw;
       }
        }
   catch (Exception ex)
    {
    return (false, $"Error al crear la reserva: {ex.Message}", null);
        }
      }

        public async Task<(bool exitoso, string mensaje)> CancelarReservaAsync(int reservaId)
    {
 try
            {
                // 1. Obtener la reserva
             var reserva = await _unitOfWork.Reservas.GetByIdAsync(reservaId);
   if (reserva == null)
            return (false, "La reserva no existe o ya fue eliminada");

       // 2. Validar que la reserva no esté ya cancelada
  if (reserva.Estado == "Cancelada")
                  return (false, "La reserva ya fue cancelada anteriormente");

                // 3. Validar que la reserva no esté completada
          if (reserva.Estado == "Completada")
      return (false, "No se puede cancelar una reserva que ya fue completada");

         await _unitOfWork.BeginTransactionAsync();

 try
              {
      // 4. Cancelar la reserva
      reserva.Estado = "Cancelada";
        reserva.IsActive = false;
      reserva.UpdatedAt = DateTime.Now;
     await _unitOfWork.Reservas.UpdateAsync(reserva);

     // 5. Liberar la mesa (volver a estado Disponible)
           var mesa = await _unitOfWork.Mesas.GetByIdAsync(reserva.MesaId);
          if (mesa != null && mesa.Estado == "Reservada")
          {
            mesa.Estado = "Disponible";
        mesa.UpdatedAt = DateTime.Now;
            await _unitOfWork.Mesas.UpdateAsync(mesa);
             }

       await _unitOfWork.CommitAsync();

     return (true, "Reserva cancelada exitosamente");
      }
     catch (Exception)
     {
       await _unitOfWork.RollbackAsync();
          throw;
    }
        }
    catch (Exception ex)
         {
          return (false, $"Error al cancelar la reserva: {ex.Message}");
     }
 }

        public async Task<IEnumerable<dynamic>> GetReporteMesesAsync(int mes, int año)
        {
        try
         {
 var reservas = await _unitOfWork.Reservas.GetReservasDelMesAsync(mes, año);

         var reporte = reservas.Select(r => new
      {
         fecha = r.FechaReserva,
   mesaNumero = r.Mesa.Numero,
          cliente = r.Cliente.Nombre,
            horaReserva = r.HoraReserva,
       personas = r.NumeroPersonas,
   estado = r.Estado,
        zona = r.Mesa.Zona,
      usuario = r.Usuario?.NombreCompleto ?? "N/A"
                }).ToList();

        return reporte;
   }
 catch (Exception ex)
       {
    throw new Exception($"Error al generar reporte del mes {mes}/{año}: {ex.Message}", ex);
  }
        }

        public async Task<IEnumerable<dynamic>> GetReservasDelDiaAsync(DateTime fecha)
        {
         try
            {
        var reservas = await _unitOfWork.Reservas.GetReservasPorFechaAsync(fecha);

        var resultado = reservas.Select(r => new
    {
    reservaId = r.Id,
 fecha = r.FechaReserva,
       hora = r.HoraReserva,
         mesaNumero = r.Mesa.Numero,
 mesaZona = r.Mesa.Zona,
   cliente = r.Cliente.Nombre,
           clienteTelefono = r.Cliente.Telefono,
        personas = r.NumeroPersonas,
       estado = r.Estado,
   observaciones = r.Observaciones
   }).ToList();

      return resultado;
   }
  catch (Exception ex)
            {
                throw new Exception($"Error al obtener reservas del día {fecha:yyyy-MM-dd}: {ex.Message}", ex);
            }
        }
    }
}
