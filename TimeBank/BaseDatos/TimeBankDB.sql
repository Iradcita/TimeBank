/* =========================================================
   TimeBank | Banco de Tiempo Comunitario
   Script de creacion de la base de datos y datos de prueba
   Ejecutar completo en SQL Server Management Studio (F5)
   ========================================================= */

-- Necesario para el indice filtrado (SSMS ya los trae activos, sqlcmd no)
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

USE master;
GO

-- Si la base ya existe se elimina para empezar desde cero
IF DB_ID('TimeBankDB') IS NOT NULL
BEGIN
    ALTER DATABASE TimeBankDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE TimeBankDB;
END
GO

CREATE DATABASE TimeBankDB;
GO

USE TimeBankDB;
GO

/* ---------- Tablas ---------- */

-- Usuarios: el saldo se guarda en horas. Reservado = horas apartadas por intercambios aceptados
CREATE TABLE Usuarios (
    Id               INT IDENTITY PRIMARY KEY,
    Nombre           NVARCHAR(80)  NOT NULL,
    Correo           NVARCHAR(100) NOT NULL UNIQUE,
    Telefono         VARCHAR(8)    NULL,
    ClaveHash        VARCHAR(200)  NOT NULL,  -- nunca se guarda la contrasena en texto plano
    Rol              VARCHAR(15)   NOT NULL DEFAULT 'Usuario'
                     CHECK (Rol IN ('Administrador', 'Usuario')),
    Habilidades      NVARCHAR(150) NULL,
    Intereses        NVARCHAR(150) NULL,
    Disponibilidad   NVARCHAR(30)  NULL,
    Saldo            INT NOT NULL DEFAULT 0,
    Reservado        INT NOT NULL DEFAULT 0,
    IntentosFallidos INT NOT NULL DEFAULT 0,
    Bloqueado        BIT NOT NULL DEFAULT 0,
    FechaRegistro    DATETIME NOT NULL DEFAULT GETDATE(),
    -- Impide saldos negativos o reservas mayores al saldo
    CONSTRAINT CK_Usuarios_Saldo CHECK (Saldo >= 0 AND Reservado >= 0 AND Reservado <= Saldo)
);

