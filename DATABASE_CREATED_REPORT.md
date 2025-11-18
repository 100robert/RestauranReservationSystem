# ? Base de Datos CreLa Exitosamente

## ?? Estado: BASE DE DATOS LISTA

**Fecha:** $(Get-Date)
**Base de Datos:** RestaurantReservationDB
**Servidor:** localhost\SQL2022DEV
**Resultado:** ? **Base de datos creada y configurada exitosamente**

---

## ?? Tablas Creadas

### 1. Tablas de ASP.NET Core Identity (EF Core - .NET 9):

| Tabla | Descripción | Registros |
|-------|-------------|-----------|
| **AspNetUsers** | Usuarios del sistema (Identity) | 0 |
| **AspNetRoles** | Roles de Identity | 0 |
| **AspNetUserRoles** | Relación Usuario-Rol | 0 |
| **AspNetUserClaims** | Claims de usuarios | 0 |
| **AspNetUserLogins** | Logins externos | 0 |
| **AspNetRoleClaims** | Claims de roles | 0 |
| **AspNetUserTokens** | Tokens de usuarios | 0 |
| **__EFMigrationsHistory** | Historial de migraciones EF Core | 1 |

---

### 2. Tablas del Dominio (EF6 - .NET Framework 4.7.2):

| Tabla | Descripción | Registros | Datos Iniciales |
|-------|-------------|-----------|-----------------|
| **Clientes** | Información de clientes | 0 | ? |
| **Mesas** | Mesas del restaurante | **8** | ? |
| **Reservas** | Reservas de clientes | 0 | ? |
| **Horarios** | Horarios de operación | **7** | ? |
| **Roles** | Roles del sistema | **3** | ? |
| **Usuarios** | Usuarios del dominio | 0 | ? |

**Total de tablas:** **14 tablas**

---

## ?? Datos Iniciales Insertados

### Mesas (8 registros):

| Número | Capacidad | Zona | Estado |
|--------|-----------|------|--------|
| 1 | 2 | Interior | Disponible |
| 2 | 2 | Interior | Disponible |
| 3 | 4 | Interior | Disponible |
| 4 | 4 | Terraza | Disponible |
| 5 | 6 | Terraza | Disponible |
| 6 | 8 | VIP | Disponible |
| 7 | 4 | Ventana | Disponible |
| 8 | 2 | Ventana | Disponible |

---

### Horarios (7 registros):

| Día | Apertura | Cierre | Capacidad Máxima |
|-----|----------|--------|------------------|
| Lunes | 12:00 | 23:00 | 50 |
| Martes | 12:00 | 23:00 | 50 |
| Miércoles | 12:00 | 23:00 | 50 |
| Jueves | 12:00 | 23:00 | 50 |
| Viernes | 12:00 | 00:00 | 60 |
| Sábado | 12:00 | 00:00 | 60 |
| Domingo | 12:00 | 22:00 | 40 |

---

### Roles (3 registros):

| ID | Nombre | Descripción |
|----|--------|-------------|
| 1 | Administrador | Acceso total al sistema |
| 2 | Gerente | Gestión de reservas y personal |
| 3 | Recepcionista | Gestión de reservas y clientes |

---

## ?? Connection Strings

### En appsettings.json:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQL2022DEV;Database=RestaurantReservationDB;Trusted_Connection=true;TrustServerCertificate=true;Encrypt=false;",
 "RestaurantConnection": "Server=localhost\\SQL2022DEV;Database=RestaurantReservationDB;Trusted_Connection=true;TrustServerCertificate=true;Encrypt=false;"
  }
}
```

**Ambas connection strings apuntan a la misma base de datos:**
- **DefaultConnection:** Usada por Identity (EF Core)
- **RestaurantConnection:** Usada por el dominio (EF6)

---

## ??? Estructura de la Base de Datos

### Tablas de Identity (ApplicationDbContext - EF Core):
```
RestaurantReservationDB
??? AspNetUsers (Identity users)
??? AspNetRoles (Identity roles)
??? AspNetUserRoles (User-Role mapping)
??? AspNetUserClaims (User claims)
??? AspNetUserLogins (External logins)
??? AspNetRoleClaims (Role claims)
??? AspNetUserTokens (User tokens)
```

### Tablas del Dominio (RestaurantDbContext - EF6):
```
RestaurantReservationDB
??? Clientes (Restaurant customers)
?   ??? PK: Id
?   ??? UK: Email
?   ??? IX: Telefono
??? Mesas (Restaurant tables)
?   ??? PK: Id
?   ??? UK: Numero
?   ??? IX: Estado
??? Reservas (Reservations)
?   ??? PK: Id
?   ??? FK: ClienteId ? Clientes(Id)
?   ??? FK: MesaId ? Mesas(Id)
?   ??? IX: ClienteId, MesaId, FechaReserva, Estado
? ??? Constraint: No overlapping reservations
??? Horarios (Operating hours)
?   ??? PK: Id
?   ??? IX: Dia
??? Roles (System roles)
?   ??? PK: Id
?   ??? UK: Nombre
??? Usuarios (Domain users)
    ??? PK: Id
    ??? FK: RolId ? Roles(Id)
    ??? UK: NombreUsuario
    ??? UK: Email
