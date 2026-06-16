# ADR-0001: Monolito modular en lugar de microservicios

**Contexto.** Somos un equipo, releases cada dos semanas y un volumen de
10.000 incidencias por dia (moderado). El dominio esta acotado a gestion de
incidencias. Microservicios traen costo operativo real - despliegues separados,
observabilidad distribuida, consistencia eventual - que a esta escala no compensa.

**Decision.** Voy con monolito modular en .NET. Los limites de modulo viven
dentro del proceso, separados por proyectos y reglas de dependencia. El patron
Outbox cubre la integracion con la cola sin perder consistencia. Se despliega
como una sola unidad y escala horizontal detras del gateway.

**Consecuencias.**
- A favor: simplicidad operativa, transacciones locales y refactor barato si
  cambia un limite.
- En contra: todo se despliega junto. Si manana un modulo necesita escalar o
  aislarse (por ejemplo, el de auditoria con su carga de escritura), las
  interfaces ya estan definidas y se puede extraer a un servicio sin reescribir
  el resto.
