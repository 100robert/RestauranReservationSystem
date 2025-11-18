namespace RestaurantReservationSystem.Infrastructure.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    using RestaurantReservationSystem.Infrastructure.Data;
    using RestaurantReservationSystem.Infrastructure.Persistence;

    public sealed class Configuration : DbMigrationsConfiguration<RestaurantDbContext>
    {
        public Configuration()
        {
            // Desactivar migraciones automáticas: usamos solo migraciones explícitas
            AutomaticMigrationsEnabled = false;
            AutomaticMigrationDataLossAllowed = false;
            ContextKey = "RestaurantReservationSystem.Infrastructure.Persistence.RestaurantDbContext";
        }

        protected override void Seed(RestaurantDbContext context)
        {
            // Ejecutar seeding de datos iniciales
            try
            {
                DataSeeder.SeedDataAsync(context).Wait();
            }
            catch (Exception ex)
            {
                // Log error pero no fallar la migración
                System.Diagnostics.Debug.WriteLine($"Error en seeding: {ex.Message}");
            }
        }
    }
}
