using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace RestaurantReservationSystem.Web.Data
{
 public static class IdentityDataSeeder
 {
 public static async Task SeedAsync(IServiceProvider services)
 {
 var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
 var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

 // Roles requeridos
 string[] roles = new[] { "Administrador", "Mesero", "Cliente" };
 foreach (var role in roles)
 {
 if (!await roleManager.RoleExistsAsync(role))
 {
 await roleManager.CreateAsync(new IdentityRole(role));
 }
 }

 // Usuarios demo
 await EnsureUserAsync(userManager, "admin@demo.com", "Admin123", "Administrador");
 await EnsureUserAsync(userManager, "mesero@demo.com", "Mesero123", "Mesero");
 await EnsureUserAsync(userManager, "cliente@demo.com", "Cliente123", "Cliente");
 }

 private static async Task EnsureUserAsync(UserManager<IdentityUser> userManager, string email, string password, string role)
 {
 var user = await userManager.FindByEmailAsync(email);
 if (user == null)
 {
 user = new IdentityUser
 {
 UserName = email,
 Email = email,
 EmailConfirmed = true
 };
 var create = await userManager.CreateAsync(user, password);
 if (!create.Succeeded)
 {
 throw new Exception($"No se pudo crear el usuario {email}: {string.Join(", ", create.Errors)}");
 }
 }

 // Asegurar rol asignado
 if (!await userManager.IsInRoleAsync(user, role))
 {
 await userManager.AddToRoleAsync(user, role);
 }
 }
 }
}
