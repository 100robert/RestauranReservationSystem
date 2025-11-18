-- ========================================
-- Script para crear tablas del dominio
-- Restaurant Reservation System
-- ========================================

USE [RestaurantReservationDB]
GO

PRINT '========================================';
PRINT 'Creando tablas del dominio...';
PRINT '========================================';
PRINT '';

-- ========================================
-- Tabla: Clientes
-- ========================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Clientes]') AND type in (N'U'))
BEGIN
    PRINT 'Creando tabla Clientes...';
    
    CREATE TABLE [dbo].[Clientes](
  [Id] [int] IDENTITY(1,1) NOT NULL,
        [Nombre] [nvarchar](100) NOT NULL,
   [Email] [nvarchar](100) NOT NULL,
        [Telefono] [nvarchar](20) NOT NULL,
    [Observaciones] [nvarchar](500) NULL,
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT (GETDATE()),
        [UpdatedAt] [datetime2](7) NOT NULL DEFAULT (GETDATE()),
        [IsActive] [bit] NOT NULL DEFAULT (1),
   CONSTRAINT [PK_Clientes] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
    
    CREATE UNIQUE INDEX [IX_Clientes_Email] ON [dbo].[Clientes] ([Email]);
 CREATE INDEX [IX_Clientes_Telefono] ON [dbo].[Clientes] ([Telefono]);
    
    PRINT '? Tabla Clientes creada';
END
ELSE
    PRINT '- Tabla Clientes ya existe';

PRINT '';

-- ========================================
-- Tabla: Mesas
-- ========================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Mesas]') AND type in (N'U'))
BEGIN
    PRINT 'Creando tabla Mesas...';
    
    CREATE TABLE [dbo].[Mesas](
        [Id] [int] IDENTITY(1,1) NOT NULL,
  [Numero] [int] NOT NULL,
[Capacidad] [int] NOT NULL,
        [Zona] [nvarchar](50) NOT NULL,
    [Estado] [nvarchar](50) NOT NULL DEFAULT ('Disponible'),
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT (GETDATE()),
        [UpdatedAt] [datetime2](7) NOT NULL DEFAULT (GETDATE()),
     [IsActive] [bit] NOT NULL DEFAULT (1),
   CONSTRAINT [PK_Mesas] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
    
  CREATE UNIQUE INDEX [IX_Mesas_Numero] ON [dbo].[Mesas] ([Numero]);
    CREATE INDEX [IX_Mesas_Estado] ON [dbo].[Mesas] ([Estado]);
    
    PRINT '? Tabla Mesas creada';
END
ELSE
    PRINT '- Tabla Mesas ya existe';

PRINT '';

-- ========================================
-- Tabla: Reservas
-- ========================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Reservas]') AND type in (N'U'))
BEGIN
    PRINT 'Creando tabla Reservas...';
    
    CREATE TABLE [dbo].[Reservas](
        [Id] [int] IDENTITY(1,1) NOT NULL,
 [ClienteId] [int] NOT NULL,
        [MesaId] [int] NOT NULL,
        [FechaReserva] [date] NOT NULL,
        [HoraReserva] [time](7) NOT NULL,
        [NumeroPersonas] [int] NOT NULL,
    [Estado] [nvarchar](50) NOT NULL DEFAULT ('Confirmada'),
        [Observaciones] [nvarchar](500) NULL,
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT (GETDATE()),
        [UpdatedAt] [datetime2](7) NOT NULL DEFAULT (GETDATE()),
        [IsActive] [bit] NOT NULL DEFAULT (1),
        CONSTRAINT [PK_Reservas] PRIMARY KEY CLUSTERED ([Id] ASC),
     CONSTRAINT [FK_Reservas_Clientes] FOREIGN KEY ([ClienteId]) REFERENCES [dbo].[Clientes]([Id]),
      CONSTRAINT [FK_Reservas_Mesas] FOREIGN KEY ([MesaId]) REFERENCES [dbo].[Mesas]([Id])
    );
    
    CREATE INDEX [IX_Reservas_ClienteId] ON [dbo].[Reservas] ([ClienteId]);
 CREATE INDEX [IX_Reservas_MesaId] ON [dbo].[Reservas] ([MesaId]);
  CREATE INDEX [IX_Reservas_FechaReserva] ON [dbo].[Reservas] ([FechaReserva]);
    CREATE INDEX [IX_Reservas_Estado] ON [dbo].[Reservas] ([Estado]);
    
    PRINT '? Tabla Reservas creada';
END
ELSE
    PRINT '- Tabla Reservas ya existe';

PRINT '';

