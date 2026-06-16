# Decisiones del backend

Notas cortas sobre por que el backend esta armado como esta y que dejo afuera adrede.

**Arquitectura en capas.** Domain no sabe nada de EF ni de ASP.NET; Infrastructure
y API dependen de Application/Domain, nunca al reves. Para un CRUD chico se nota
que hay mas archivos de los necesarios, pero gano testabilidad y que las reglas
de negocio queden portables si manana cambio el stack.

**Dominio rico.** `Ticket` valida sus propias transiciones y expone `Comments`
como solo lectura. Para agregar un comentario hay que pasar por el aggregate;
desde afuera no se puede dejar al ticket en un estado invalido. Preferi esto antes
que dispersar la logica en servicios anemicos.

**Errores centralizados con ProblemDetails.** Un middleware traduce las excepciones
del dominio/aplicacion a HTTP (400 / 404 / 409 / 500). Los controllers quedan
limpios, sin try/catch. Si, uso excepciones como canal de control para errores de
negocio: a esta escala se lee mejor que retornar `Result<T>` en cada metodo.

**Validacion en Application, no solo en el borde HTTP.** Los validators de
FluentValidation corren dentro del servicio, asi la regla aplica venga la llamada
desde el controller o desde un test.

**Anti-overposting.** Los requests son DTOs minimos. Nunca acepto la entidad de
dominio completa en POST o PUT; eso evita que se cuelen campos como `CreatedAt`
o `Status` desde el body.

**EF InMemory por defecto, SQL Server por configuracion.** Para que se pueda
correr sin instalar nada, el provider por defecto es InMemory. Si pones
`Database:Provider=SqlServer` y `ConnectionStrings:Default`, levanta contra una
instancia real. La migracion `Initial` ya esta generada en
`Persistence/Migrations/`; se aplica con
`dotnet ef database update --project src/Helpdesk.Infrastructure`. Soy consciente
de que InMemory no replica todo el comportamiento real (case-insensitive,
transacciones, planes con indices).

**Mapeo manual, sin AutoMapper.** Una dependencia menos y nada de "magia". Si las
entidades crecen va a doler un poco, pero hoy gana en explicito y testeable.

**X-User como stub de auth.** Un middleware lee el header y lo expone via
`ICurrentUser`. El dia que entre JWT real, Application no se entera. No es
seguridad, es el punto de extension.

**Logging con Serilog.** Estructurado, en operaciones criticas y en el handler
global de errores. Nada en el happy path para no enchastrar la consola.

**Tests xUnit con repos fake.** Cubren la maquina de estados (transiciones
validas e invalidas) y el servicio (validacion, not found). No use frameworks de
mocking a proposito: el fake es mas simple de leer y no se rompe cuando refactorizo.
