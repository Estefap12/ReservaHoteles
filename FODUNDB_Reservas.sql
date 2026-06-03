USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'FODUN_Reservas')
    DROP DATABASE FODUN_Reservas;
GO

CREATE DATABASE FODUN_Reservas;
GO

USE FODUN_Reservas;
GO


-- Tablas


CREATE TABLE TipoSede (
    TipoSedeId   INT IDENTITY(1,1) PRIMARY KEY,
    Nombre       NVARCHAR(50)  NOT NULL,
    Descripcion  NVARCHAR(200) NULL
);
GO

CREATE TABLE Sedes (
    SedeId          INT IDENTITY(1,1) PRIMARY KEY,
    TipoSedeId      INT           NOT NULL REFERENCES TipoSede(TipoSedeId),
    Nombre          NVARCHAR(100) NOT NULL,
    Descripcion     NVARCHAR(MAX) NULL,
    Ubicacion       NVARCHAR(100) NULL,
    CapacidadTotal  INT           NOT NULL DEFAULT 0,
    ImagenUrl       NVARCHAR(300) NULL,
    Activo          BIT           NOT NULL DEFAULT 1
);
GO

CREATE TABLE Alojamientos (
    AlojamientoId   INT IDENTITY(1,1) PRIMARY KEY,
    SedeId          INT           NOT NULL REFERENCES Sedes(SedeId),
    Numero          NVARCHAR(20)  NOT NULL,
    Descripcion     NVARCHAR(MAX) NULL,
    Capacidad       INT           NOT NULL,
    TieneCocineta   BIT           NOT NULL DEFAULT 0,
    TieneBano       BIT           NOT NULL DEFAULT 1,
    TieneTelevision BIT           NOT NULL DEFAULT 0,
    TieneNevera     BIT           NOT NULL DEFAULT 0,
    TieneTerrazaa   BIT           NOT NULL DEFAULT 0,
    EsNuevo         BIT           NOT NULL DEFAULT 0,
    Activo          BIT           NOT NULL DEFAULT 1
);
GO

CREATE TABLE TipoTemporada (
    TipoTemporadaId  INT IDENTITY(1,1) PRIMARY KEY,
    Nombre           NVARCHAR(50)  NOT NULL,
    Descripcion      NVARCHAR(200) NULL
);
GO

CREATE TABLE Temporadas (
    TemporadaId      INT IDENTITY(1,1) PRIMARY KEY,
    TipoTemporadaId  INT  NOT NULL REFERENCES TipoTemporada(TipoTemporadaId),
    FechaInicio      DATE NOT NULL,
    FechaFin         DATE NOT NULL,
    Descripcion      NVARCHAR(200) NULL,
    CONSTRAINT CK_Temporadas_Fechas CHECK (FechaFin >= FechaInicio)
);
GO

CREATE TABLE Tarifas (
    TarifaId                    INT IDENTITY(1,1) PRIMARY KEY,
    SedeId                      INT           NOT NULL REFERENCES Sedes(SedeId),
    TipoTemporadaId             INT           NOT NULL REFERENCES TipoTemporada(TipoTemporadaId),
    NumHabitaciones             INT           NOT NULL DEFAULT 1,
    PersonasMin                 INT           NOT NULL DEFAULT 1,
    PersonasMax                 INT           NOT NULL DEFAULT 4,
    ValorNoche                  DECIMAL(12,2) NOT NULL,
    ValorPersonaAdicional       DECIMAL(12,2) NOT NULL DEFAULT 0,
    EsTarifaEspecialLunesJueves BIT           NOT NULL DEFAULT 0,
    Descripcion                 NVARCHAR(200) NULL
);
GO

CREATE TABLE TarifasApartamento (
    TarifaAptId       INT IDENTITY(1,1) PRIMARY KEY,
    SedeId            INT           NOT NULL REFERENCES Sedes(SedeId),
    AlojamientoId     INT           NULL     REFERENCES Alojamientos(AlojamientoId),
    TipoTemporadaId   INT           NOT NULL REFERENCES TipoTemporada(TipoTemporadaId),
    PersonasMin       INT           NOT NULL DEFAULT 1,
    PersonasMax       INT           NOT NULL DEFAULT 8,
    ValorNoche        DECIMAL(12,2) NOT NULL,
    IncluyeLavanderia BIT           NOT NULL DEFAULT 0,
    ValorLavanderia   DECIMAL(12,2) NOT NULL DEFAULT 0
);
GO


