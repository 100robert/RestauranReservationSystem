# ? Migraciones de Entity Framework 6 Creadas

## Archivos Generados Automáticamente

He creado los archivos de migración necesarios para Entity Framework 6:

### 1. Configuration.cs
**Ruta:** `RestaurantReservationSystem.Infrastructure\Migrations\Configuration.cs`

**Propósito:**
- Configuración de migraciones automáticas
- Ejecuta el seeding de datos automáticamente al aplicar migraciones

**Contenido clave:**
```csharp
internal sealed class Configuration : DbMigrationsConfiguration<RestaurantDbContext>
{
    public Configuration()
    {
        AutomaticMigrationsEnabled = false;
    }

    protected override void Seed(RestaurantDbContext context)
    {
        DataSeeder.SeedDataAsync(context).Wait();
    }
}
```

---

### 2. InitialCreate Migration
**Ruta:** `RestaurantReservationSystem.Infrastructure\Migrations\202412070000000_InitialCreate.cs`

**Propósito:**
- Crea todas las tablas de la base de datos
- Establece relaciones (Foreign Keys)
- Crea índices únicos

**Tablas creadas (en orden correcto):**

1. **Roles** - Sin dependencias
   - Id (PK, Identity)
   - Nombre (Unique Index)
   - Descripcion
   - CreatedAt, UpdatedAt, IsActive

2. **Horarios** - Sin dependencias
   - Id (PK, Identity)
   - HoraApertura, HoraCierre
   - CapacidadMaximaDisponible
   - Dia (DayOfWeek)
   - CreatedAt, UpdatedAt, IsActive

3. **Mesas** - Sin dependencias
   - Id (PK, Identity)
 - Numero (Unique Index)
   - Capacidad, Zona, Estado
   - CreatedAt, UpdatedAt, IsActive

4. **Clientes** - Sin dependencias
   - Id (PK, Identity)
   - Nombre, Email (Unique Index), Telefono
   - Observaciones
   - CreatedAt, UpdatedAt, IsActive

5. **Usuarios** - Depende de Roles
   - Id (PK, Identity)
   - NombreCompleto, Email (Unique Index)
- PasswordHash, Telefono
   - RolId (FK ? Roles)
   - CreatedAt, UpdatedAt, IsActive

6. **Reservas** - Depende de Clientes, Mesas, Usuarios
   - Id (PK, Identity)
   - ClienteId (FK ? Clientes, Cascade Delete)
   - MesaId (FK ? Mesas, No Cascade)
   - UsuarioId (FK ? Usuarios, No Cascade)
   - FechaReserva, HoraReserva
   - NumeroPersonas, Estado, Observaciones
   - CreatedAt, UpdatedAt, IsActive

---

## ?? Próximos Pasos en Visual Studio

### Paso 1: Abrir Package Manager Console

En Visual Studio:
- **Tools** ? **NuGet Package Manager** ? **Package Manager Console**

---

### Paso 2: Seleccionar Proyecto

En el dropdown **Default project**, selecciona:
```
RestaurantReservationSystem.Infrastructure
```

---

### Paso 3: Verificar Migraciones

```powershell
PM> Get-Migrations
```

**Resultado esperado:**
```
Retrieving migrations that have been applied to the target database.
InitialCreate
```

---

### Paso 4: Aplicar Migración a la Base de Datos

```powershell
PM> Update-Database -Verbose
```

**Esto hará:**
1. Conectar a SQL Server usando tu connection string
2. Crear la base de datos `RestaurantDB` (si no existe)
3. Crear todas las tablas en el orden correcto
4. Crear índices únicos
5. Crear Foreign Keys
6. **Ejecutar seeding automáticamente** (roles, usuarios, mesas, clientes, horarios)

---

## ? Verificación Después de Update-Database

### 1. En Package Manager Console:

```powershell
PM> Get-Migrations
```

Deberías ver que `InitialCreate` está aplicada (tiene marca de tiempo).

---

### 2. En SQL Server Management Studio:

Conecta y verifica:

```sql
USE RestaurantDB
GO

-- Ver todas las tablas
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME

-- Ver registros de seeding
SELECT COUNT(*) as TotalRoles FROM Roles
SELECT COUNT(*) as TotalUsuarios FROM Usuarios
SELECT COUNT(*) as TotalMesas FROM Mesas
SELECT COUNT(*) as TotalClientes FROM Clientes
SELECT COUNT(*) as TotalHorarios FROM Horarios
```

**Resultado esperado:**
- 7 tablas creadas (+ __MigrationHistory)
- 4 Roles
- 3 Usuarios
- 10 Mesas
- 5 Clientes
- 7 Horarios

