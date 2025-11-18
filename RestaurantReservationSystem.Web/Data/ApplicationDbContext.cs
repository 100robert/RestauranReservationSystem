using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace RestaurantReservationSystem.Web.Data
{
    /// <summary>
    /// DbContext para ASP.NET Core Identity
    /// Separado del RestaurantDbContext (EF6) para evitar conflictos
    /// </summary>
 public class ApplicationDbContext : IdentityDbContext
    {
 public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
     : base(options)
   {
}

        protected override void OnModelCreating(ModelBuilder builder)
   {
     base.OnModelCreating(builder);

     // Personalizar nombres de tablas de Identity (opcional)
  builder.Entity<Microsoft.AspNetCore.Identity.IdentityUser>()
    .ToTable("AspNetUsers");
            
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityRole>()
     .ToTable("AspNetRoles");
            
          builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<string>>()
                .ToTable("AspNetUserRoles");
            
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserClaim<string>>()
       .ToTable("AspNetUserClaims");
       
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserLogin<string>>()
      .ToTable("AspNetUserLogins");
         
 builder.Entity<Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>>()
        .ToTable("AspNetRoleClaims");

            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserToken<string>>()
    .ToTable("AspNetUserTokens");
        }
    }
}
