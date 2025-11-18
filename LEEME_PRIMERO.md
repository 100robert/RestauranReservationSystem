# ?? GUÍA RÁPIDA - ¿Qué Hacer Ahora?

## ? Lo que YA está listo

### ?? Entidades del Dominio (100% completas)
```
RestaurantReservationSystem.Domain\Entities\
??? BaseEntity.cs          ?
??? Rol.cs      ?
??? Usuario.cs ?
??? Cliente.cs        ?
??? Mesa.cs          ?
??? Horario.cs         ?
??? Reserva.cs     ?
```

### ??? Infraestructura de Datos (99% completa)
```
RestaurantReservationSystem.Infrastructure\
??? Persistence\
?   ??? RestaurantDbContext.cs  ?
??? packages.config   ?
??? App.config                  ?
```

## ?? Lo ÚNICO que falta: Instalar Entity Framework 6

### ?? Opción 1: AUTOMÁTICA (Recomendada)

**Solo tienes que hacer esto:**

1. **Cierra Visual Studio** ??
2. **Doble clic en `Instalar-EF6.bat`** ???
3. **Espera a que termine** ?
4. **Abre Visual Studio** ?
5. **Build > Rebuild Solution** ??

**¡Y LISTO!** Todo funcionará. ??

---

### ?? Opción 2: Manual con NuGet (Si prefieres hacerlo tú)

1. Abre Visual Studio
2. Clic derecho en proyecto `RestaurantReservationSystem.Infrastructure`
3. "Administrar paquetes NuGet..."
4. Buscar: `EntityFramework`
5. Instalar versión `6.4.4`

---

## ?? Después de instalar EF6

### Siguiente paso: Crear la Base de Datos

En la **Consola del Administrador de Paquetes**:

```powershell
# 1. Habilitar migraciones
Enable-Migrations -ProjectName RestaurantReservationSystem.Infrastructure

# 2. Crear migración inicial
Add-Migration InitialCreate -ProjectName RestaurantReservationSystem.Infrastructure

# 3. Crear la base de datos
Update-Database -ProjectName RestaurantReservationSystem.Infrastructure
```

### Configurar la cadena de conexión

En el `Web.config` del proyecto Web, agrega:

```xml
<connectionStrings>
  <add name="RestaurantConnection" 
       connectionString="Server=.;Database=RestaurantDB;Integrated Security=true;TrustServerCertificate=True" 
     providerName="System.Data.SqlClient" />
</connectionStrings>
```

---

## ?? Archivos de Ayuda Disponibles

| Archivo | Para qué sirve |
|---------|----------------|
| `Instalar-EF6.bat` | **Script automático** para instalar EF6 |
| `Install-EntityFramework.ps1` | Script PowerShell detallado |
| `INSTALACION_EF6_PENDIENTE.md` | Instrucciones detalladas de instalación |
| `SETUP_INSTRUCTIONS.md` | Guía completa de configuración |

---

## ?? ¿Qué incluye tu arquitectura?

### Relaciones Configuradas
- ? Usuario ?? Rol (Many-to-One)
- ? Reserva ?? Cliente (Many-to-One, Cascade)
- ? Reserva ?? Mesa (Many-to-One, Restrict)
- ? Reserva ?? Usuario (Many-to-One, Restrict)

### Validaciones Configuradas
- ? Emails únicos (Usuario y Cliente)
- ? Número de mesa único
- ? Nombre de rol único
- ? Longitudes máximas para todos los strings
- ? Propiedades requeridas marcadas

### Delete Behaviors
- ? Cliente eliminado = Reservas eliminadas (Cascade)
- ? Mesa/Usuario con reservas = No se puede eliminar (Restrict)

---

## ?? Resumen Ultra-Rápido

**SOLO NECESITAS HACER:**
```
1. Cerrar Visual Studio
2. Ejecutar Instalar-EF6.bat
3. Abrir Visual Studio
4. Rebuild Solution
```

**Y ya puedes empezar a usar tu DbContext! ??**

---

## ? ¿Problemas?

Si el script automático no funciona:
- Usa la **Opción Manual** en `INSTALACION_EF6_PENDIENTE.md`
- Revisa `SETUP_INSTRUCTIONS.md` para más detalles
- Todos los pasos están documentados paso a paso

**¡Tu arquitectura está lista! Solo falta ese pequeño paso.** ??
