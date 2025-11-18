# ??? Restaurant Reservation System

Sistema de gestión de reservas para restaurantes desarrollado con ASP.NET Core 9.0 y arquitectura de capas.

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat-square&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-13.0-239120?style=flat-square&logo=c-sharp)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=flat-square&logo=microsoft-sql-server)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?style=flat-square&logo=bootstrap)

## ?? Descripción

Sistema completo de gestión de reservas que permite a los restaurantes administrar mesas, clientes, horarios y reservas de manera eficiente. Incluye diferentes roles de usuario (Administrador, Mesero, Cliente) con functionalities específicas para cada uno.

## ? Características Principales

### Para Clientes
- ? Registro e inicio de sesión seguro
- ? Búsqueda de mesas disponibles por fecha y hora
- ? Creación y gestión de reservas
- ? Historial completo de reservas
- ? Modificación y cancelación de reservas
- ? Perfil de usuario personalizable

### Para Meseros
- ? Vista del panel de reservas del día
- ? Gestión del estado de las mesas
- ? Creación rápida de reservas
- ? Acceso a información de clientes
- ? Actualización de estado de reservas

### Para Administradores
- ? Dashboard completo con estadísticas
- ? Gestión de usuarios y roles
- ? Administración de mesas y zonas
- ? Configuración de horarios
- ? Reportes mensuales detallados
- ? Análisis de ocupación y tendencias
- ? Exportación de datos (CSV/PDF)
- ? Panel de diagnóstico del sistema

## ??? Arquitectura

El proyecto utiliza una arquitectura en capas:

```
RestaurantReservationSystem/
??? RestaurantReservationSystem.Domain/          # Entidades y contratos
?   ??? Entities/     # Modelos de dominio
?   ??? Repositories/    # Interfaces de repositorios
?   ??? Services/         # Interfaces de servicios
?
??? RestaurantReservationSystem.Infrastructure/  # Implementación de datos
?   ??? Persistence/   # DbContext y configuración EF6
?   ??? Repositories/     # Implementación de repositorios
?   ??? Services/          # Servicios de dominio
?   ??? Data/      # Seeders de datos
?
??? RestaurantReservationSystem.Web/             # Capa de presentación
    ??? Controllers/    # Controladores MVC
    ??? Views/      # Vistas Razor
    ??? ViewModels/                # Modelos de vista
    ??? DTOs/               # Objetos de transferencia
    ??? wwwroot/     # Archivos estáticos
```

## ??? Tecnologías Utilizadas

### Backend
- **ASP.NET Core 9.0** - Framework web
- **Entity Framework 6** - ORM para la capa de datos
- **Entity Framework Core** - Para ASP.NET Core Identity
- **ASP.NET Core Identity** - Autenticación y autorización
- **AutoMapper** - Mapeo de objetos
- **SQL Server** - Base de datos

### Frontend
- **Razor Views** - Motor de vistas
- **Bootstrap 5.3** - Framework CSS
- **Font Awesome 6.5** - Iconos
- **Chart.js 4.4** - Gráficos y visualizaciones
- **JavaScript (ES6+)** - Interactividad del cliente

### Herramientas
- **Visual Studio 2022** - IDE
- **Git** - Control de versiones
- **X.PagedList** - Paginación