```

---

## ?? Scripts Creados

### 1. **CreateDomainTables.sql** ?
**Ubicación:** `E:\protectos_programación\RestaurantReservationSystem\CreateDomainTables.sql`

**Contenido:**
- CREATE TABLE para todas las tablas del dominio
- Índices únicos y compuestos
- Foreign Keys
- Datos iniciales (Mesas, Horarios, Roles)
- Validaciones y constraints

**Ejecutado exitosamente:** ?

---

### 2. **ApplyMigrations.ps1** ?
**Ubicación:** `E:\protectos_programación\RestaurantReservationSystem\ApplyMigrations.ps1`

**Propósito:**
- Script PowerShell para aplicar migraciones de EF6
- Busca migrate.exe en paquetes NuGet
- Ejecuta migraciones automáticamente
- Fallback: instrucciones manuales

**Uso:**
```powershell
.\ApplyMigrations.ps1
```

---

## ?? Comandos Ejecutados

### 1. Verificar SQL Server:
```powershell
sqlcmd -S localhost\SQL2022DEV -Q "SELECT @@VERSION"
```
? SQL Server 2022 funcionando correctamente

### 2. Crear Migraciones de Identity (EF Core):
```powershell
cd RestaurantReservationSystem.Web
dotnet ef migrations add InitialIdentityCreate --context ApplicationDbContext
```
? Migración creada: `20251107015621_InitialIdentityCreate`

### 3. Aplicar Migraciones de Identity:
```powershell
dotnet ef database update --context ApplicationDbContext
```
? Base de datos creada con tablas de Identity

### 4. Crear Tablas del Dominio:
```powershell
sqlcmd -S localhost\SQL2022DEV -d RestaurantReservationDB -i "CreateDomainTables.sql"
```
? Todas las tablas creadas exitosamente

### 5. Verificar Tablas:
```powershell
sqlcmd -S localhost\SQL2022DEV -d RestaurantReservationDB -Q "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' ORDER BY TABLE_NAME"
```
? 14 tablas confirmadas

---

## ?? Verificación en SQL Server Management Studio (SSMS)

### Pasos para verificar:

1. **Abrir SSMS**
2. **Conectar al servidor:** `localhost\SQL2022DEV`
3. **Expandir "Databases"**
4. **Buscar:** `RestaurantReservationDB`
5. **Expandir "Tables"**

**Deberías ver:**

```
RestaurantReservationDB
??? Tables
    ??? dbo.AspNetRoleClaims
    ??? dbo.AspNetRoles
    ??? dbo.AspNetUserClaims
    ??? dbo.AspNetUserLogins
    ??? dbo.AspNetUserRoles
    ??? dbo.AspNetUsers
    ??? dbo.AspNetUserTokens
    ??? dbo.Clientes ? (vacía)
    ??? dbo.Horarios ? (7 registros)
    ??? dbo.Mesas ? (8 registros)
    ??? dbo.Reservas ? (vacía)
    ??? dbo.Roles ? (3 registros)
    ??? dbo.Usuarios ? (vacía)
```

---

## ?? Queries de Verificación

### Verificar Mesas:
```sql
SELECT * FROM Mesas ORDER BY Numero;
```

**Resultado esperado:** 8 mesas

---

### Verificar Horarios:
```sql
SELECT * FROM Horarios ORDER BY 
    CASE Dia
        WHEN 'Lunes' THEN 1
    WHEN 'Martes' THEN 2
        WHEN 'Miercoles' THEN 3
        WHEN 'Jueves' THEN 4
        WHEN 'Viernes' THEN 5
