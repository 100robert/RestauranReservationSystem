using RestaurantReservationSystem.Domain.Entities;

namespace RestaurantReservationSystem.Web.ViewModels;

public class DashboardAdminViewModel
{
 public string AdminName { get; set; } = string.Empty;
 public int ReservasConfirmadasHoy { get; set; }
 public int PersonasEsperadas { get; set; }
 public string MesasOcupadas { get; set; } = string.Empty;
 public int CapacidadDisponiblePorcentaje { get; set; }
 public List<Reserva> ProximasReservas { get; set; } = new();
 public int TotalClientes { get; set; }
}
