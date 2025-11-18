// ?? IMPORTANTE: Este código requiere que Infrastructure y Domain sean .NET9
// Ver archivo: MIGRACION_A_NET9_URGENTE.md para instrucciones de migración

// ?? NOTA TEMPORAL: Infrastructure usa EF6 (.NET Framework4.7.2)
// Las dependencias se registran manualmente en los controllers
// Para usar inyección automática, migrar Infrastructure a .NET9 con EF Core

using System.Data.Entity; // EF6
using System.Data.Entity.Migrations; // EF6 Migrations API
using System.Data.Entity.Infrastructure; // EF6 DbConnectionInfo
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using RestaurantReservationSystem.Web.Mappings;
using RestaurantReservationSystem.Web.Data;
using RestaurantReservationSystem.Domain.Repositories; // DI manual EF6
using RestaurantReservationSystem.Domain.Services; // DI manual EF6
using RestaurantReservationSystem.Infrastructure.Persistence; // DI manual EF6
using RestaurantReservationSystem.Infrastructure.Persistence.Repositories; // DI manual EF6
using RestaurantReservationSystem.Infrastructure.Services; // DI manual EF6
using RestaurantReservationSystem.Infrastructure.Data; // <-- Agregado

var builder = WebApplication.CreateBuilder(args);

// EF6: provider
System.Data.Entity.DbConfiguration.SetConfiguration(new RestaurantReservationSystem.Infrastructure.Persistence.Ef6DbConfiguration());
// Deshabilitar inicialización/migraciones automáticas de EF6; usamos esquema existente
Database.SetInitializer<RestaurantReservationSystem.Infrastructure.Persistence.RestaurantDbContext>(null);

// Registrar RestaurantDbContext (EF6) con cadena de conexión
var ef6Conn = builder.Configuration.GetConnectionString("RestaurantConnection");
if (string.IsNullOrWhiteSpace(ef6Conn))
{
 ef6Conn = builder.Configuration.GetConnectionString("DefaultConnection");
}
if (string.IsNullOrWhiteSpace(ef6Conn))
{
 throw new InvalidOperationException("No se encontró la cadena de conexión 'RestaurantConnection' ni 'DefaultConnection' en appsettings.json");
}

builder.Services.AddScoped<RestaurantReservationSystem.Infrastructure.Persistence.RestaurantDbContext>(
 _ => new RestaurantReservationSystem.Infrastructure.Persistence.RestaurantDbContext(ef6Conn));

// Repositorios y servicios (EF6)
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IMesaRepository, MesaRepository>();
builder.Services.AddScoped<IReservaRepository, ReservaRepository>();
builder.Services.AddScoped<IHorarioRepository, HorarioRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Servicios de dominio
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IMesaService, MesaService>();
builder.Services.AddScoped<IReservaService, ReservaService>();
builder.Services.AddScoped<IHorarioService, HorarioService>();

//1. DbContext para ASP.NET Core Identity
builder.Services.AddDbContext<ApplicationDbContext>(options =>
 options.UseSqlServer(
 builder.Configuration.GetConnectionString("DefaultConnection"),
 sqlOptions =>
 {
 sqlOptions.EnableRetryOnFailure(
 maxRetryCount:5,
 maxRetryDelay: TimeSpan.FromSeconds(30),
 errorNumbersToAdd: null);
 }));

//2. ASP.NET Core Identity
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
 // Sign in settings
 options.SignIn.RequireConfirmedAccount = false;
 options.SignIn.RequireConfirmedEmail = false;
 options.SignIn.RequireConfirmedPhoneNumber = false;
 
 // Password settings
 options.Password.RequireDigit = true;
 options.Password.RequireLowercase = true;
 options.Password.RequireNonAlphanumeric = false;
 options.Password.RequireUppercase = true;
 options.Password.RequiredLength =6;
 options.Password.RequiredUniqueChars =1;
 
 // Lockout settings
 options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
 options.Lockout.MaxFailedAccessAttempts =5;
 options.Lockout.AllowedForNewUsers = true;
 
 // User settings
 options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
 options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

//3. Configurar cookies
builder.Services.ConfigureApplicationCookie(options =>
{
 options.Cookie.HttpOnly = true;
 options.ExpireTimeSpan = TimeSpan.FromHours(2);
 options.LoginPath = "/Account/Login";
 options.AccessDeniedPath = "/Account/AccessDenied";
 options.SlidingExpiration = true;
});

