-- =============================================================================
-- Índices recomendados para BDGestion2026 (SQL Server 2008 RTM)
-- Ejecutar en la BD de gestión del servidor 192.168.202.8
--
-- Contexto medido (2026-12-14):
--   P_Agenda = 3,485 filas | C_Funcionarios = 7,402 | C_Organos = 7,650
--   Ya existen: IX_C_Funcionarios_IDOrgano (IDOrgano), IX_C_Organos_IDPadre (IDPadre)
--
-- Agenda solo consulta/inserta en P_Agenda por idUsuario y borra por idEvento;
-- C_Funcionarios/C_Organos ya están cubiertos. Script idempotente.
-- =============================================================================

USE BDGestion2026;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_P_Agenda_idUsuario_fInicio' AND object_id = OBJECT_ID('dbo.P_Agenda')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_P_Agenda_idUsuario_fInicio
        ON dbo.P_Agenda (idUsuario, fInicio);
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_P_Agenda_idEvento' AND object_id = OBJECT_ID('dbo.P_Agenda')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_P_Agenda_idEvento
        ON dbo.P_Agenda (idEvento);
END
GO

SELECT t.name AS Tabla, i.name AS Indice, i.type_desc
FROM sys.indexes i
INNER JOIN sys.tables t ON t.object_id = i.object_id
WHERE i.name IN ('IX_P_Agenda_idUsuario_fInicio', 'IX_P_Agenda_idEvento')
ORDER BY t.name, i.name;
GO
