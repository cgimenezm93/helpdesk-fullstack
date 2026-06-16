-- =====================================================================
-- Parte B - Consultas
-- =====================================================================

-- 1) Listado paginado por Status y Priority, con total de comentarios y nombre del creador.
DECLARE @Status VARCHAR(20) = 'Open';   -- o NULL para no filtrar
DECLARE @Priority VARCHAR(20) = NULL;
DECLARE @Page INT = 1, @PageSize INT = 20;

SELECT
    t.Id,
    t.Title,
    t.Priority,
    t.Status,
    t.CreatedAt,
    u.DisplayName AS CreatedByName,
    COUNT(c.Id)   AS CommentsCount
FROM Ticket t
INNER JOIN AppUser u ON u.Id = t.CreatedBy
LEFT  JOIN Comment c ON c.TicketId = t.Id          -- LEFT: tickets sin comentarios cuentan 0
WHERE (@Status   IS NULL OR t.Status   = @Status)
  AND (@Priority IS NULL OR t.Priority = @Priority)
GROUP BY t.Id, t.Title, t.Priority, t.Status, t.CreatedAt, u.DisplayName
ORDER BY t.CreatedAt DESC
OFFSET (@Page - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;

-- Alternativa de mayor rendimiento (cuenta solo las filas de la pagina):
-- SELECT t.Id, t.Title, t.Priority, t.Status, t.CreatedAt, u.DisplayName AS CreatedByName,
--        (SELECT COUNT(*) FROM Comment c WHERE c.TicketId = t.Id) AS CommentsCount
-- FROM Ticket t
-- INNER JOIN AppUser u ON u.Id = t.CreatedBy
-- WHERE (@Status IS NULL OR t.Status = @Status) AND (@Priority IS NULL OR t.Priority = @Priority)
-- ORDER BY t.CreatedAt DESC
-- OFFSET (@Page-1)*@PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;


-- 2) Top 5 usuarios que mas tickets crearon en el ultimo mes (ultimos 30 dias).
SELECT TOP (5)
    u.Id,
    u.DisplayName,
    COUNT(*) AS TicketsCreated
FROM Ticket t
INNER JOIN AppUser u ON u.Id = t.CreatedBy
WHERE t.CreatedAt >= DATEADD(DAY, -30, SYSUTCDATETIME())
GROUP BY u.Id, u.DisplayName
ORDER BY COUNT(*) DESC;

-- Variante "mes calendario anterior" (usar rangos, NUNCA MONTH(CreatedAt)=...):
-- WHERE t.CreatedAt >= DATEFROMPARTS(YEAR(DATEADD(MONTH,-1,GETDATE())), MONTH(DATEADD(MONTH,-1,GETDATE())), 1)
--   AND t.CreatedAt <  DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)


-- 3) Buscar q en Title o Description (case-insensitive).
DECLARE @q NVARCHAR(200) = N'dashboard';

SELECT t.Id, t.Title, t.Status, t.Priority, t.CreatedAt
FROM Ticket t
WHERE t.Title       LIKE '%' + @q + '%'
   OR t.Description LIKE '%' + @q + '%';
-- La collation por defecto de SQL Server (..._CI_...) ya es case-insensitive.
-- Para volumen real, usar Full-Text Search (CONTAINS/FREETEXT), no LIKE con comodin a la izquierda.


-- 4) Tickets "atrasados": creados hace mas de X dias y NO cerrados.
DECLARE @Days INT = 7;

SELECT
    t.Id, t.Title, t.Status, t.Priority, t.CreatedAt,
    DATEDIFF(DAY, t.CreatedAt, SYSUTCDATETIME()) AS AgeDays
FROM Ticket t
WHERE t.Status <> 'Closed'
  AND t.CreatedAt < DATEADD(DAY, -@Days, SYSUTCDATETIME())  -- rango sargable
ORDER BY t.CreatedAt ASC;