## ?? Requisitos Previos

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server 2019+](https://www.microsoft.com/sql-server) o SQL Server Express
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (recomendado) o VS Code
- Git (para clonar el repositorio)

## ?? Instalación y Configuración

### 1. Clonar el repositorio

```bash
git clone https://github.com/100robert/RestauranReservationSystem.git
cd RestauranReservationSystem
```

### 2. Configurar la cadena de conexión

Edita el archivo `appsettings.json` en el proyecto Web:

```json
{
  "ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=RestaurantReservationDB;Trusted_Connection=True;MultipleActiveResultSets=true",
    "RestaurantConnection": "Server=(localdb)\\mssqllocaldb;Database=RestaurantReservationDB;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

### 3. Restaurar paquetes NuGet

```bash
dotnet restore
```

### 4. Ejecutar la aplicación

```bash
cd RestaurantReservationSystem.Web
dotnet run
```

La aplicación creará automáticamente:
- ? La base de datos
- ? Las tablas necesarias
- ? Los roles (Administrador, Mesero, Cliente)
- ? Usuarios de prueba
- ? Datos de ejemplo (mesas, clientes, horarios)

### 5. Acceder a la aplicación

Abre tu navegador en: `https://localhost:5001` o `http://localhost:5000`

## ?? Usuarios de Prueba

El sistema incluye usuarios predefinidos para pruebas:

| Email | Contraseña | Rol |
|-------|-----------|-----|
| admin@demo.com | Admin123! | Administrador |
| mesero@demo.com | Mesero123! | Mesero |
| cliente@demo.com | Cliente123! | Cliente |

## ?? Capturas de Pantalla

### Dashboard del Administrador
![Dashboard Admin](docs/screenshots/dashboard-admin.png)

### Panel de Reservas
![Reservas](docs/screenshots/reservas.png)

### Reportes Mensuales
![Reportes](docs/screenshots/reportes.png)

## ?? Modelo de Base de Datos

### Entidades Principales

- **Usuarios** - Información de usuarios del sistema (EF6)
- **Roles** - Roles de usuario (Administrador, Mesero, Cliente)
- **Clientes** - Datos de clientes del restaurante
- **Mesas** - Configuración de mesas y zonas
- **Reservas** - Reservas de mesas
- **Horarios** - Horarios de operación del restaurante
- **AspNetUsers** - Usuarios de Identity (EF Core)
- **AspNetRoles** - Roles de Identity (EF Core)

## ?? Seguridad

- ? Autenticación basada en ASP.NET Core Identity
- ? Autorización basada en roles
- ? Contraseñas hasheadas con Identity
- ? Protección CSRF con tokens antifalsificación
- ? Validación de datos en cliente y servidor
- ? HTTPS habilitado por defecto
- ? Bloqueo de cuenta tras intentos fallidos

## ?? Funcionalidades Destacadas

### Sistema de Reservas
- Búsqueda de disponibilidad en tiempo real
- Validación de capacidad y horarios
- Estados de reserva (Confirmada, Completada, Cancelada)
- Observaciones y notas especiales

### Reportes y Análisis
- Reporte mensual con gráficos interactivos
- Ocupación por zona
- Mesas más utilizadas
- Tendencias de reservas
- Exportación a CSV y PDF

### Gestión de Usuarios
- CRUD completo de usuarios
- Asignación y cambio de roles
- Activación/desactivación de cuentas
- Filtrado y búsqueda avanzada
- Exportación de listados

## ?? Pruebas

Para ejecutar las pruebas (cuando estén disponibles):

```bash
dotnet test
```

## ?? Documentación Adicional

- [Guía de Usuario](docs/USER_GUIDE.md)
- [Guía de Desarrollo](docs/DEVELOPMENT.md)
- [API Documentation](docs/API.md)
- [Notas de Migración](MIGRACION_A_NET9_URGENTE.md)

## ?? Contribuciones

Las contribuciones son bienvenidas. Por favor:

1. Fork el proyecto
2. Crea una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

## ?? Roadmap

- [ ] Migrar Infrastructure de EF6 a EF Core
- [ ] Implementar notificaciones por email
- [ ] Agregar confirmación de reservas por SMS
- [ ] Sistema de puntos de fidelidad
- [ ] Integración con sistemas de pago
- [ ] App móvil (Xamarin/MAUI)
- [ ] API REST completa
- [ ] Tests unitarios y de integración
- [ ] Docker containerization

## ?? Licencia

Este proyecto está bajo la Licencia MIT. Ver el archivo [LICENSE](LICENSE) para más detalles.

## ????? Autor

**Robert**
- GitHub: [@100robert](https://github.com/100robert)
- Proyecto: [Restaurant Reservation System](https://github.com/100robert/RestauranReservationSystem)

## ?? Agradecimientos

- ASP.NET Core Team por el excelente framework
- Bootstrap Team por el framework CSS
- Font Awesome por los iconos
- La comunidad de .NET por su apoyo

---

?? Si este proyecto te fue útil, considera darle una estrella en GitHub!

**Desarrollado con ?? usando ASP.NET Core**
