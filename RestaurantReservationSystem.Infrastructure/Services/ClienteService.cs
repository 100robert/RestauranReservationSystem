using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using RestaurantReservationSystem.Domain.Entities;
using RestaurantReservationSystem.Domain.Repositories;
using RestaurantReservationSystem.Domain.Services;

namespace RestaurantReservationSystem.Infrastructure.Services
{
    public class ClienteService : IClienteService
    {
   private readonly IUnitOfWork _unitOfWork;

        public ClienteService(IUnitOfWork unitOfWork)
 {
 _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<(bool exitoso, string mensaje, int? clienteId)> CrearClienteAsync(
  string nombre, 
   string email, 
    string telefono, 
string observaciones)
 {
  try
     {
            // 1. Validar que el nombre no esté vacío
       if (string.IsNullOrWhiteSpace(nombre))
          return (false, "El nombre del cliente es requerido", null);

    if (nombre.Length < 3)
   return (false, "El nombre debe tener al menos 3 caracteres", null);

  // 2. Validar formato de email
  if (string.IsNullOrWhiteSpace(email))
     return (false, "El email es requerido", null);

    if (!EsEmailValido(email))
  return (false, "El formato del email no es válido", null);

       // 3. Validar que NO exista cliente con ese email
    var clienteExistente = await _unitOfWork.Clientes.GetByEmailAsync(email);
    if (clienteExistente != null)
       return (false, "Ya existe un cliente registrado con ese email", null);

  // 4. Validar formato de teléfono si se proporciona
        if (!string.IsNullOrWhiteSpace(telefono) && !EsTelefonoValido(telefono))
  return (false, "El formato del teléfono no es válido. Use formato internacional (+51987654321)", null);

       // Si todas las validaciones pasan, crear el cliente
   var cliente = new Cliente
  {
   Nombre = nombre.Trim(),
Email = email.Trim().ToLower(),
     Telefono = telefono?.Trim(),
      Observaciones = observaciones?.Trim(),
    CreatedAt = DateTime.Now,
  UpdatedAt = DateTime.Now,
   IsActive = true
     };

       await _unitOfWork.Clientes.AddAsync(cliente);
   await _unitOfWork.SaveChangesAsync();

 return (true, "Cliente creado exitosamente", cliente.Id);
     }
      catch (Exception ex)
        {
     return (false, $"Error al crear el cliente: {ex.Message}", null);
   }
        }

     public async Task<IEnumerable<dynamic>> GetHistorialReservasAsync(int clienteId)
      {
      try
        {
    // Validar que el cliente exista
         var cliente = await _unitOfWork.Clientes.GetByIdAsync(clienteId);
       if (cliente == null)
    throw new Exception("El cliente no existe o está inactivo");

// Obtener todas las reservas del cliente
     var reservas = await _unitOfWork.Reservas.GetReservasPorClienteAsync(clienteId);

         var historial = reservas.Select(r => new
       {
       reservaId = r.Id,
        fechaReserva = r.FechaReserva,
      hora = r.HoraReserva,
     mesa = r.Mesa.Numero,
   zona = r.Mesa.Zona,
         personas = r.NumeroPersonas,
       estado = r.Estado,
      observaciones = r.Observaciones,
         fechaCreacion = r.CreatedAt
   })
  .OrderByDescending(r => r.fechaReserva)
     .ToList();

   return historial;
  }
         catch (Exception ex)
    {
     throw new Exception($"Error al obtener historial de reservas del cliente {clienteId}: {ex.Message}", ex);
       }
        }

   /// <summary>
 /// Valida el formato del email usando expresión regular
   /// </summary>
      private bool EsEmailValido(string email)
     {
       if (string.IsNullOrWhiteSpace(email))
       return false;

    try
   {
  // Expresión regular para validar email
    var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
   return regex.IsMatch(email);
    }
    catch
    {
    return false;
     }
        }

    /// <summary>
  /// Valida el formato del teléfono (formato internacional E.164)
     /// Ejemplo: +51987654321
 /// </summary>
 private bool EsTelefonoValido(string telefono)
 {
      if (string.IsNullOrWhiteSpace(telefono))
 return false;

  try
       {
       // Expresión regular para formato internacional E.164
       // Permite: +[1-9][0-9]{1,14}
       var regex = new Regex(@"^\+?[1-9]\d{1,14}$");
  return regex.IsMatch(telefono);
   }
 catch
     {
  return false;
 }
        }
    }
}