CREATE TABLE Categorias (
    Id     INT IDENTITY PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE Servicios (
    Id             INT IDENTITY PRIMARY KEY,
    UsuarioId      INT NOT NULL REFERENCES Usuarios(Id),
    CategoriaId    INT NOT NULL REFERENCES Categorias(Id),
    Nombre         NVARCHAR(80)  NOT NULL,
    Descripcion    NVARCHAR(250) NULL,
    Horas          INT NOT NULL CHECK (Horas BETWEEN 1 AND 8),
    Modalidad      NVARCHAR(20)  NOT NULL CHECK (Modalidad IN (N'Presencial', N'Virtual')),
    Disponibilidad NVARCHAR(30)  NOT NULL,
    Activo         BIT NOT NULL DEFAULT 1
);

-- Flujo: Pendiente > Aceptada > Por confirmar > Completada (o Rechazada / Cancelada)
CREATE TABLE Solicitudes (
    Id                  INT IDENTITY PRIMARY KEY,
    ServicioId          INT NOT NULL REFERENCES Servicios(Id),
    SolicitanteId       INT NOT NULL REFERENCES Usuarios(Id),
    Horas               INT NOT NULL CHECK (Horas > 0),
    FechaPropuesta      DATE NOT NULL,
    Estado              VARCHAR(15) NOT NULL DEFAULT 'Pendiente'
                        CHECK (Estado IN ('Pendiente', 'Aceptada', 'Por confirmar',
                                          'Completada', 'Rechazada', 'Cancelada')),
    ConfirmaSolicitante BIT NOT NULL DEFAULT 0,
    ConfirmaProveedor   BIT NOT NULL DEFAULT 0,
    FechaCreacion       DATETIME NOT NULL DEFAULT GETDATE(),
    FechaCompletada     DATETIME NULL
);

-- Historial de la billetera: positivo = horas ganadas, negativo = horas usadas
CREATE TABLE Movimientos (
    Id          INT IDENTITY PRIMARY KEY,
    UsuarioId   INT NOT NULL REFERENCES Usuarios(Id),
    SolicitudId INT NULL REFERENCES Solicitudes(Id),
    Horas       INT NOT NULL,
    Concepto    NVARCHAR(120) NOT NULL,
    Fecha       DATETIME NOT NULL DEFAULT GETDATE()
);

-- Evita pagos duplicados: un solo movimiento por usuario en cada intercambio
CREATE UNIQUE INDEX UX_Movimientos_Solicitud
    ON Movimientos (SolicitudId, UsuarioId) WHERE SolicitudId IS NOT NULL;

-- Una sola valoracion por intercambio (UNIQUE en SolicitudId)
CREATE TABLE Valoraciones (
    Id          INT IDENTITY PRIMARY KEY,
    SolicitudId INT NOT NULL UNIQUE REFERENCES Solicitudes(Id),
    Puntaje     TINYINT NOT NULL CHECK (Puntaje BETWEEN 1 AND 5),
    Comentario  NVARCHAR(200) NULL,
    Fecha       DATETIME NOT NULL DEFAULT GETDATE()
);

-- Registro de operaciones importantes
CREATE TABLE Bitacora (
    Id        INT IDENTITY PRIMARY KEY,
    Fecha     DATETIME NOT NULL DEFAULT GETDATE(),
    Usuario   NVARCHAR(100) NOT NULL,
    Accion    NVARCHAR(60)  NOT NULL,
    Detalle   NVARCHAR(250) NULL,
    Resultado NVARCHAR(10)  NOT NULL CHECK (Resultado IN (N'Éxito', N'Fallo'))
);
GO

-- Reputacion de cada proveedor: promedio de las valoraciones de sus servicios
CREATE VIEW vw_Reputacion AS
SELECT se.UsuarioId,
       CAST(AVG(CAST(v.Puntaje AS DECIMAL(4, 2))) AS DECIMAL(3, 1)) AS Promedio,
       COUNT(*) AS Cantidad
FROM Valoraciones v
JOIN Solicitudes so ON so.Id = v.SolicitudId
JOIN Servicios se   ON se.Id = so.ServicioId
GROUP BY se.UsuarioId;
GO

/* ---------- Datos de prueba ----------
   Administrador: admin@timebank.com / Admin123*
   Usuarios:      maria@correo.com, carlos@correo.com, ana@correo.com,
                  sebastian@correo.com  (contrasena de todos: Clave123*)
   Los hashes son PBKDF2-SHA256 con sal aleatoria (formato sal:hash)   */

INSERT INTO Usuarios (Nombre, Correo, Telefono, ClaveHash, Rol, Habilidades, Intereses, Disponibilidad, Saldo, Reservado, FechaRegistro) VALUES
(N'Administrador TimeBank', N'admin@timebank.com', '22223333',
 'psj6Z1n7K1vNWjnApq3ROQ==:YSpF2QcVWBVO7sLznrzLqRAKcGQ7XFJA/Z/xZ3Jm1ek=', 'Administrador',
 NULL, NULL, NULL, 0, 0, '2026-07-01'),
(N'María Rodríguez', N'maria@correo.com', '88881111',
 'bD5Oh52ovff1jqIo1Cj1gQ==:SLfpOfXkkz18pR1j36fJhcHDgVg5Ol0R3YcemkzBYn0=', 'Usuario',
 N'Inglés, Redacción', N'Tecnología, Cocina', N'Fines de semana', 2, 0, '2026-07-02'),
(N'Carlos Jiménez', N'carlos@correo.com', '88882222',
 'AAtcp7S8Z0ocB0xpvLjy0Q==:4tLfLp9kDVK/ZMx9NJybS0ur1aM+OVnnzbBFLVNtTHM=', 'Usuario',
 N'Informática, Reparación de equipos', N'Inglés, Matemáticas', N'Tardes', 1, 0, '2026-07-02'),
(N'Ana Vargas', N'ana@correo.com', '88883333',
 'pcH1r1A9tMo+LQiql+3+lg==:AcquLZmVjta8JSMLUT3/i/is4VCz6kGmUYYa+be5cEw=', 'Usuario',
 N'Cocina, Yoga', N'Programación, Inglés', N'Fines de semana', 4, 0, '2026-07-03'),
(N'Sebastián Mora', N'sebastian@correo.com', '88884444',
 'CQJoxDQP8s9uOatO46Vxaw==:wdddgeh8IX2FGEBCIPKwLTVjTjfkMoIKtv8ZAXW1caM=', 'Usuario',
 N'Programación, Matemáticas', N'Cocina, Tecnología', N'Noches', 5, 1, '2026-07-04');

INSERT INTO Categorias (Nombre) VALUES
(N'Educación'), (N'Tecnología'), (N'Hogar'), (N'Salud y bienestar'), (N'Otros');

-- Categorias: 1 Educacion, 2 Tecnologia, 3 Hogar, 4 Salud y bienestar, 5 Otros
INSERT INTO Servicios (UsuarioId, CategoriaId, Nombre, Descripcion, Horas, Modalidad, Disponibilidad) VALUES
(3, 2, N'Soporte informático',        N'Instalación de programas, limpieza y configuración de equipos.', 1, N'Presencial', N'Tardes'),
(2, 1, N'Clases de inglés',           N'Conversación y gramática para nivel básico e intermedio.',       2, N'Virtual',    N'Fines de semana'),
(4, 3, N'Clases de cocina',           N'Recetas caseras y repostería sencilla.',                         2, N'Presencial', N'Fines de semana'),
(5, 2, N'Clases de programación',     N'Introducción a C# y lógica de programación.',                    3, N'Virtual',    N'Noches'),
(5, 1, N'Tutoría de matemáticas',     N'Álgebra y aritmética para colegio.',                             1, N'Virtual',    N'Noches'),
(3, 2, N'Reparación de computadoras', N'Diagnóstico y cambio de piezas básicas.',                        2, N'Presencial', N'Tardes'),
(4, 4, N'Yoga para principiantes',    N'Rutinas de estiramiento y respiración.',                         1, N'Presencial', N'Fines de semana');

-- Intercambios: 1 a 6 completados, 7 pendiente y 8 aceptado (con 1 h reservada a Sebastian)
INSERT INTO Solicitudes (ServicioId, SolicitanteId, Horas, FechaPropuesta, Estado, ConfirmaSolicitante, ConfirmaProveedor, FechaCreacion, FechaCompletada) VALUES
(1, 2, 1, '2026-07-15', 'Completada', 1, 1, '2026-07-10', '2026-07-15'),
(2, 3, 2, '2026-08-20', 'Completada', 1, 1, '2026-08-14', '2026-08-20'),
(4, 4, 3, '2026-09-10', 'Completada', 1, 1, '2026-09-03', '2026-09-10'),
(3, 5, 2, '2026-10-05', 'Completada', 1, 1, '2026-09-28', '2026-10-05'),
(5, 3, 1, '2026-11-12', 'Completada', 1, 1, '2026-11-06', '2026-11-12'),
(3, 2, 2, '2026-11-25', 'Completada', 1, 1, '2026-11-20', '2026-11-25'),
(2, 4, 2, '2026-12-19', 'Pendiente',  0, 0, '2026-12-08', NULL),
(1, 5, 1, '2026-12-17', 'Aceptada',   0, 0, '2026-12-07', NULL);

-- Billetera: bonificacion de bienvenida (3 h) y transferencias de los intercambios completados
INSERT INTO Movimientos (UsuarioId, SolicitudId, Horas, Concepto, Fecha) VALUES
(2, NULL,  3, N'Bonificación de bienvenida', '2026-07-02'),
(3, NULL,  3, N'Bonificación de bienvenida', '2026-07-02'),
(4, NULL,  3, N'Bonificación de bienvenida', '2026-07-03'),
(5, NULL,  3, N'Bonificación de bienvenida', '2026-07-04'),
(2, 1, -1, N'Servicio recibido: Soporte informático',    '2026-07-15'),
(3, 1,  1, N'Servicio brindado: Soporte informático',    '2026-07-15'),
(3, 2, -2, N'Servicio recibido: Clases de inglés',       '2026-08-20'),
(2, 2,  2, N'Servicio brindado: Clases de inglés',       '2026-08-20'),
(4, 3, -3, N'Servicio recibido: Clases de programación', '2026-09-10'),
(5, 3,  3, N'Servicio brindado: Clases de programación', '2026-09-10'),
(5, 4, -2, N'Servicio recibido: Clases de cocina',       '2026-10-05'),
(4, 4,  2, N'Servicio brindado: Clases de cocina',       '2026-10-05'),
(3, 5, -1, N'Servicio recibido: Tutoría de matemáticas', '2026-11-12'),
(5, 5,  1, N'Servicio brindado: Tutoría de matemáticas', '2026-11-12'),
(2, 6, -2, N'Servicio recibido: Clases de cocina',       '2026-11-25'),
(4, 6,  2, N'Servicio brindado: Clases de cocina',       '2026-11-25');

-- El intercambio 6 queda sin valorar para poder probar la pantalla de valoraciones con Maria
INSERT INTO Valoraciones (SolicitudId, Puntaje, Comentario, Fecha) VALUES
(1, 5, N'Resolvió el problema de mi computadora muy rápido.', '2026-07-16'),
(2, 5, N'Mucha paciencia y buena pronunciación.',             '2026-08-21'),
(3, 4, N'Buena explicación, aunque un poco rápido.',          '2026-09-11'),
(4, 5, N'Recetas deliciosas y fáciles de seguir.',            '2026-10-06'),
(5, 5, N'Me ayudó a entender álgebra.',                       '2026-11-13');

INSERT INTO Bitacora (Usuario, Accion, Detalle, Resultado) VALUES
(N'Sistema', N'Instalación', N'Base de datos creada con datos de prueba', N'Éxito');
GO
