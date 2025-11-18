using RestaurantReservationSystem.Domain.Entities;

namespace RestaurantReservationSystem.Web.ViewModels;

public class DashboardMeseroViewModel
{
 public string MeseroName { get; set; } = string.Empty;
 public List<ReservaResumenViewModel> ReservasDelDia { get; set; } = new();
 public List<Mesa> Mesas { get; set; } = new();
 public int MesasOcupadas { get; set; }
 public int MesasDisponibles { get; set; }
}

public class ReservaResumenViewModel
{
 public int Id { get; set; }
 public TimeSpan Hora { get; set; }
 public string ClienteNombre { get; set; } = string.Empty;
 public string ClienteEmail { get; set; } = string.Empty;
 public string ClienteTelefono { get; set; } = string.Empty;
 public int MesaNumero { get; set; }
 public string MesaZona { get; set; } = string.Empty;
 public int Personas { get; set; }
 public string Estado { get; set; } = string.Empty;
 public string Observaciones { get; set; } = string.Empty;
}