-- Tabla de usuario

CREATE TABLE Usuarios (
    UsuarioId           INT IDENTITY(1,1) PRIMARY KEY,
    NroDocumento        NVARCHAR(20)  NOT NULL UNIQUE,
    NombreCompleto      NVARCHAR(150) NOT NULL,
    FechaNacimiento     DATE          NOT NULL,
    Celular             NVARCHAR(20)  NULL,
    DireccionEmail      NVARCHAR(150) NOT NULL UNIQUE,
    Departamento        NVARCHAR(80)  NULL,
    Municipio           NVARCHAR(80)  NULL,
    Barrio              NVARCHAR(100) NULL,
    DireccionResidencia NVARCHAR(200) NULL,
    TelefonoResidencia  NVARCHAR(20)  NULL,
    Clave               NVARCHAR(256) NOT NULL,
    PreguntaSecreta     NVARCHAR(200) NULL,
    RespuestaSecreta    NVARCHAR(256) NULL,
    AutorizaCorreo      BIT           NOT NULL DEFAULT 1,
    AutorizaCelular     BIT           NOT NULL DEFAULT 1,
    FechaRegistro       DATETIME      NOT NULL DEFAULT GETDATE(),
    Activo              BIT           NOT NULL DEFAULT 1,
    TokenRecuperacion   NVARCHAR(500) NULL,
    TokenExpiracion     DATETIME      NULL
);
GO


-- Reserva