//5. Agregar AutoMapper con perfiles de mapeo
builder.Services.AddAutoMapper(typeof(MappingProfile));

//6. Agregar soporte para Controllers y Views (MVC)
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(); // Para Identity UI pages

//7. Agregar servicios adicionales
builder.Services.AddSession(options =>
{
 options.IdleTimeout = TimeSpan.FromMinutes(30);
 options.Cookie.HttpOnly = true;
 options.Cookie.IsEssential = true;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
 var services = scope.ServiceProvider;
 try
 {
 // Identity (EF Core)
 var identity = services.GetRequiredService<RestaurantReservationSystem.Web.Data.ApplicationDbContext>();
 identity.Database.Migrate();
 // Seed roles y usuarios demo
 await IdentityDataSeeder.SeedAsync(services);

 // Inicializar el contexto EF6 (warm-up, sin comprobar compatibilidad)
 var ef6ctx = services.GetRequiredService<RestaurantReservationSystem.Infrastructure.Persistence.RestaurantDbContext>();
 ef6ctx.Database.Initialize(false);

        // Auto-fix extendido: validar tablas, columnas, índices y FKs esenciales (idempotente)
        try
        {
            ef6ctx.Database.ExecuteSqlCommand(@"
-- ====== TABLAS BÁSICAS ======
IF OBJECT_ID('dbo.Roles','U') IS NULL
BEGIN
    CREATE TABLE dbo.Roles(
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL,
        Descripcion NVARCHAR(500) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT(GETDATE()),
        UpdatedAt DATETIME NOT NULL DEFAULT(GETDATE()),
        IsActive BIT NOT NULL DEFAULT(1)
    );
END;

IF OBJECT_ID('dbo.Usuarios','U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuarios(
        Id INT IDENTITY(1,1) PRIMARY KEY,
        NombreCompleto NVARCHAR(200) NOT NULL,
        Email NVARCHAR(255) NOT NULL,
        PasswordHash NVARCHAR(500) NOT NULL DEFAULT(''),
        Telefono NVARCHAR(20) NULL,
        RolId INT NOT NULL,
        CreatedAt DATETIME NOT NULL DEFAULT(GETDATE()),
        UpdatedAt DATETIME NOT NULL DEFAULT(GETDATE()),
        IsActive BIT NOT NULL DEFAULT(1)
    );
END;

IF OBJECT_ID('dbo.Clientes','U') IS NULL
BEGIN
    CREATE TABLE dbo.Clientes(
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(200) NOT NULL,
        Email NVARCHAR(255) NOT NULL,
        Telefono NVARCHAR(20) NULL,
        Observaciones NVARCHAR(1000) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT(GETDATE()),
        UpdatedAt DATETIME NOT NULL DEFAULT(GETDATE()),
        IsActive BIT NOT NULL DEFAULT(1)
    );
END;

IF OBJECT_ID('dbo.Mesas','U') IS NULL
BEGIN
    CREATE TABLE dbo.Mesas(
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Numero INT NOT NULL,
        Capacidad INT NOT NULL,
        Zona NVARCHAR(50) NOT NULL,
        Estado NVARCHAR(50) NOT NULL DEFAULT('Disponible'),
        CreatedAt DATETIME NOT NULL DEFAULT(GETDATE()),
        UpdatedAt DATETIME NOT NULL DEFAULT(GETDATE()),
        IsActive BIT NOT NULL DEFAULT(1)
    );
END;

IF OBJECT_ID('dbo.Horarios','U') IS NULL
BEGIN
    CREATE TABLE dbo.Horarios(
        Id INT IDENTITY(1,1) PRIMARY KEY,
        HoraApertura TIME(7) NOT NULL,
        HoraCierre TIME(7) NOT NULL,
        CapacidadMaximaDisponible INT NOT NULL,
        Dia INT NOT NULL,
        CreatedAt DATETIME NOT NULL DEFAULT(GETDATE()),
        UpdatedAt DATETIME NOT NULL DEFAULT(GETDATE()),
        IsActive BIT NOT NULL DEFAULT(1)
    );
END;

IF OBJECT_ID('dbo.Reservas','U') IS NULL
BEGIN
    CREATE TABLE dbo.Reservas(
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ClienteId INT NOT NULL,
        MesaId INT NOT NULL,
        UsuarioId INT NOT NULL DEFAULT(1),
        FechaReserva DATETIME NOT NULL,
        HoraReserva TIME(7) NOT NULL,
        NumeroPersonas INT NOT NULL,
        Estado NVARCHAR(50) NOT NULL DEFAULT('Confirmada'),
        Observaciones NVARCHAR(500) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT(GETDATE()),
        UpdatedAt DATETIME NOT NULL DEFAULT(GETDATE()),
        IsActive BIT NOT NULL DEFAULT(1)
    );
END;

-- ====== COLUMNAS CRÍTICAS (solo si faltan) ======
-- Usuarios: asegurar columnas requeridas
IF COL_LENGTH('dbo.Usuarios','NombreCompleto') IS NULL 
    ALTER TABLE dbo.Usuarios ADD NombreCompleto NVARCHAR(200) NOT NULL CONSTRAINT DF_Usuarios_NombreCompleto DEFAULT('');
    
IF COL_LENGTH('dbo.Usuarios','Email') IS NULL 
    ALTER TABLE dbo.Usuarios ADD Email NVARCHAR(255) NOT NULL CONSTRAINT DF_Usuarios_Email DEFAULT('unknown@local');
    
IF COL_LENGTH('dbo.Usuarios','PasswordHash') IS NULL 
    ALTER TABLE dbo.Usuarios ADD PasswordHash NVARCHAR(500) NOT NULL CONSTRAINT DF_Usuarios_PasswordHash DEFAULT('');
    
IF COL_LENGTH('dbo.Usuarios','Telefono') IS NULL 
    ALTER TABLE dbo.Usuarios ADD Telefono NVARCHAR(20) NULL;
    
IF COL_LENGTH('dbo.Usuarios','RolId') IS NULL 
    ALTER TABLE dbo.Usuarios ADD RolId INT NOT NULL CONSTRAINT DF_Usuarios_RolId DEFAULT(1);

-- Reservas: asegurar UsuarioId
IF COL_LENGTH('dbo.Reservas','UsuarioId') IS NULL 
    ALTER TABLE dbo.Reservas ADD UsuarioId INT NOT NULL CONSTRAINT DF_Reservas_UsuarioId2 DEFAULT(1);

-- Mesas: asegurar Estado
IF COL_LENGTH('dbo.Mesas','Estado') IS NULL 
    ALTER TABLE dbo.Mesas ADD Estado NVARCHAR(50) NOT NULL CONSTRAINT DF_Mesas_Estado DEFAULT('Disponible');

-- ====== ÍNDICES ======
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_Cliente_Email' AND object_id = OBJECT_ID('dbo.Clientes'))
    CREATE UNIQUE INDEX IX_Cliente_Email ON dbo.Clientes(Email);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_Mesa_Numero' AND object_id = OBJECT_ID('dbo.Mesas'))
    CREATE UNIQUE INDEX IX_Mesa_Numero ON dbo.Mesas(Numero);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_Usuario_Email' AND object_id = OBJECT_ID('dbo.Usuarios'))
    CREATE UNIQUE INDEX IX_Usuario_Email ON dbo.Usuarios(Email);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_Reservas_ClienteId' AND object_id = OBJECT_ID('dbo.Reservas'))
    CREATE INDEX IX_Reservas_ClienteId ON dbo.Reservas(ClienteId);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_Reservas_MesaId' AND object_id = OBJECT_ID('dbo.Reservas'))
    CREATE INDEX IX_Reservas_MesaId ON dbo.Reservas(MesaId);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_Reservas_UsuarioId' AND object_id = OBJECT_ID('dbo.Reservas'))
    CREATE INDEX IX_Reservas_UsuarioId ON dbo.Reservas(UsuarioId);

-- ====== FOREIGN KEYS ======
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name='FK_Usuarios_Roles')
    AND OBJECT_ID('dbo.Usuarios','U') IS NOT NULL AND OBJECT_ID('dbo.Roles','U') IS NOT NULL
BEGIN
    ALTER TABLE dbo.Usuarios WITH CHECK ADD CONSTRAINT FK_Usuarios_Roles FOREIGN KEY (RolId) REFERENCES dbo.Roles(Id);
END;

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name='FK_Reservas_Clientes')
    AND OBJECT_ID('dbo.Reservas','U') IS NOT NULL AND OBJECT_ID('dbo.Clientes','U') IS NOT NULL
BEGIN
    ALTER TABLE dbo.Reservas WITH CHECK ADD CONSTRAINT FK_Reservas_Clientes FOREIGN KEY (ClienteId) REFERENCES dbo.Clientes(Id);
END;

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name='FK_Reservas_Mesas')
    AND OBJECT_ID('dbo.Reservas','U') IS NOT NULL AND OBJECT_ID('dbo.Mesas','U') IS NOT NULL
BEGIN
    ALTER TABLE dbo.Reservas WITH CHECK ADD CONSTRAINT FK_Reservas_Mesas FOREIGN KEY (MesaId) REFERENCES dbo.Mesas(Id);
END;

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name='FK_Reservas_Usuarios_UsuarioId')
    AND OBJECT_ID('dbo.Reservas','U') IS NOT NULL AND OBJECT_ID('dbo.Usuarios','U') IS NOT NULL
BEGIN
    ALTER TABLE dbo.Reservas WITH CHECK ADD CONSTRAINT FK_Reservas_Usuarios_UsuarioId FOREIGN KEY (UsuarioId) REFERENCES dbo.Usuarios(Id);
END;

-- ====== SEED BÁSICO ROLES (por si el seeder no corre) ======
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Nombre='Administrador') 
    INSERT INTO dbo.Roles(Nombre,Descripcion,CreatedAt,UpdatedAt,IsActive) VALUES('Administrador','Acceso total',GETDATE(),GETDATE(),1);

IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Nombre='Mesero') 
    INSERT INTO dbo.Roles(Nombre,Descripcion,CreatedAt,UpdatedAt,IsActive) VALUES('Mesero','Atiende mesas',GETDATE(),GETDATE(),1);

IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Nombre='Cliente') 
    INSERT INTO dbo.Roles(Nombre,Descripcion,CreatedAt,UpdatedAt,IsActive) VALUES('Cliente','Hace reservas',GETDATE(),GETDATE(),1);
");
        }
        catch (Exception extendedFixEx)
        {
            services.GetRequiredService<ILogger<Program>>()
                .LogError(extendedFixEx, "Error en auto-fix extendido de esquema");
        }
        // Seed EF6 domain data if empty
        try
 {
 await DataSeeder.SeedDataAsync(ef6ctx);
 }
 catch (Exception seedEx)
 {
 services.GetRequiredService<ILogger<Program>>()
 .LogError(seedEx, "Error ejecutando DataSeeder para EF6");
 }
 }
 catch (Exception ex)
 {
 services.GetRequiredService<ILogger<Program>>().LogError(ex, "Error inicializando datos");
 }
}

// ===============================================
// CONFIGURACIÓN DEL PIPELINE HTTP
// ===============================================

if (!app.Environment.IsDevelopment())
{
 app.UseExceptionHandler("/Home/Error");
 app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// ?? IMPORTANTE: El orden es crítico
app.UseAuthentication(); // Primero autenticación
app.UseAuthorization(); // Luego autorización

app.UseSession();

app.MapStaticAssets();
app.MapRazorPages(); // Para Identity pages

app.MapControllerRoute(
 name: "default",
 pattern: "{controller=Home}/{action=Index}/{id?}")
 .WithStaticAssets();

app.MapGet("/Identity/Account/Login", ctx => { ctx.Response.Redirect("/Account/Login"); return Task.CompletedTask; });
app.MapGet("/Identity/Account/Register", ctx => { ctx.Response.Redirect("/Account/Register"); return Task.CompletedTask; });
app.MapPost("/Identity/Account/Logout", async ctx => { ctx.Response.Redirect("/Account/Logout"); await Task.CompletedTask; });

// ===============================================
// INICIAR APLICACIÓN
// ===============================================

app.Run();

// ?? RECORDATORIO:
// El sistema usa:
// - Identity con EF Core (.NET9) para autenticación
// - Infrastructure con EF6 (.NET Framework4.7.2) para datos de negocio
// Las dependencias se registran temporalmente aquí hasta migrar a EF Core
