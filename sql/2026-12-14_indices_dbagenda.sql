-- =============================================================================
-- Índices recomendados para BD_Agenda (SQL Server 2008 RTM)
-- Ejecutar en la BD_Agenda del servidor 192.168.202.8
--
-- Contexto medido (2026-12-14):
--   TB_EVENTO = 1,659 filas | Evento_Gestion = 4,066 | P_Seguimiento = 7
--   R_EventoFuncionario = 0 | R_FuncionarioUsuario = 21 | C_Usuarios = 18
--   Ya existen: IX_R_FuncionarioUsuario_User_Funcionario (user_id, funcionario_id),
--               IX_TB_EVENTO_Funcionario_Fecha (funcionario, fecha),
--               NonClusteredIndexFecha (fecha), UQ_Login (Login)
--
-- El rendimiento actual NO viene de falta de índices; viene de consultas N+1
-- desde la aplicación. Estos índices apoyan las consultas batch nuevas y las
-- que ya existían sin cobertura. Son idempotentes (se pueden correr 2 veces).
-- =============================================================================

USE BD_Agenda;
GO

-- 1) P_Seguimiento: obtener el último estatus por evento (batch)
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_P_Seguimiento_Evento_Id' AND object_id = OBJECT_ID('dbo.P_Seguimiento')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_P_Seguimiento_Evento_Id
        ON dbo.P_Seguimiento (evento_id, id DESC)
        INCLUDE (estatus_id);
END
GO

-- 2) Evento_Gestion: carga batch por evento y borrado por evento
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Evento_Gestion_Evento' AND object_id = OBJECT_ID('dbo.Evento_Gestion')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Evento_Gestion_Evento
        ON dbo.Evento_Gestion (evento_id)
        INCLUDE (funcionario_id, agenda_id);
END
GO

-- 3) R_EventoFuncionario: eventos compartidos por evento y por funcionario
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_R_EventoFuncionario_Evento' AND object_id = OBJECT_ID('dbo.R_EventoFuncionario')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_R_EventoFuncionario_Evento
        ON dbo.R_EventoFuncionario (idEvento)
        INCLUDE (idFuncionario);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_R_EventoFuncionario_Funcionario' AND object_id = OBJECT_ID('dbo.R_EventoFuncionario')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_R_EventoFuncionario_Funcionario
        ON dbo.R_EventoFuncionario (idFuncionario, idEvento);
END
GO

-- 4) Pivotes de seguimiento (carga por seguimiento_id)
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_R_SeguimientoTipoApoyo_Seguimiento' AND object_id = OBJECT_ID('dbo.R_SeguimientoTipoApoyo')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_R_SeguimientoTipoApoyo_Seguimiento
        ON dbo.R_SeguimientoTipoApoyo (seguimiento_id);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_R_SeguimientoTipoPersona_Seguimiento' AND object_id = OBJECT_ID('dbo.R_SeguimientoTipoPersona')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_R_SeguimientoTipoPersona_Seguimiento
        ON dbo.R_SeguimientoTipoPersona (seguimiento_id);
END
GO

-- 5) Catálogos filtrados por padre (MunicipioRepository.FilterById, LocalidadRepository.FilterById)
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Municipios_idEstado' AND object_id = OBJECT_ID('dbo.Municipios')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Municipios_idEstado
        ON dbo.Municipios (idEstado);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_C_Localidades_IdMunicipio' AND object_id = OBJECT_ID('dbo.C_Localidades')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_C_Localidades_IdMunicipio
        ON dbo.C_Localidades (IdMunicipio);
END
GO

-- Verificación posterior: índices creados
SELECT t.name AS Tabla, i.name AS Indice, i.type_desc
FROM sys.indexes i
INNER JOIN sys.tables t ON t.object_id = i.object_id
WHERE i.name IN (
    'IX_P_Seguimiento_Evento_Id',
    'IX_Evento_Gestion_Evento',
    'IX_R_EventoFuncionario_Evento',
    'IX_R_EventoFuncionario_Funcionario',
    'IX_R_SeguimientoTipoApoyo_Seguimiento',
    'IX_R_SeguimientoTipoPersona_Seguimiento',
    'IX_Municipios_idEstado',
    'IX_C_Localidades_IdMunicipio'
)
ORDER BY t.name, i.name;
GO
