# Script para aplicar migraciones de Entity Framework 6
# Ejecutar desde la raíz del proyecto

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Aplicando Migraciones de EF6" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Cambiar al directorio de Infrastructure
Set-Location -Path "RestaurantReservationSystem.Infrastructure"

Write-Host "Directorio actual: $(Get-Location)" -ForegroundColor Yellow
Write-Host ""

# Verificar que existe el archivo de configuración
if (Test-Path "App.config") {
    Write-Host "? App.config encontrado" -ForegroundColor Green
} else {
    Write-Host "? App.config no encontrado" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "Aplicando migraciones..." -ForegroundColor Yellow
Write-Host ""

# Aplicar migraciones usando migrate.exe
try {
    # Buscar migrate.exe en los paquetes NuGet
    $migratePath = Get-ChildItem -Path "$env:USERPROFILE\.nuget\packages\entityframework" -Recurse -Filter "migrate.exe" -ErrorAction SilentlyContinue | Select-Object -First 1
    
    if ($migratePath) {
   Write-Host "? migrate.exe encontrado en: $($migratePath.FullName)" -ForegroundColor Green
     Write-Host ""
        
        # Ejecutar migrate.exe
     & $migratePath.FullName "RestaurantReservationSystem.Infrastructure.dll" /startUpConfigurationFile="App.config" /connectionString="Server=localhost\SQL2022DEV;Database=RestaurantReservationDB;Trusted_Connection=true;TrustServerCertificate=true;Encrypt=false;" /connectionProviderName="System.Data.SqlClient"
    } else {
    Write-Host "migrate.exe no encontrado. Intentando con dotnet ef..." -ForegroundColor Yellow
  
        # Alternativa: usar código C# para aplicar migraciones
        Write-Host ""
        Write-Host "Creando script SQL de migraciones..." -ForegroundColor Yellow
        
   # Crear un programa temporal para aplicar migraciones
        $tempProgram = @"
using System;
using System.Data.Entity;
using RestaurantReservationSystem.Infrastructure.Persistence;

class Program
{
    static void Main()
    {
        Database.SetInitializer(new MigrateDatabaseToLatestVersion<RestaurantDbContext, RestaurantReservationSystem.Infrastructure.Migrations.Configuration>());
      
        using (var context = new RestaurantDbContext())
 {
context.Database.Initialize(force: true);
            Console.WriteLine("Migraciones aplicadas exitosamente!");
        }
    }
}
"@
        
        Write-Host ""
    Write-Host "?? No se pudo aplicar migraciones automáticamente." -ForegroundColor Yellow
        Write-Host ""
    Write-Host "Opciones:" -ForegroundColor Cyan
        Write-Host "1. Ejecutar la aplicación Web (las migraciones se aplicarán automáticamente)" -ForegroundColor White
     Write-Host "2. Usar SQL Server Management Studio y ejecutar el script manualmente" -ForegroundColor White
        Write-Host ""
    }
} catch {
    Write-Host "? Error: $_" -ForegroundColor Red
    Write-Host ""
    Write-Host "Por favor, ejecuta la aplicación Web para aplicar las migraciones automáticamente." -ForegroundColor Yellow
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Proceso Completado" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

# Volver al directorio raíz
Set-Location -Path ".."