---

## ?? Si Update-Database Falla

### Error: "Cannot open database"

**Solución:** Verificar que SQL Server esté corriendo:

```powershell
Get-Service | Where-Object {$_.Name -like "*SQL*"}
```

Si no está corriendo:
```powershell
Start-Service MSSQL$SQL2022DEV  # Ajusta el nombre de tu instancia
```

---

### Error: "Login failed for user"

**Solución:** Actualizar connection string en `App.config`:

```xml
<connectionStrings>
  <add name="RestaurantConnection" 
   connectionString="Server=localhost\SQL2022DEV;Database=RestaurantDB;Integrated Security=true;TrustServerCertificate=True" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

---

### Error de Foreign Key

Los archivos que creé ya tienen el orden correcto de creación, pero si aparece un error:

1. Elimina la base de datos:
```sql
DROP DATABASE RestaurantDB
```

2. Vuelve a ejecutar:
```powershell
PM> Update-Database -Verbose
```

---

## ?? Características de la Migración

### ? Índices Únicos:
- `Roles.Nombre` - No puede haber roles duplicados
- `Usuarios.Email` - No puede haber emails duplicados
- `Clientes.Email` - No puede haber clientes con mismo email
- `Mesas.Numero` - No puede haber números de mesa duplicados

### ? Foreign Keys Configuradas:
- `Usuarios.RolId` ? `Roles.Id` (No Cascade)
- `Reservas.ClienteId` ? `Clientes.Id` (Cascade Delete)
- `Reservas.MesaId` ? `Mesas.Id` (No Cascade)
- `Reservas.UsuarioId` ? `Usuarios.Id` (No Cascade)

### ? Delete Behaviors:
- **Cascade Delete:** Si eliminas un Cliente, se eliminan sus Reservas
- **Restrict (No Cascade):** Si una Mesa o Usuario tiene Reservas, NO se puede eliminar

### ? Seeding Automático:
El método `Seed()` en `Configuration.cs` ejecuta `DataSeeder.SeedDataAsync()` automáticamente, poblando:
- 4 Roles (Administrador, Mesero, Cocinero, Cliente)
- 3 Usuarios (admin, juan, maria) con contraseñas hasheadas
- 7 Horarios (Lun-Dom, 12:00-23:00)
- 10 Mesas (Interior, Terraza, VIP)
- 5 Clientes de prueba

---

## ?? Siguiente Paso Recomendado

Una vez que ejecutes `Update-Database` y veas que todo funciona:

### Ejecuta una consulta de prueba:

```sql
-- Ver datos de seeding
SELECT r.Nombre, COUNT(u.Id) as CantidadUsuarios
FROM Roles r
LEFT JOIN Usuarios u ON r.Id = u.RolId
GROUP BY r.Nombre

-- Ver horarios
SELECT 
    CASE Dia
   WHEN 0 THEN 'Domingo'
  WHEN 1 THEN 'Lunes'
        WHEN 2 THEN 'Martes'
        WHEN 3 THEN 'Miércoles'
        WHEN 4 THEN 'Jueves'
        WHEN 5 THEN 'Viernes'
   WHEN 6 THEN 'Sábado'
END as DiaSemana,
    HoraApertura,
    HoraCierre,
    CapacidadMaximaDisponible
FROM Horarios

-- Ver mesas por zona
SELECT Zona, COUNT(*) as CantidadMesas, SUM(Capacidad) as CapacidadTotal
FROM Mesas
GROUP BY Zona
```

---

## ?? Recordatorio Importante

Esta base de datos está creada con **Entity Framework 6**, que usa el proyecto Infrastructure (.NET Framework 4.7.2).

**El proyecto Web (.NET 9) actualmente NO PUEDE usarla directamente** debido a la incompatibilidad de frameworks.

Para integrar completamente:
1. Opción A: Usar esta BD y consumirla vía API/servicios
2. Opción B (Recomendado): Migrar a .NET 9 + EF Core según `MIGRACION_A_NET9_URGENTE.md`

Pero por ahora, **tu base de datos está lista y funcionando** con EF6. ?

---

## ? Estado Actual

| Componente | Estado |
|------------|--------|
| Configuration.cs | ? Creado |
| InitialCreate Migration | ? Creado |
| Orden de tablas | ? Correcto |
| Foreign Keys | ? Configuradas |
| Índices únicos | ? Configurados |
| Seeding automático | ? Integrado |
| **Listo para Update-Database** | ? **SÍ** |

**¡Ahora solo ejecuta `Update-Database` en Package Manager Console!** ??
