using System.Data.Entity;
using System.Data.Entity.SqlServer;
using System.Data.Entity.Infrastructure; // agregado para SqlConnectionFactory

namespace RestaurantReservationSystem.Infrastructure.Persistence
{
 // EF6 configuration for ASP.NET Core apps (no App.config)
 public class Ef6DbConfiguration : DbConfiguration
 {
 public Ef6DbConfiguration()
 {
 SetProviderServices("System.Data.SqlClient", SqlProviderServices.Instance);
 SetDefaultConnectionFactory(new SqlConnectionFactory());
 }
 }
}
