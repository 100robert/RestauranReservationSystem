using System.Collections.Generic;
using RestaurantReservationSystem.Web.DTOs;

namespace RestaurantReservationSystem.Web.ViewModels
{
 // Hereda del DTO para mantener las mismas propiedades del formulario
 public class ReservaCreateViewModel : ReservaCreateDto
 {
 public IEnumerable<ClienteOptionViewModel> Clientes { get; set; } = new List<ClienteOptionViewModel>();
 }
}