CREATE TABLE EstadoReserva (
    EstadoReservaId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre          NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE Reservas (
    ReservaId           INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioId           INT           NOT NULL REFERENCES Usuarios(UsuarioId),
    SedeId              INT           NOT NULL REFERENCES Sedes(SedeId),
    EstadoReservaId     INT           NOT NULL REFERENCES EstadoReserva(EstadoReservaId),
    FechaReserva        DATETIME      NOT NULL DEFAULT GETDATE(),
    FechaLlegada        DATE          NOT NULL,
    FechaSalida         DATE          NOT NULL,
    NumPersonas         INT           NOT NULL,
    NumHabitaciones     INT           NOT NULL DEFAULT 1,
    SolicitudLavanderia BIT           NOT NULL DEFAULT 0,
    DiasOrdinarios      INT           NOT NULL DEFAULT 0,
    DiasEspeciales      INT           NOT NULL DEFAULT 0,
    ValorHabitaciones   DECIMAL(12,2) NOT NULL DEFAULT 0,
    ValorLavanderia     DECIMAL(12,2) NOT NULL DEFAULT 0,
    ValorTotal          DECIMAL(12,2) NOT NULL DEFAULT 0,
    Observaciones       NVARCHAR(500) NULL,
    CONSTRAINT CK_Reservas_Fechas CHECK (FechaSalida > FechaLlegada)
);
GO

CREATE TABLE DetalleReserva (
    DetalleReservaId INT IDENTITY(1,1) PRIMARY KEY,
    ReservaId        INT           NOT NULL REFERENCES Reservas(ReservaId),
    AlojamientoId    INT           NOT NULL REFERENCES Alojamientos(AlojamientoId),
    FechaLlegada     DATE          NOT NULL,
    FechaSalida      DATE          NOT NULL,
    ValorNoche       DECIMAL(12,2) NOT NULL,
    NumNoches        INT           NOT NULL,
    SubTotal         DECIMAL(12,2) NOT NULL
);
GO

CREATE TABLE PagosReserva (
    PagoId      INT IDENTITY(1,1) PRIMARY KEY,
    ReservaId   INT           NOT NULL REFERENCES Reservas(ReservaId),
    FechaPago   DATETIME      NOT NULL DEFAULT GETDATE(),
    Valor       DECIMAL(12,2) NOT NULL,
    MetodoPago  NVARCHAR(50)  NULL,
    Referencia  NVARCHAR(100) NULL,
    Estado      NVARCHAR(50)  NOT NULL DEFAULT 'Pendiente',
    Comprobante NVARCHAR(500) NULL
);
GO


-- Indices


CREATE INDEX IX_Alojamientos_SedeId   ON Alojamientos(SedeId);
CREATE INDEX IX_Reservas_UsuarioId    ON Reservas(UsuarioId);
CREATE INDEX IX_Reservas_SedeId       ON Reservas(SedeId);
CREATE INDEX IX_Reservas_Fechas       ON Reservas(FechaLlegada, FechaSalida);
CREATE INDEX IX_DetalleReserva_AlojId ON DetalleReserva(AlojamientoId);
CREATE INDEX IX_Temporadas_Fechas     ON Temporadas(FechaInicio, FechaFin);
GO


-- Dayos catalogo

INSERT INTO TipoSede (Nombre, Descripcion) VALUES
('Sede Recreativa', 'Sedes con habitaciones y zonas comunes'),
('Apartamento',     'Apartamentos en edificios residenciales');

INSERT INTO TipoTemporada (Nombre, Descripcion) VALUES
('Ordinaria', 'Viernes, sábados, domingos y festivos'),
('Especial',  'Lunes a jueves excepto festivos y semana escolar'),
('Alta',      'Semana Santa, vacaciones escolares, fin de año');

INSERT INTO EstadoReserva (Nombre) VALUES
('Pendiente'), ('Confirmada'), ('Cancelada'), ('Pagada');
GO


-- Sedes


INSERT INTO Sedes (TipoSedeId, Nombre, Descripcion, Ubicacion, CapacidadTotal) VALUES
(1, 'Sede Recreativa Villeta',
 'Barrio San Jorge, a poca distancia de la plaza central. Provincia del Gualivá, Cundinamarca. 90 km de Bogotá. Piscina, jacuzzi, sauna, zonas verdes.',
 'Villeta, Cundinamarca', 32),
(1, 'Sede Recreativa El Placer',
 'Vereda El Placer, municipio de Fusagasugá, a 10 minutos del casco urbano. Capacidad total 34 personas.',
 'Fusagasugá, Cundinamarca', 34),
(1, 'Sede Gonzalo Morante',
 'Sede recreativa en Chinchiná. Capacidad total 30 personas.',
 'Chinchiná, Caldas', 30),
(1, 'Sede Tablones',
 'Sede recreativa en Palmira. Capacidad total 24 personas.',
 'Palmira, Valle del Cauca', 24),
(1, 'Sede Manguruma',
 'Sede recreativa en Santa Fe de Antioquia. Capacidad total 46 personas.',
 'Santa Fe de Antioquia, Antioquia', 46),
(1, 'Sede Federman',
 'Bogotá. Zona húmeda, gimnasio, salas de música, cafetería. 4 habitaciones para alojamiento.',
 'Bogotá D.C.', 32),
(2, 'Edificio Suramericana',
 'Calle 49 B N° 64B-15, Apto 1204. Cerca campus Universidad Nacional.',
 'Medellín, Antioquia', 10),
(2, 'Edificio Reina 1',
 'Carrera 3 N° 7-85, El Rodadero. A tres cuadras de la playa.',
 'Santa Marta, Magdalena', 22);
GO


-- Alojamientos - Villeta


INSERT INTO Alojamientos (SedeId, Numero, Descripcion, Capacidad, TieneBano, TieneTelevision, TieneNevera, TieneTerrazaa)
SELECT s.SedeId, CAST(n AS NVARCHAR(5)),
       'Cama doble, camarote, baño, nevera, televisor y terraza cubierta.',
       4, 1, 1, 1, 1
FROM Sedes s
CROSS JOIN (VALUES(1),(2),(3),(4),(5),(6),(7),(8)) nums(n)
WHERE s.Nombre = 'Sede Recreativa Villeta';
GO


-- Alojamientos - EL PLACER


DECLARE @ElPlacer INT = (SELECT SedeId FROM Sedes WHERE Nombre = 'Sede Recreativa El Placer');

INSERT INTO Alojamientos (SedeId, Numero, Descripcion, Capacidad, TieneBano, TieneTelevision) VALUES
(@ElPlacer,'1','2 hab, baño y TV. Una con cama doble+sencilla, otra sencilla.',4,1,1),
(@ElPlacer,'2','2 hab, baño y TV. Una con cama doble, otra con 4 camas sencillas.',6,1,1),
(@ElPlacer,'3','1 hab con cama doble y 2 sencillas, baño y TV.',4,1,1),
(@ElPlacer,'4','2 hab, baño y TV. Una con cama doble+sencilla, otra sencilla.',4,1,1),
(@ElPlacer,'5','Cabaña: sofá-cama, TV, baño, cama doble+sencilla, cocineta, nevera, terraza.',4,1,1),
(@ElPlacer,'6','Cabaña: sofá-cama, TV, baño, cama doble+sencilla, cocineta, nevera, terraza.',4,1,1),
(@ElPlacer,'7','Cabaña: sofá-cama, TV, baño, cama doble+sencilla, cocineta, nevera, terraza.',4,1,1),
(@ElPlacer,'8','Cabaña: sofá-cama, TV, baño, cama doble+sencilla, cocineta, nevera, terraza.',4,1,1);
GO


-- Alojamientos - CHINCHINÁ


DECLARE @Chin INT = (SELECT SedeId FROM Sedes WHERE Nombre = 'Sede Gonzalo Morante');

INSERT INTO Alojamientos (SedeId, Numero, Descripcion, Capacidad, TieneBano, TieneTelevision, TieneCocineta) VALUES
(@Chin,'1','Cocineta, baño, TV. Hab1: 2 sencillas+2 adicionales. Hab2: doble+sencilla.',6,1,1,1),
(@Chin,'2','Cocineta, baño, TV. Hab1: doble+auxiliar. Hab2: 2 sencillas+2 auxiliares.',6,1,1,1),
(@Chin,'3','Tipo A: cocineta, 2 baños, sala, TV. Hab1: doble. Hab2: 2 sencillas+2 auxiliares.',6,1,1,1),
(@Chin,'4','Cocineta, baño, TV. 1 hab con doble y sencilla.',3,1,1,1),
(@Chin,'5','Tipo B: cocineta, baño, sofá, TV. 1 hab con doble y sencilla.',3,1,1,1),
(@Chin,'6','Tipo B: cocineta, baño, sofá, TV. 1 hab con doble y sencilla.',3,1,1,1);
GO

-- Alojamientos - PALMIRA


DECLARE @Palm INT = (SELECT SedeId FROM Sedes WHERE Nombre = 'Sede Tablones');

INSERT INTO Alojamientos (SedeId, Numero, Descripcion, Capacidad, TieneBano, TieneTelevision, TieneCocineta, TieneNevera) VALUES
(@Palm,'1','1 hab: doble+camarote. TV, baño, cocineta con nevera.',4,1,1,1,1),
(@Palm,'2','1 hab: doble+camarote. TV, baño, cocineta con nevera.',4,1,1,1,1),
(@Palm,'3','2 hab: Hab1 doble+camarote, Hab2 dos camarotes. Sala TV, baño, cocineta.',8,1,1,1,0),
(@Palm,'4','2 hab: Hab1 doble+camarote, Hab2 dos camarotes. Sala TV, baño, cocineta.',8,1,1,1,0);
GO


-- Alojamientos - MANGURUMA


DECLARE @Mang INT = (SELECT SedeId FROM Sedes WHERE Nombre = 'Sede Manguruma');

INSERT INTO Alojamientos (SedeId, Numero, Descripcion, Capacidad, TieneBano, TieneTelevision, TieneTerrazaa) VALUES
(@Mang,'1','Cama doble y camarote, baño, terraza, TV.',4,1,1,1),
(@Mang,'2','Doble, camarote y sofá-cama, baño, terraza, TV.',5,1,1,1),
(@Mang,'3','Doble, camarote y sofá-cama, baño, terraza, TV.',5,1,1,1);

DECLARE @i INT = 4;
WHILE @i <= 11
BEGIN
    INSERT INTO Alojamientos (SedeId, Numero, Descripcion, Capacidad, TieneBano, TieneTelevision, TieneCocineta, TieneNevera, TieneTerrazaa, EsNuevo)
    VALUES (@Mang, CAST(@i AS NVARCHAR(5)),
            'Bloque nuevo: 2 camas gemelas y camarote, baño, terraza-comedor, cocina, nevera, TV.',
            4, 1, 1, 1, 1, 1, 1);
    SET @i = @i + 1;
END;
GO


-- Alojamientos - MEDELLÍN


DECLARE @Med INT = (SELECT SedeId FROM Sedes WHERE Nombre = 'Edificio Suramericana');

INSERT INTO Alojamientos (SedeId, Numero, Descripcion, Capacidad, TieneBano) VALUES
(@Med,'Hab 1','2 camas sencillas y baño privado.',2,1),
(@Med,'Hab 2','2 camas sencillas.',2,0),
(@Med,'Hab 3','2 camas sencillas.',2,0),
(@Med,'Hab 4','2 camas sencillas.',2,0),
(@Med,'Hab 5','1 cama sencilla y baño privado.',1,1);
GO


-- Alojamientos - SANTA MARTA


DECLARE @SM INT = (SELECT SedeId FROM Sedes WHERE Nombre = 'Edificio Reina 1');

INSERT INTO Alojamientos (SedeId, Numero, Descripcion, Capacidad, TieneBano, TieneCocineta) VALUES
(@SM,'Apt 202','Sala comedor, cocina, 2 baños, 3 habitaciones, parqueo. Máx 8 personas.',8,1,1),
(@SM,'Apt 301','Sala comedor, cocina, 1 baño, 2 habitaciones, parqueo. Máx 6 personas.',6,1,1),
(@SM,'Apt 401','Sala comedor, cocina, 1 baño, 2 habitaciones, parqueo. Máx 6 personas.',6,1,1);
GO


-- Temporada 2026

INSERT INTO Temporadas (TipoTemporadaId, FechaInicio, FechaFin, Descripcion) VALUES
(3,'2026-01-01','2026-01-10','Año Nuevo 2026'),
(3,'2026-03-28','2026-04-06','Semana Santa 2026'),
(3,'2026-06-15','2026-07-31','Vacaciones mitad de año 2026'),
(3,'2026-12-15','2026-12-31','Vacaciones fin de año 2026'),
(2,'2026-01-01','2026-12-31','Tarifa especial L-J todo el año'),
(1,'2026-01-01','2026-12-31','Tarifa ordinaria general');
GO

-- Tarifas - SEDES RECREATIVAS


INSERT INTO Tarifas (SedeId, TipoTemporadaId, NumHabitaciones, PersonasMin, PersonasMax, ValorNoche, ValorPersonaAdicional, Descripcion)
SELECT SedeId, 1, 1, 1, 4, 70000, 16000, '1 habitación - tarifa ordinaria'
FROM Sedes WHERE TipoSedeId = 1 AND Nombre != 'Sede Federman';

INSERT INTO Tarifas (SedeId, TipoTemporadaId, NumHabitaciones, PersonasMin, PersonasMax, ValorNoche, ValorPersonaAdicional, Descripcion)
SELECT SedeId, 1, 2, 1, 4, 90000, 16000, '2 habitaciones - tarifa ordinaria'
FROM Sedes WHERE TipoSedeId = 1 AND Nombre != 'Sede Federman';

INSERT INTO Tarifas (SedeId, TipoTemporadaId, NumHabitaciones, PersonasMin, PersonasMax, ValorNoche, ValorPersonaAdicional, EsTarifaEspecialLunesJueves, Descripcion)
SELECT SedeId, 2, 1, 1, 4, 27000, 11000, 1, '1 habitación - tarifa especial L-J'
FROM Sedes WHERE TipoSedeId = 1 AND Nombre != 'Sede Federman';

INSERT INTO Tarifas (SedeId, TipoTemporadaId, NumHabitaciones, PersonasMin, PersonasMax, ValorNoche, ValorPersonaAdicional, EsTarifaEspecialLunesJueves, Descripcion)
SELECT SedeId, 2, 2, 1, 4, 37000, 11000, 1, '2 habitaciones - tarifa especial L-J'
FROM Sedes WHERE TipoSedeId = 1 AND Nombre != 'Sede Federman';
GO


-- Tarifas - APARTAMENTOS


INSERT INTO TarifasApartamento (SedeId, TipoTemporadaId, PersonasMin, PersonasMax, ValorNoche)
SELECT SedeId, 1, 1, 1, 63000 FROM Sedes WHERE Nombre = 'Edificio Suramericana';

INSERT INTO TarifasApartamento (SedeId, TipoTemporadaId, PersonasMin, PersonasMax, ValorNoche)
SELECT SedeId, 1, 2, 2, 75000 FROM Sedes WHERE Nombre = 'Edificio Suramericana';

INSERT INTO TarifasApartamento (SedeId, AlojamientoId, TipoTemporadaId, PersonasMin, PersonasMax, ValorNoche, ValorLavanderia)
SELECT s.SedeId, a.AlojamientoId, 1, 1, 6, 89000, 18000
FROM Sedes s JOIN Alojamientos a ON a.SedeId = s.SedeId
WHERE s.Nombre = 'Edificio Reina 1' AND a.Numero IN ('Apt 301','Apt 401');

INSERT INTO TarifasApartamento (SedeId, AlojamientoId, TipoTemporadaId, PersonasMin, PersonasMax, ValorNoche, ValorLavanderia)
SELECT s.SedeId, a.AlojamientoId, 1, 1, 8, 103000, 18000
FROM Sedes s JOIN Alojamientos a ON a.SedeId = s.SedeId
WHERE s.Nombre = 'Edificio Reina 1' AND a.Numero = 'Apt 202';

INSERT INTO TarifasApartamento (SedeId, AlojamientoId, TipoTemporadaId, PersonasMin, PersonasMax, ValorNoche, ValorLavanderia)
SELECT s.SedeId, a.AlojamientoId, 3, 1, 6, 124000, 18000
FROM Sedes s JOIN Alojamientos a ON a.SedeId = s.SedeId
WHERE s.Nombre = 'Edificio Reina 1' AND a.Numero IN ('Apt 301','Apt 401');

INSERT INTO TarifasApartamento (SedeId, AlojamientoId, TipoTemporadaId, PersonasMin, PersonasMax, ValorNoche, ValorLavanderia)
SELECT s.SedeId, a.AlojamientoId, 3, 1, 8, 143000, 18000
FROM Sedes s JOIN Alojamientos a ON a.SedeId = s.SedeId
WHERE s.Nombre = 'Edificio Reina 1' AND a.Numero = 'Apt 202';
GO


-- SP 1: Disponibilidad por rango de fechas


CREATE OR ALTER PROCEDURE sp_DisponibilidadPorFechas
    @SedeId      INT,
    @FechaInicio DATE,
    @FechaFin    DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        a.AlojamientoId,
        a.Numero        AS Alojamiento,
        a.Descripcion,
        a.Capacidad,
        s.Nombre        AS Sede,
        s.Ubicacion,
        CASE WHEN EXISTS (
            SELECT 1 FROM DetalleReserva dr
            INNER JOIN Reservas r ON r.ReservaId = dr.ReservaId
            WHERE dr.AlojamientoId  = a.AlojamientoId
              AND r.EstadoReservaId != 3
              AND dr.FechaLlegada   < @FechaFin
              AND dr.FechaSalida    > @FechaInicio
        ) THEN 0 ELSE 1 END AS Disponible
    FROM Alojamientos a
    INNER JOIN Sedes s ON s.SedeId = a.SedeId
    WHERE a.SedeId = @SedeId
      AND a.Activo = 1
    ORDER BY a.Numero;
END;
GO


-- SP 2: Disponibilidad por fechas y número de personas


CREATE OR ALTER PROCEDURE sp_DisponibilidadPorFechasYPersonas
    @SedeId      INT,
    @FechaInicio DATE,
    @FechaFin    DATE,
    @NumPersonas INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        a.AlojamientoId,
        a.Numero        AS Alojamiento,
        a.Descripcion,
        a.Capacidad,
        s.Nombre        AS Sede,
        s.Ubicacion,
        CASE WHEN EXISTS (
            SELECT 1 FROM DetalleReserva dr
            INNER JOIN Reservas r ON r.ReservaId = dr.ReservaId
            WHERE dr.AlojamientoId  = a.AlojamientoId
              AND r.EstadoReservaId != 3
              AND dr.FechaLlegada   < @FechaFin
              AND dr.FechaSalida    > @FechaInicio
        ) THEN 0 ELSE 1 END AS Disponible
    FROM Alojamientos a
    INNER JOIN Sedes s ON s.SedeId = a.SedeId
    WHERE a.SedeId    = @SedeId
      AND a.Capacidad >= @NumPersonas
      AND a.Activo    = 1
    ORDER BY a.Capacidad, a.Numero;
END;
GO


-- SP 3: Consultar tarifas


CREATE OR ALTER PROCEDURE sp_ConsultarTarifas
    @SedeId        INT,
    @FechaInicio   DATE,
    @FechaFin      DATE,
    @NumPersonas   INT,
    @AlojamientoId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TipoTemp INT = 1;
    IF EXISTS (
        SELECT 1 FROM Temporadas
        WHERE TipoTemporadaId = 3
          AND FechaInicio <= @FechaFin
          AND FechaFin    >= @FechaInicio
    ) SET @TipoTemp = 3;

    DECLARE @EsEspecial BIT = 0;
    IF DATEPART(WEEKDAY, @FechaInicio) BETWEEN 2 AND 5
       AND @TipoTemp != 3
        SET @EsEspecial = 1;

    IF EXISTS (SELECT 1 FROM Sedes WHERE SedeId = @SedeId AND TipoSedeId = 1)
    BEGIN
        SELECT
            t.TarifaId,
            s.Nombre                AS Sede,
            tp.Nombre               AS Temporada,
            t.NumHabitaciones,
            t.ValorNoche,
            t.ValorPersonaAdicional AS ValorPersonaAdicional,
            CASE WHEN @NumPersonas > t.PersonasMax
                THEN t.ValorNoche + ((@NumPersonas - t.PersonasMax) * t.ValorPersonaAdicional)
                ELSE t.ValorNoche
            END AS ValorCalculado
        FROM Tarifas t
        INNER JOIN Sedes         s  ON s.SedeId          = t.SedeId
        INNER JOIN TipoTemporada tp ON tp.TipoTemporadaId = t.TipoTemporadaId
        WHERE t.SedeId          = @SedeId
          AND t.TipoTemporadaId = @TipoTemp
          AND t.EsTarifaEspecialLunesJueves = @EsEspecial
        ORDER BY t.NumHabitaciones;
    END
    ELSE
    BEGIN
        SELECT
            ta.TarifaAptId          AS TarifaId,
            s.Nombre                AS Sede,
            tp.Nombre               AS Temporada,
            ta.PersonasMax          AS NumHabitaciones,
            ta.ValorNoche,
            ta.ValorLavanderia      AS ValorPersonaAdicional,
            ta.ValorNoche           AS ValorCalculado
        FROM TarifasApartamento ta
        INNER JOIN Sedes         s  ON s.SedeId          = ta.SedeId
        INNER JOIN TipoTemporada tp ON tp.TipoTemporadaId = ta.TipoTemporadaId
        LEFT  JOIN Alojamientos  a  ON a.AlojamientoId   = ta.AlojamientoId
        WHERE ta.SedeId          = @SedeId
          AND ta.TipoTemporadaId = @TipoTemp
          AND (@AlojamientoId IS NULL OR ta.AlojamientoId = @AlojamientoId)
          AND @NumPersonas BETWEEN ta.PersonasMin AND ta.PersonasMax
        ORDER BY ta.ValorNoche;
    END
END;
GO


-- SP 4: Calcular tarifa total


CREATE OR ALTER PROCEDURE sp_CalcularTarifaTotal
    @SedeId          INT,
    @AlojamientoId   INT  = NULL,
    @NumHabitaciones INT  = 1,
    @NumPersonas     INT,
    @FechaInicio     DATE,
    @FechaFin        DATE,
    @ConLavanderia   BIT  = 0
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @NumNoches   INT  = DATEDIFF(DAY, @FechaInicio, @FechaFin);
    DECLARE @DiasOrd     INT  = 0;
    DECLARE @DiasEsp     INT  = 0;
    DECLARE @FechaActual DATE = @FechaInicio;

    WHILE @FechaActual < @FechaFin
    BEGIN
        DECLARE @EsAlta BIT = 0;
        IF EXISTS (
            SELECT 1 FROM Temporadas
            WHERE TipoTemporadaId = 3
              AND @FechaActual BETWEEN FechaInicio AND FechaFin
        ) SET @EsAlta = 1;

        IF DATEPART(WEEKDAY, @FechaActual) BETWEEN 2 AND 5 AND @EsAlta = 0
            SET @DiasEsp = @DiasEsp + 1;
        ELSE
            SET @DiasOrd = @DiasOrd + 1;

        SET @FechaActual = DATEADD(DAY, 1, @FechaActual);
    END;

    DECLARE @ValorOrd   DECIMAL(12,2) = 0;
    DECLARE @ValorEsp   DECIMAL(12,2) = 0;
    DECLARE @ValorPerAd DECIMAL(12,2) = 0;
    DECLARE @PersonasAd INT           = 0;
    DECLARE @ValorLav   DECIMAL(12,2) = 0;

    IF EXISTS (SELECT 1 FROM Sedes WHERE SedeId = @SedeId AND TipoSedeId = 1)
    BEGIN
        SELECT TOP 1 @ValorOrd = ValorNoche, @ValorPerAd = ValorPersonaAdicional
        FROM Tarifas
        WHERE SedeId = @SedeId AND NumHabitaciones = @NumHabitaciones
          AND EsTarifaEspecialLunesJueves = 0
        ORDER BY TipoTemporadaId DESC;

        SELECT TOP 1 @ValorEsp = ValorNoche, @ValorPerAd = ValorPersonaAdicional
        FROM Tarifas
        WHERE SedeId = @SedeId AND NumHabitaciones = @NumHabitaciones
          AND EsTarifaEspecialLunesJueves = 1;

        IF @NumPersonas > 4 SET @PersonasAd = @NumPersonas - 4;
    END
    ELSE
    BEGIN
        DECLARE @TipoTemp INT = 1;
        IF EXISTS (
            SELECT 1 FROM Temporadas WHERE TipoTemporadaId = 3
              AND FechaInicio <= @FechaFin AND FechaFin >= @FechaInicio
        ) SET @TipoTemp = 3;

        SELECT TOP 1 @ValorOrd = ValorNoche, @ValorLav = ValorLavanderia
        FROM TarifasApartamento
        WHERE SedeId = @SedeId
          AND (@AlojamientoId IS NULL OR AlojamientoId = @AlojamientoId)
          AND TipoTemporadaId = @TipoTemp
          AND @NumPersonas BETWEEN PersonasMin AND PersonasMax;

        SET @ValorEsp = @ValorOrd;
    END;

    IF @ConLavanderia = 0 SET @ValorLav = 0;

    DECLARE @SubOrd DECIMAL(12,2) = @DiasOrd * (@ValorOrd + (@PersonasAd * @ValorPerAd));
    DECLARE @SubEsp DECIMAL(12,2) = @DiasEsp * (@ValorEsp + (@PersonasAd * @ValorPerAd));
    DECLARE @Total  DECIMAL(12,2) = @SubOrd + @SubEsp + @ValorLav;

    SELECT
        @SedeId          AS SedeId,
        @NumHabitaciones AS NumHabitaciones,
        @NumPersonas     AS NumPersonas,
        @PersonasAd      AS PersonasAdicionales,
        @FechaInicio     AS FechaLlegada,
        @FechaFin        AS FechaSalida,
        @NumNoches       AS TotalNoches,
        @DiasOrd         AS DiasOrdinarios,
        @DiasEsp         AS DiasEspeciales,
        @ValorOrd        AS ValorNocheOrdinaria,
        @ValorEsp        AS ValorNocheEspecial,
        @SubOrd          AS SubtotalOrdinario,
        @SubEsp          AS SubtotalEspecial,
        @ValorLav        AS ValorLavanderia,
        @Total           AS ValorTotal;
END;
GO

PRINT 'Base de datos FODUN_Reservas creada exitosamente.';
GO