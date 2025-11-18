using System;

namespace RestaurantReservationSystem.Web.ViewModels
{
 public class ClienteOptionViewModel
 {
 public int Id { get; set; }
 public string Text { get; set; } = string.Empty; // "Nombre - Email"
 public string Email { get; set; } = string.Empty;
 public string Telefono { get; set; } = string.Empty;
 }
}
