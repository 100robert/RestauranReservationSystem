using System.Collections.Generic;

namespace RestaurantReservationSystem.Domain.Entities
{
    public class Rol : BaseEntity
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        // Navigation properties
        public virtual ICollection<Usuario> Usuarios { get; set; }

        public Rol()
        {
            Nombre = string.Empty;
            Usuarios = new List<Usuario>();
        }
    }
}
