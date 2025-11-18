# Instrucciones de Configuración - .NET Framework 4.7.2

## Entidades Creadas ?

Todas las entidades han sido creadas en `RestaurantReservationSystem.Domain\Entities\`:

1. **BaseEntity** - Clase base con Id, CreatedAt, UpdatedAt, IsActive
2. **Rol** - Con relación One-to-Many hacia Usuario
3. **Usuario** - Con relación Many-to-One hacia Rol
4. **Cliente** - Con relación One-to-Many hacia Reserva
5. **Mesa** - Con relación One-to-Many hacia Reserva
6. **Horario** - Entidad independiente para validaciones
7. **Reserva** - Con relaciones Many-to-One hacia Cliente, Mesa y Usuario

## DbContext Creado ?

El `RestaurantDbContext` ha sido creado en `RestaurantReservationSystem.Infrastructure\Persistence\` usando **Entity Framework 6** (compatible con .NET Framework 4.7.2).

## Pasos para Completar la Configuración

### 1. Instalar Entity Framework 6

Abre la **Consola del Administrador de Paquetes** en Visual Studio:
- Menú: Tools > NuGet Package Manager > Package Manager Console

Ejecuta:
```powershell
Install-Package EntityFramework -Version 6.4.4 -ProjectName RestaurantReservationSystem.Infrastructure
```

### 2. Configurar la Cadena de Conexión

Agrega esta configuración en el archivo `Web.config` o `App.config` del proyecto principal:

```xml
<configuration>
  <connectionStrings>
    <add name="RestaurantConnection" 
         connectionString="Server=.;Database=RestaurantDB;Integrated Security=true;TrustServerCertificate=True" 
    providerName="System.Data.SqlClient" />
  </connectionStrings>
  
  <entityFramework>
    <defaultConnectionFactory type="System.Data.Entity.Infrastructure.LocalDbConnectionFactory, EntityFramework">
      <parameters>
   <parameter value="mssqllocaldb" />
      </parameters>
    </defaultConnectionFactory>
    <providers>
      <provider invariantName="System.Data.SqlClient" 
       type="System.Data.Entity.SqlServer.SqlProviderServices, EntityFramework.SqlServer" />
    </providers>
  </entityFramework>
</configuration>
```

### 3. Habilitar Migraciones de Entity Framework

En la **Consola del Administrador de Paquetes**:

```powershell
Enable-Migrations -ProjectName RestaurantReservationSystem.Infrastructure -StartupProjectName RestaurantReservationSystem.Web
```

### 4. Crear Migración Inicial

```powershell
Add-Migration InitialCreate -ProjectName RestaurantReservationSystem.Infrastructure -StartupProjectName RestaurantReservationSystem.Web
```

### 5. Aplicar Migración a la Base de Datos

```powershell
Update-Database -ProjectName RestaurantReservationSystem.Infrastructure -StartupProjectName RestaurantReservationSystem.Web
```

## Configuraciones Implementadas en el DbContext

### Índices Únicos:
- ? `Usuario.Email` (max 255 caracteres)
- ? `Cliente.Email` (max 255 caracteres)
- ? `Mesa.Numero`
- ? `Rol.Nombre` (max 100 caracteres)

### Longitudes Máximas:
- ? `Mesa.Zona` - 50 caracteres
- ? `Mesa.Estado` - 50 caracteres
- ? `Reserva.Estado` - 50 caracteres
- ? `Reserva.Observaciones` - 500 caracteres
- ? `Cliente.Observaciones` - 1000 caracteres
- ? `Rol.Descripcion` - 500 caracteres

### Delete Behavior:
- ? `Reserva ? Cliente`: Cascade (si se elimina el cliente, se eliminan sus reservas)
- ? `Reserva ? Mesa`: Restrict (no se puede eliminar una mesa con reservas)
- ? `Reserva ? Usuario`: Restrict (no se puede eliminar un usuario con reservas)
- ? `Usuario ? Rol`: Restrict (no se puede eliminar un rol con usuarios)

## Validaciones en las Entidades

Las entidades incluyen:
- Propiedades requeridas marcadas como `IsRequired()` en Fluent API
- Inicialización de colecciones en constructores
- Inicialización de strings con `string.Empty` para evitar valores null

## Uso del DbContext

Ejemplo de uso en un controlador o servicio:

```csharp
using RestaurantReservationSystem.Infrastructure.Persistence;

public class ReservaService
{
    public void CrearReserva()
    {
  using (var context = new RestaurantDbContext())
        {
var reserva = new Reserva
  {
     ClienteId = 1,
     MesaId = 1,
         UsuarioId = 1,
 FechaReserva = DateTime.Now.Date,
     HoraReserva = new TimeSpan(19, 30, 0),
                NumeroPersonas = 4,
   Estado = "Confirmada",
                CreatedAt = DateTime.Now,
     UpdatedAt = DateTime.Now,
       IsActive = true
            };
            
      context.Reservas.Add(reserva);
            context.SaveChanges();
}
    }
}
```

## Próximos Pasos Recomendados

1. Implementar Data Transfer Objects (DTOs)
2. Crear repositorios para cada entidad
3. Implementar la capa de servicios (Business Logic)
4. Agregar validaciones personalizadas
5. Implementar patrones como Unit of Work
6. Agregar logging y manejo de errores

## Notas Importantes

- Este proyecto usa **Entity Framework 6.4.4** (compatible con .NET Framework 4.7.2)
- **NO** es Entity Framework Core
- La sintaxis del DbContext usa `DbModelBuilder` en lugar de `ModelBuilder`
- Los métodos de configuración son diferentes: `HasRequired/HasOptional` en lugar de `HasOne`
- El delete behavior usa `WillCascadeOnDelete()` en lugar de `OnDelete(DeleteBehavior.X)`
