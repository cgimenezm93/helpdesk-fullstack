# Caso de analisis - "Gestion de incidencias" (logistica)

## A) Requerimientos

### Funcionales

- Un operador puede crear una incidencia cuando una entrega falla. La incidencia
  tiene que apuntar a la entrega, registrar motivo, descripcion y, si la hay,
  evidencia (foto, archivo).
- Un supervisor cambia el estado de la incidencia y le asigna un responsable.
- El sistema guarda historial de cambios de cada incidencia: quien cambio que,
  cuando, valor antes y valor despues. Esto es la base para auditoria.
- Hay que poder listar, filtrar, buscar y paginar incidencias por estado,
  responsable, fecha y entrega asociada.
- La API la consumen el front web y sistemas de terceros. Las dos puertas estan
  contempladas.
- Se necesita lectura de datos de entregas desde el portal Java legado para
  enriquecer la incidencia (solo lectura, ojo).
- Cuando el supervisor asigna a alguien, ese alguien recibe una notificacion
  (correo o evento, depende de la integracion).

### No funcionales

- Tiene que aguantar picos de 10.000 incidencias por dia sin caerse en latencia.
  Apunto a p95 menor a 300 ms en lecturas.
- Secure-by-default: autenticacion obligatoria, autorizacion por rol
  (Operador, Supervisor, Tercero) y validacion estricta de input.
- La auditoria es inmutable, append-only, con retencion configurable.
- Observabilidad seria: logs estructurados, metricas y trazas distribuidas con
  correlation id propagado entre servicios.
- Releases quincenales con CI/CD y migraciones versionadas.
- Las escrituras son idempotentes para que un reintento del cliente no duplique
  incidencias.

### Lo que NO esta claro y necesito preguntar

1. Como expone datos el portal Java? Es una API REST, hay una base replicable, o
   exporta archivos? Si hay una replica de solo lectura mi vida es mas facil.
2. Existe un IdP corporativo (Entra ID, Keycloak) que pueda usar, o tengo que
   emitir identidades por mi cuenta?
3. Que SLA de disponibilidad pide negocio y que retencion legal aplica a la
   auditoria? No es lo mismo 90 dias que 7 anios.
4. Los terceros: van con OAuth2 client credentials y rate limiting? Que datos
   tienen permitido ver? Necesito un scope plan claro.
5. El pico de 10k/dia es uniforme o se concentra (por ejemplo, un batch nocturno)?
   Cambia mucho como dimensiono.
6. Necesito multi-tenant? Multiples zonas horarias? Soft-delete? Cada uno mete
   complejidad y prefiero saberlo antes que despues.

## B) Propuesta tecnica

A grandes rasgos:

- Front web y terceros entran por un API Gateway que se encarga de auth,
  rate limiting y routing.
- Detras, una API en .NET 8 como monolito modular: capas API (controllers,
  ProblemDetails, versionado), Application (casos de uso, validacion, CQRS-lite),
  Domain (la incidencia y su maquina de estados) e Infrastructure (SQL Server
  con auditoria append-only, Outbox que dispara mensajes a una cola para
  notificaciones, y una capa ACL contra el legado Java con Polly: retry,
  circuit breaker y cache).
- Observabilidad con Serilog y OpenTelemetry hacia Grafana, Prometheus y Tempo.

**Persistencia y auditoria.** La incidencia vive en su tabla. Cada cambio
relevante escribe una fila en `IncidentAuditLog` (append-only). Los eventos de
dominio se publican via Outbox, en la misma transaccion que la escritura, asi
no hay forma de que un evento se pierda o se duplique entre la DB y la cola.

**Integracion con el legado.** Una capa Anti-Corruption Layer traduce el modelo
del Java al nuestro. Solo lectura, con cache local y circuit breaker para no
caernos cuando el legado se cae. Si el volumen crece, paso a CDC o batch en vez
de llamadas en linea.

**Errores y observabilidad.** ProblemDetails uniforme, correlation id en
cabeceras, logging estructurado, metricas (latencia, error rate, saturation) y
trazas distribuidas.

## C) ADRs

Los dejo en `docs/adr/`. Son dos: la decision de monolito modular vs
microservicios, y la de JWT vs cookies para auth.

## D) Sprint plan (2 semanas)

Pensado como si arrancara el modulo desde cero. Lo balanceo para cerrar el
sprint con algo demostrable.

**User stories**

- US1 (M) - Como operador quiero crear una incidencia desde una entrega fallida
  para registrar el problema.
- US2 (M) - Como supervisor quiero cambiar el estado de una incidencia para
  reflejar su avance.
- US3 (S) - Como supervisor quiero asignar un responsable para que alguien la
  gestione.
- US4 (M) - Como usuario quiero listar, filtrar y paginar incidencias para
  encontrarlas rapido.
- US5 (L) - Como auditor quiero ver el historial de cambios de una incidencia
  para tener trazabilidad.
- US6 (L) - Como sistema quiero leer datos de la entrega desde el legado para
  enriquecer la incidencia con contexto.
- US7 (M) - Como tercero quiero consumir la API con credenciales OAuth2 para
  integrarme.
- US8 (S) - Como responsable quiero recibir una notificacion al ser asignado
  para enterarme a tiempo.

**Criterios de aceptacion**

US1 - Crear incidencia:
- Dado un operador autenticado, cuando envia titulo, descripcion, motivo y
  `deliveryId` validos, la incidencia se crea en estado Open y queda registrada
  en auditoria.
- Si falta un campo obligatorio o se exceden longitudes, responde 400 con
  detalle por campo.
- Si llega el mismo request con la misma clave de idempotencia, no se duplica.

US2 - Cambiar estado:
- Dado un supervisor, cuando solicita una transicion valida, el estado cambia y
  se registra en auditoria con antes/despues, usuario y timestamp.
- Una transicion invalida devuelve 409 sin tocar el estado.
- Un operador (rol sin permiso) recibe 403.

**Estimacion.** S = 3 historias, M = 4, L = 2. Total alcanzable en el sprint si
no aparecen riesgos mayores.

**Riesgos que me preocupan**

1. La integracion con el legado Java esta poco documentada. Plan: spike tecnico
   en los dias 1 y 2; en paralelo construyo ACL + mocks para que las US6 no
   bloquee al resto.
2. El pico de 10k/dia puede ser optimista. Plan: prueba de carga temprana y, si
   no llegamos, una ruta asincronica (encolar y procesar) como fallback.
3. El modelo de auditoria es facil de subestimar. Plan: acordar el esquema
   append-only con negocio antes de meter codigo de US5.
4. Seguridad para terceros (scopes, rate limit) es facil de hacer mal. Plan:
   meter al equipo de seguridad en el diseno del gateway desde el sprint zero.
