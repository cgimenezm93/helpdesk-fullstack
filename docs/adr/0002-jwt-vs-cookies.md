# ADR-0002: JWT (Bearer) para usuarios y OAuth2 client-credentials para terceros

**Contexto.** La misma API la consumen un SPA (usuarios reales) y sistemas de
terceros (server-to-server). Las cookies de sesion van muy bien con apps server
rendered del mismo sitio, pero se vuelven incomodas o inseguras cuando hay que
servir a clientes que viven fuera del dominio.

**Decision.** JWT Bearer para usuarios, emitido por el IdP corporativo, y
OAuth2 client-credentials para los terceros. Autorizacion por rol para los
primeros y por scopes para los segundos. El servidor queda sin estado.

**Consecuencias.**
- A favor: stateless, escala horizontal sin sticky sessions, el mismo esquema
  cubre web y terceros, y me evito el CSRF tipico de cookies.
- En contra: la revocacion no es inmediata, asi que vivo con TTL corto + refresh
  tokens. En el SPA hay que manejar el access token con cuidado (en memoria, no
  en `localStorage`) para no exponerlo a XSS.
