# Helpdesk - Examen Tecnico Fullstack (.NET 8 + React)

Este repo es mi entrega del examen. Tiene una API REST en .NET 8 con arquitectura
en capas, una SPA en React + TypeScript, los scripts SQL pedidos y la documentacion
de las decisiones que fui tomando.

## Que hay en cada carpeta

```
/backend   API REST .NET 8 (Clean Architecture + tests xUnit)
/frontend  SPA React + TypeScript + Vite
/db        DDL, consultas y notas de performance (SQL Server)
/docs      Decisiones, ADRs, caso de analisis y notas de front/back
```

## Antes de correr

Necesitas .NET 8 SDK y Node 18 o superior. SQL Server es opcional: por defecto el
backend arranca con EF InMemory para que se pueda evaluar sin instalar nada. La
seccion `/db` si esta pensada contra SQL Server real.

## Levantar el backend

```bash
cd backend
dotnet restore
dotnet run --project src/Helpdesk.Api
# Swagger queda en https://localhost:5001/swagger
dotnet test   # corre los tests
```

Todos los endpoints bajo `/api` esperan el header `X-User` (es el stub de auth).
Por ejemplo: `X-User: carlos.gimenez@empresa.cl`. Si quieres usar SQL Server real,
mira `docs/backend-decisions.md`: hay una migracion `Initial` ya generada.

## Levantar el frontend

```bash
cd frontend
cp .env.example .env
npm install
npm run dev   # http://localhost:5173
```

El proxy `/api` esta en `frontend/vite.config.ts`. Si tu backend corre en otro
puerto, ajustalo ahi y listo.

## Endpoints principales

| Metodo | Ruta | Que hace |
|---|---|---|
| GET | /api/tickets?status=&priority=&q=&page=&pageSize=&sortBy=&sortDir= | Listado con filtros, busqueda, orden y paginacion |
| GET | /api/tickets/{id} | Detalle + comentarios |
| POST | /api/tickets | Crea un ticket nuevo (queda Open) |
| PUT | /api/tickets/{id} | Actualiza los campos principales |
| PATCH | /api/tickets/{id}/status | Cambia el estado validando la transicion |
| GET | /api/tickets/{id}/comments | Lista los comentarios |
| POST | /api/tickets/{id}/comments | Agrega un comentario |

Los errores siguen ProblemDetails con codigos consistentes: 400 / 401 / 404 / 409 / 500.

## Documentacion

- `/docs/backend-decisions.md` - decisiones de arquitectura del API
- `/docs/frontend-notes.md` - como esta armado el front y por que
- `/docs/analysis-case.md` y `/docs/adr/` - el caso de analisis y los ADRs
- `/docs/ui-screenshots/` - capturas de la UI y de Swagger
- `/docs/Helpdesk.postman_collection.json` - coleccion lista para importar