WHEN 'Sabado' THEN 6
        WHEN 'Domingo' THEN 7
    END;
```

**Resultado esperado:** 7 horarios

---

### Verificar Roles:
```sql
SELECT * FROM Roles;
```

**Resultado esperado:** 3 roles (Administrador, Gerente, Recepcionista)

---

### Verificar Tablas de Identity:
```sql
SELECT COUNT(*) AS TotalUsers FROM AspNetUsers;
SELECT COUNT(*) AS TotalRoles FROM AspNetRoles;
```

**Resultado esperado:** 0 usuarios (se crearán al registrarse)

---

## ? Checklist Final

- ? SQL Server funcionando (SQL2022DEV)
- ? Base de datos `RestaurantReservationDB` creada
- ? **14 tablas** creadas correctamente
- ? **Tablas de Identity** (7 tablas)
- ? **Tablas del Dominio** (7 tablas)
- ? **8 Mesas** insertadas
- ? **7 Horarios** insertados
- ? **3 Roles** insertados
- ? **Índices** y constraints configurados
- ? **Foreign Keys** establecidas
- ? Connection strings configurados
- ? Migraciones aplicadas

---

## ?? Próximos Pasos

### 1. Verificar en SSMS:
- Abre SQL Server Management Studio
- Conecta a `localhost\SQL2022DEV`
- Verifica que `RestaurantReservationDB` existe
- Explora las 14 tablas creadas

### 2. Ejecutar la Aplicación:
```powershell
cd RestaurantReservationSystem.Web
dotnet run
```

### 3. Crear Usuario:
- Navegar a: `https://localhost:5001/Account/Register`
- Email: `admin@restaurant.com`
- Password: `Admin123`

### 4. Crear Cliente:
- Navegar a: `https://localhost:5001/Clientes/Create`
- Completar formulario
- Ver validaciones en tiempo real

### 5. Crear Reserva:
- Navegar a: `https://localhost:5001/Reservas/Create`
- Seleccionar cliente
- Seleccionar mesa disponible
- Ver validación AJAX de disponibilidad

---

## ?? Arquitectura de Datos

### Arquitectura Dual:

**1. Identity (EF Core):**
- Context: `ApplicationDbContext`
- ORM: Entity Framework Core 9.0
- Connection: `DefaultConnection`
- Propósito: Autenticación y autorización

**2. Dominio (EF6):**
- Context: `RestaurantDbContext`
- ORM: Entity Framework 6
- Connection: `RestaurantConnection`
- Propósito: Lógica de negocio del restaurante

**Ventajas:**
- ? Separación de concerns
- ? Identity usa tecnologías modernas (EF Core)
- ? Dominio usa EF6 estable (.NET Framework)
- ? Ambas en la misma base de datos
- ? No hay conflictos entre ORMs

---

## ?? Notas Importantes

### 1. Migraciones Futuras:

**Para Identity (EF Core):**
```powershell
cd RestaurantReservationSystem.Web
dotnet ef migrations add NombreMigracion --context ApplicationDbContext
dotnet ef database update --context ApplicationDbContext
```

**Para Dominio (EF6):**
- Las migraciones ya existen en `Infrastructure\Migrations`
- Ejecutar la aplicación para aplicarlas automáticamente
- O usar el script `CreateDomainTables.sql`

### 2. Backup de la Base de Datos:

```sql
BACKUP DATABASE RestaurantReservationDB 
TO DISK = 'C:\Backups\RestaurantReservationDB.bak'
WITH FORMAT, INIT, NAME = 'Full Backup';
```

### 3. Restaurar Datos Iniciales:

Si necesitas resetear las tablas:
```powershell
sqlcmd -S localhost\SQL2022DEV -d RestaurantReservationDB -i "CreateDomainTables.sql"
```

---

## ?? ¡Base de Datos Lista!

**La base de datos `RestaurantReservationDB` está completamente configurada y lista para usar.**

**Incluye:**
- ? 14 tablas (7 Identity + 7 Dominio)
- ? 8 mesas de ejemplo
- ? 7 horarios de operación
- ? 3 roles del sistema
- ? Índices y constraints
- ? Foreign keys
- ? Datos iniciales

**Ahora puedes:**
1. Ver la base de datos en SSMS
2. Ejecutar la aplicación
3. Registrar usuarios
4. Crear clientes
5. Hacer reservas
6. Ver reportes

**¡Disfruta del sistema Restaurant Reservations!** ???????
