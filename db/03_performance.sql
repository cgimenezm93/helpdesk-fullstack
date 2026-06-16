-- =====================================================================
-- Parte C - Performance
-- =====================================================================

-- Indice 1: soporta el listado filtrado (Status, Priority) y ordenado por CreatedAt.
-- Permite seek por el filtro y entrega filas ya ordenadas (sin Sort).
-- INCLUDE cubre las columnas proyectadas, evitando key lookups (indice "covering").
CREATE NONCLUSTERED INDEX IX_Ticket_Status_Priority_CreatedAt
    ON Ticket (Status, Priority, CreatedAt DESC)
    INCLUDE (Title, CreatedBy);

-- Indice 2: FK de Comment. SQL Server NO indexa las FK automaticamente.
-- Sin el, contar comentarios por ticket y el ON DELETE CASCADE escanean toda la tabla.
CREATE NONCLUSTERED INDEX IX_Comment_TicketId
    ON Comment (TicketId);

-- Indice adicional razonable (Top-5 y "atrasados"):
-- CREATE NONCLUSTERED INDEX IX_Ticket_CreatedBy_CreatedAt ON Ticket (CreatedBy, CreatedAt);

-- ---------------------------------------------------------------------
-- Como validar la mejora:
--   1. Plan de ejecucion real: Scan -> Seek, sin operador Sort, sin Key Lookup,
--      sin aviso de "missing index".
--   2. SET STATISTICS IO ON; SET STATISTICS TIME ON;  comparar logical reads y CPU.
--   3. Estadisticas actualizadas (UPDATE STATISTICS); revisar estimadas vs reales.
--   4. Query Store para comparar el mismo query a lo largo del tiempo.
--
-- Antipatron: predicados NO sargables, p.ej. WHERE YEAR(CreatedAt)=2025 o
--   WHERE LOWER(Title)=... aplican una funcion sobre la columna filtrada y anulan
--   el indice (fuerzan scan). Se corrige con rangos (>=, <) sobre la columna cruda.
--   Acompanan: SELECT * (rompe indices covering) y FK sin indice (ya resuelto).
-- ---------------------------------------------------------------------
