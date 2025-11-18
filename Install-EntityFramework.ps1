# Script de Instalación Automática de Entity Framework 6
# Este script descarga e instala Entity Framework 6.4.4 en el proyecto Infrastructure

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Instalador de Entity Framework 6.4.4" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Rutas
$solutionDir = "E:\protectos_programación\RestaurantReservationSystem"
$infrastructureDir = "$solutionDir\RestaurantReservationSystem.Infrastructure"
$packagesDir = "$solutionDir\packages"

Write-Host "PASO 1: Verificando que Visual Studio esté cerrado..." -ForegroundColor Yellow
$vsProcesses = Get-Process | Where-Object { $_.ProcessName -like "*devenv*" }
if ($vsProcesses) {
    Write-Host "ADVERTENCIA: Visual Studio está abierto. Por favor ciérralo antes de continuar." -ForegroundColor Red
    Write-Host "Presiona cualquier tecla después de cerrar Visual Studio..."
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
}

Write-Host "PASO 2: Creando directorio de paquetes..." -ForegroundColor Yellow
if (!(Test-Path $packagesDir)) {
    New-Item -ItemType Directory -Path $packagesDir | Out-Null
    Write-Host "? Directorio de paquetes creado" -ForegroundColor Green
} else {
    Write-Host "? Directorio de paquetes ya existe" -ForegroundColor Green
}

Write-Host "PASO 3: Descargando Entity Framework 6.4.4..." -ForegroundColor Yellow
$efPackagePath = "$packagesDir\EntityFramework.6.4.4"
if (!(Test-Path $efPackagePath)) {
    try {
  # Usar NuGet.exe si está disponible
        $nugetExe = "$solutionDir\.nuget\nuget.exe"
        if (!(Test-Path $nugetExe)) {
            Write-Host "Descargando NuGet.exe..." -ForegroundColor Cyan
    $nugetDir = "$solutionDir\.nuget"
      if (!(Test-Path $nugetDir)) {
 New-Item -ItemType Directory -Path $nugetDir | Out-Null
        }
            Invoke-WebRequest -Uri "https://dist.nuget.org/win-x86-commandline/latest/nuget.exe" -OutFile $nugetExe
        Write-Host "? NuGet.exe descargado" -ForegroundColor Green
  }
        
        # Instalar el paquete
        & $nugetExe install EntityFramework -Version 6.4.4 -OutputDirectory $packagesDir
      Write-Host "? Entity Framework 6.4.4 descargado" -ForegroundColor Green
    } catch {
        Write-Host "? Error al descargar: $_" -ForegroundColor Red
        Write-Host "Por favor, instala manualmente usando Visual Studio." -ForegroundColor Yellow
        exit 1
    }
} else {
Write-Host "? Entity Framework 6.4.4 ya está descargado" -ForegroundColor Green
}

Write-Host "PASO 4: Actualizando archivo .csproj..." -ForegroundColor Yellow
$csprojPath = "$infrastructureDir\RestaurantReservationSystem.Infrastructure.csproj"
if (Test-Path $csprojPath) {
    try {
        [xml]$csproj = Get-Content $csprojPath
   
        # Verificar si ya tiene la referencia
        $hasEFReference = $csproj.Project.ItemGroup.Reference | Where-Object { $_.Include -like "EntityFramework*" }
  
  if (!$hasEFReference) {
   # Encontrar el ItemGroup de referencias
    $referenceGroup = $csproj.Project.ItemGroup | Where-Object { $_.Reference } | Select-Object -First 1
     
            # Crear referencias a EntityFramework
            $efReference = $csproj.CreateElement("Reference")
   $efReference.SetAttribute("Include", "EntityFramework, Version=6.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089, processorArchitecture=MSIL")
 $hintPath1 = $csproj.CreateElement("HintPath")
            $hintPath1.InnerText = "..\packages\EntityFramework.6.4.4\lib\net45\EntityFramework.dll"
   $efReference.AppendChild($hintPath1) | Out-Null
       $referenceGroup.AppendChild($efReference) | Out-Null
     
            $efSqlReference = $csproj.CreateElement("Reference")
    $efSqlReference.SetAttribute("Include", "EntityFramework.SqlServer, Version=6.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089, processorArchitecture=MSIL")
            $hintPath2 = $csproj.CreateElement("HintPath")
            $hintPath2.InnerText = "..\packages\EntityFramework.6.4.4\lib\net45\EntityFramework.SqlServer.dll"
       $efSqlReference.AppendChild($hintPath2) | Out-Null
   $referenceGroup.AppendChild($efSqlReference) | Out-Null
     
       $dataAnnotations = $csproj.CreateElement("Reference")
          $dataAnnotations.SetAttribute("Include", "System.ComponentModel.DataAnnotations")
        $referenceGroup.AppendChild($dataAnnotations) | Out-Null
    
    # Agregar archivo de compilación para el DbContext
            $compileGroup = $csproj.Project.ItemGroup | Where-Object { $_.Compile } | Select-Object -First 1
            $dbContextCompile = $csproj.CreateElement("Compile")
    $dbContextCompile.SetAttribute("Include", "Persistence\RestaurantDbContext.cs")
   $compileGroup.AppendChild($dbContextCompile) | Out-Null
      
     # Agregar packages.config
          $noneGroup = $csproj.CreateElement("ItemGroup")
         $packagesConfig = $csproj.CreateElement("None")
    $packagesConfig.SetAttribute("Include", "packages.config")
  $noneGroup.AppendChild($packagesConfig) | Out-Null
     $csproj.Project.AppendChild($noneGroup) | Out-Null
            
            # Guardar cambios
            $csproj.Save($csprojPath)
   Write-Host "? Archivo .csproj actualizado correctamente" -ForegroundColor Green
        } else {
      Write-Host "? Referencias a Entity Framework ya existen en .csproj" -ForegroundColor Green
        }
    } catch {
      Write-Host "? Error al actualizar .csproj: $_" -ForegroundColor Red
        Write-Host "Deberás agregar las referencias manualmente." -ForegroundColor Yellow
 }
} else {
    Write-Host "? No se encontró el archivo .csproj" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "¡INSTALACIÓN COMPLETADA!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Próximos pasos:" -ForegroundColor Yellow
Write-Host "1. Abre la solución en Visual Studio" -ForegroundColor White
Write-Host "2. Limpia y reconstruye la solución (Build > Rebuild Solution)" -ForegroundColor White
Write-Host "3. Verifica que no haya errores de compilación" -ForegroundColor White
Write-Host ""
Write-Host "Presiona cualquier tecla para salir..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
