# Script para inicializar Git y subir a GitHub
# Ejecutar en PowerShell

Write-Host "==================================" -ForegroundColor Cyan
Write-Host "Restaurant Reservation System" -ForegroundColor Cyan
Write-Host "Subida a GitHub" -ForegroundColor Cyan
Write-Host "==================================" -ForegroundColor Cyan
Write-Host ""

# Verificar si Git está instalado
$gitInstalled = Get-Command git -ErrorAction SilentlyContinue
if (-not $gitInstalled) {
    Write-Host "ERROR: Git no está instalado" -ForegroundColor Red
    Write-Host "Descárgalo desde: https://git-scm.com/downloads" -ForegroundColor Yellow
    exit 1
}

Write-Host "Git detectado: " -NoNewline
git --version
Write-Host ""

# Paso 1: Inicializar repositorio
Write-Host "[1/7] Inicializando repositorio Git..." -ForegroundColor Green
if (Test-Path .git) {
    Write-Host "Repositorio Git ya existe" -ForegroundColor Yellow
} else {
 git init
    Write-Host "Repositorio inicializado" -ForegroundColor Green
}
Write-Host ""

# Paso 2: Configurar usuario (si no está configurado)
Write-Host "[2/7] Verificando configuración de Git..." -ForegroundColor Green
$userName = git config --global user.name
$userEmail = git config --global user.email

if (-not $userName) {
 $newName = Read-Host "Ingresa tu nombre para Git"
    git config --global user.name "$newName"
}

if (-not $userEmail) {
    $newEmail = Read-Host "Ingresa tu email para Git"
    git config --global user.email "$newEmail"
}

Write-Host "Usuario: $(git config --global user.name)" -ForegroundColor Cyan
Write-Host "Email: $(git config --global user.email)" -ForegroundColor Cyan
Write-Host ""

# Paso 3: Agregar archivos
Write-Host "[3/7] Agregando archivos al staging..." -ForegroundColor Green
git add .
Write-Host "Archivos agregados" -ForegroundColor Green
Write-Host ""

# Paso 4: Primer commit
Write-Host "[4/7] Creando primer commit..." -ForegroundColor Green
git commit -m "Initial commit: Restaurant Reservation System

- Arquitectura en capas (Domain, Infrastructure, Web)
- ASP.NET Core 9.0 con Razor Views
- Sistema de autenticación con Identity
- Gestión completa de reservas, mesas y clientes
- Dashboards para Administrador, Mesero y Cliente
- Sistema de reportes con gráficos
- Gestión de usuarios y roles
- Panel de diagnóstico
- Diseño responsive con Bootstrap 5"

Write-Host "Commit creado exitosamente" -ForegroundColor Green
Write-Host ""

# Paso 5: Crear rama main (si no existe)
Write-Host "[5/7] Configurando rama principal..." -ForegroundColor Green
$currentBranch = git branch --show-current
if ($currentBranch -ne "main") {
    git branch -M main
  Write-Host "Rama renombrada a 'main'" -ForegroundColor Green
} else {
    Write-Host "Ya estás en la rama 'main'" -ForegroundColor Cyan
}
Write-Host ""

# Paso 6: Conectar con GitHub
Write-Host "[6/7] Configurando repositorio remoto..." -ForegroundColor Green
Write-Host ""
Write-Host "INSTRUCCIONES:" -ForegroundColor Yellow
Write-Host "1. Ve a GitHub.com" -ForegroundColor White
Write-Host "2. Haz clic en '+' > 'New repository'" -ForegroundColor White
Write-Host "3. Nombre: RestaurantReservationSystem" -ForegroundColor White
Write-Host "4. NO inicialices con README (ya lo tenemos)" -ForegroundColor White
Write-Host "5. Crea el repositorio" -ForegroundColor White
Write-Host "6. Copia la URL del repositorio" -ForegroundColor White
Write-Host ""

$repoUrl = Read-Host "Pega la URL de tu repositorio GitHub (ejemplo: https://github.com/usuario/RestaurantReservationSystem.git)"

if ($repoUrl) {
 # Verificar si ya existe un remote origin
    $existingRemote = git remote get-url origin 2>$null
    if ($existingRemote) {
        Write-Host "Actualizando remote origin..." -ForegroundColor Yellow
        git remote set-url origin $repoUrl
    } else {
   git remote add origin $repoUrl
    }
    Write-Host "Repositorio remoto configurado" -ForegroundColor Green
} else {
    Write-Host "URL no proporcionada. Puedes configurarlo después con:" -ForegroundColor Yellow
    Write-Host "git remote add origin <URL>" -ForegroundColor White
}
Write-Host ""

# Paso 7: Push a GitHub
Write-Host "[7/7] Subiendo a GitHub..." -ForegroundColor Green
if ($repoUrl) {
    $pushChoice = Read-Host "¿Deseas hacer push ahora? (S/N)"
    if ($pushChoice -eq "S" -or $pushChoice -eq "s") {
        git push -u origin main
        Write-Host ""
   Write-Host "==================================" -ForegroundColor Green
        Write-Host "¡ÉXITO!" -ForegroundColor Green
        Write-Host "==================================" -ForegroundColor Green
        Write-Host "Tu proyecto está en GitHub" -ForegroundColor Cyan
        Write-Host "URL: $repoUrl" -ForegroundColor White
    } else {
        Write-Host "Puedes hacer push después con:" -ForegroundColor Yellow
  Write-Host "git push -u origin main" -ForegroundColor White
    }
} else {
    Write-Host "Configura el remote y luego ejecuta:" -ForegroundColor Yellow
    Write-Host "git push -u origin main" -ForegroundColor White
}
Write-Host ""

Write-Host "==================================" -ForegroundColor Cyan
Write-Host "SIGUIENTE PASOS RECOMENDADOS:" -ForegroundColor Cyan
Write-Host "==================================" -ForegroundColor Cyan
Write-Host "1. Edita README.md con tu información" -ForegroundColor White
Write-Host "2. Agrega screenshots en docs/screenshots/" -ForegroundColor White
Write-Host "3. Actualiza LICENSE con tu nombre" -ForegroundColor White
Write-Host "4. Configura GitHub Actions (CI/CD)" -ForegroundColor White
Write-Host "5. Agrega badges al README" -ForegroundColor White
Write-Host ""
Write-Host "Comandos útiles:" -ForegroundColor Yellow
Write-Host "  git status          - Ver estado" -ForegroundColor White
Write-Host "  git add .     - Agregar cambios" -ForegroundColor White
Write-Host "  git commit -m ''    - Hacer commit" -ForegroundColor White
Write-Host "  git push       - Subir cambios" -ForegroundColor White
Write-Host "  git pull  - Bajar cambios" -ForegroundColor White
Write-Host ""
Write-Host "¡Listo! ??" -ForegroundColor Green