-- ========================================
-- Tabla: Horarios
-- ========================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Horarios]') AND type in (N'U'))
BEGIN
    PRINT 'Creando tabla Horarios...';
    
    CREATE TABLE [dbo].[Horarios](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [Dia] [nvarchar](20) NOT NULL,
        [HoraApertura] [time](7) NOT NULL,
        [HoraCierre] [time](7) NOT NULL,
        [CapacidadMaxima] [int] NOT NULL,
        [Activo] [bit] NOT NULL DEFAULT (1),
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT (GETDATE()),
        [UpdatedAt] [datetime2](7) NOT NULL DEFAULT (GETDATE()),
        [IsActive] [bit] NOT NULL DEFAULT (1),
        CONSTRAINT [PK_Horarios] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
    
    CREATE INDEX [IX_Horarios_Dia] ON [dbo].[Horarios] ([Dia]);
    
    PRINT '? Tabla Horarios creada';
END
ELSE
    PRINT '- Tabla Horarios ya existe';

PRINT '';

-- ========================================
-- Tabla: Usuarios
-- ========================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Usuarios]') AND type in (N'U'))
BEGIN
    PRINT 'Creando tabla Usuarios...';
    
    CREATE TABLE [dbo].[Usuarios](
   [Id] [int] IDENTITY(1,1) NOT NULL,
        [NombreUsuario] [nvarchar](50) NOT NULL,
 [Email] [nvarchar](100) NOT NULL,
  [PasswordHash] [nvarchar](255) NOT NULL,
        [RolId] [int] NOT NULL,
    [Activo] [bit] NOT NULL DEFAULT (1),
 [CreatedAt] [datetime2](7) NOT NULL DEFAULT (GETDATE()),
        [UpdatedAt] [datetime2](7) NOT NULL DEFAULT (GETDATE()),
        [IsActive] [bit] NOT NULL DEFAULT (1),
        CONSTRAINT [PK_Usuarios] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
    
    CREATE UNIQUE INDEX [IX_Usuarios_NombreUsuario] ON [dbo].[Usuarios] ([NombreUsuario]);
    CREATE UNIQUE INDEX [IX_Usuarios_Email] ON [dbo].[Usuarios] ([Email]);
    
    PRINT '? Tabla Usuarios creada';
END
ELSE
    PRINT '- Tabla Usuarios ya existe';

PRINT '';

-- ========================================
-- Tabla: Roles
-- ========================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Roles]') AND type in (N'U'))
BEGIN
    PRINT 'Creando tabla Roles...';
    
    CREATE TABLE [dbo].[Roles](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [Nombre] [nvarchar](50) NOT NULL,
        [Descripcion] [nvarchar](200) NULL,
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT (GETDATE()),
        [UpdatedAt] [datetime2](7) NOT NULL DEFAULT (GETDATE()),
     [IsActive] [bit] NOT NULL DEFAULT (1),
      CONSTRAINT [PK_Roles] PRIMARY KEY CLUSTERED ([Id] ASC)
  );
    
    CREATE UNIQUE INDEX [IX_Roles_Nombre] ON [dbo].[Roles] ([Nombre]);
    
    PRINT '? Tabla Roles creada';
  
    -- Agregar Foreign Key
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE object_id = OBJECT_ID(N'[dbo].[FK_Usuarios_Roles]'))
    BEGIN
        ALTER TABLE [dbo].[Usuarios]
        ADD CONSTRAINT [FK_Usuarios_Roles] FOREIGN KEY ([RolId]) REFERENCES [dbo].[Roles]([Id]);
PRINT '? Foreign Key FK_Usuarios_Roles creada';
    END
END
ELSE
    PRINT '- Tabla Roles ya existe';

PRINT '';

-- ========================================
-- Insertar datos iniciales
-- ========================================
PRINT 'Insertando datos iniciales...';
PRINT '';

-- Roles
IF NOT EXISTS (SELECT * FROM [dbo].[Roles])
BEGIN
    INSERT INTO [dbo].[Roles] ([Nombre], [Descripcion]) VALUES
        ('Administrador', 'Acceso total al sistema'),
        ('Gerente', 'Gestión de reservas y personal'),
        ('Recepcionista', 'Gestión de reservas y clientes');
    
    PRINT '? Roles insertados';
END
ELSE
    PRINT '- Roles ya existen';

-- Mesas de ejemplo
IF NOT EXISTS (SELECT * FROM [dbo].[Mesas])
BEGIN
    INSERT INTO [dbo].[Mesas] ([Numero], [Capacidad], [Zona], [Estado]) VALUES
      (1, 2, 'Interior', 'Disponible'),
 (2, 2, 'Interior', 'Disponible'),
    (3, 4, 'Interior', 'Disponible'),
        (4, 4, 'Terraza', 'Disponible'),
        (5, 6, 'Terraza', 'Disponible'),
  (6, 8, 'VIP', 'Disponible'),
   (7, 4, 'Ventana', 'Disponible'),
   (8, 2, 'Ventana', 'Disponible');
    
    PRINT '? Mesas de ejemplo insertadas';
END
ELSE
    PRINT '- Mesas ya existen';

-- Horarios de operación
IF NOT EXISTS (SELECT * FROM [dbo].[Horarios])
BEGIN
    INSERT INTO [dbo].[Horarios] ([Dia], [HoraApertura], [HoraCierre], [CapacidadMaxima], [Activo]) VALUES
   ('Lunes', '12:00:00', '23:00:00', 50, 1),
     ('Martes', '12:00:00', '23:00:00', 50, 1),
        ('Miercoles', '12:00:00', '23:00:00', 50, 1),
        ('Jueves', '12:00:00', '23:00:00', 50, 1),
        ('Viernes', '12:00:00', '00:00:00', 60, 1),
('Sabado', '12:00:00', '00:00:00', 60, 1),
        ('Domingo', '12:00:00', '22:00:00', 40, 1);
    
    PRINT '? Horarios de operación insertados';
END
ELSE
    PRINT '- Horarios ya existen';

PRINT '';
PRINT '========================================';
PRINT '? Script completado exitosamente';
PRINT '========================================';
PRINT '';
PRINT 'Tablas creadas:';
PRINT '  - Clientes';
PRINT '  - Mesas (8 mesas de ejemplo)';
PRINT '  - Reservas';
PRINT '  - Horarios (horarios de lunes a domingo)';
PRINT '  - Usuarios';
PRINT '  - Roles (3 roles)';
PRINT '';
PRINT 'La base de datos está lista para usar.';
PRINT '';

GO
