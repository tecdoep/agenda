-- =============================================================================
-- Diagnóstico de rendimiento (SOLO LECTURA, no modifica nada)
-- Ejecutar en la BD que quieras revisar (BD_Agenda o BDGestion2026).
-- Requiere permisos para ver DMVs (VIEW SERVER STATE).
-- =============================================================================

-- Top 20 consultas de ESTA base por tiempo total acumulado
SELECT TOP 20
    qs.execution_count,
    qs.total_elapsed_time / qs.execution_count / 1000.0 AS avg_ms,
    qs.total_elapsed_time / 1000.0 AS total_ms,
    qs.total_logical_reads / qs.execution_count AS avg_reads,
    SUBSTRING(st.text, (qs.statement_start_offset / 2) + 1,
        ((CASE qs.statement_end_offset WHEN -1 THEN DATALENGTH(st.text) ELSE qs.statement_end_offset END
          - qs.statement_start_offset) / 2) + 1) AS consulta
FROM sys.dm_exec_query_stats qs
CROSS APPLY sys.dm_exec_sql_text(qs.sql_handle) st
WHERE st.dbid = DB_ID()
ORDER BY qs.total_elapsed_time DESC;

-- Índices faltantes sugeridos por el motor para ESTA base
SELECT
    OBJECT_NAME(d.object_id) AS tabla,
    d.equality_columns,
    d.inequality_columns,
    d.included_columns,
    gs.user_seeks,
    gs.avg_user_impact
FROM sys.dm_db_missing_index_details d
INNER JOIN sys.dm_db_missing_index_groups g ON g.index_handle = d.index_handle
INNER JOIN sys.dm_db_missing_index_group_stats gs ON gs.group_handle = g.index_group_handle
WHERE d.database_id = DB_ID()
ORDER BY gs.avg_user_impact DESC;
GO
