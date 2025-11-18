using RestaurantReservationSystem.Domain.Entities;

namespace RestaurantReservationSystem.Web.ViewModels;

public class DashboardClienteViewModel
{
 public int ClienteId { get; set; }
 public string ClienteNombre { get; set; } = string.Empty;
 public string ClienteEmail { get; set; } = string.Empty;
 public string ClienteTelefono { get; set; } = string.Empty;
 public int TotalReservas { get; set; }
 public int ReservasConfirmadas { get; set; }
 public int ReservasCanceladas { get; set; }
 public List<Reserva> ProximasReservas { get; set; } = new();
 public List<Reserva> HistorialReservas { get; set; } = new();
}
