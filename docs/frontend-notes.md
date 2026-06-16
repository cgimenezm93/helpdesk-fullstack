# Notas del frontend

## Como corre

`npm install` y `npm run dev`. Hay que levantar el backend en paralelo; Vite proxea
`/api` a el. Si tu API no esta en el puerto del proxy, lo cambias en
`vite.config.ts`.

## Como esta organizado

- `api/` - cliente HTTP base + endpoints tipados.
- `types/` - los contratos que comparte con el backend (DTOs).
- `hooks/` - hooks de datos y utilidades (`useDebounce`, etc).
- `components/` - UI reutilizable sin logica de feature.
- `features/tickets/` - las pantallas y la logica del modulo.

La regla que me impongo es que `features` consume `components`, `hooks` y `api`,
pero nunca al reves. Asi las piezas reutilizables no se contaminan con conocimiento
del dominio.

## Decisiones que vale la pena explicar

Hice hooks de datos a mano con `AbortController`. Cuando el usuario tipea en el
buscador y se disparan varias requests, las viejas se cancelan: la respuesta que
queda es la del ultimo input. Sin esto se ven race conditions muy feas.

Hay un debounce de 400 ms en la busqueda. Sin eso golpeo la API por cada tecla y
empeoro la UX (cursores temblando con cada re-render).

`ApiError` centraliza el mapeo de HTTP a mensaje legible. Cuando el back devuelve
un 400 con diccionario `errors`, el formulario lo mapea campo por campo. El resto
de los codigos cae en un mensaje generico amable.

El cambio de estado usa la respuesta del servidor como fuente de verdad. Si la
transicion no es valida, el back responde 409 y yo no la "pinto" como exitosa
en el cliente; deshabilito los botones invalidos para no llegar siquiera al 409.

Nada de `alert()`. El feedback va con un `Banner` (con `role="alert"`/`"status"`),
spinners para los estados de carga, vacios explicitos cuando no hay datos, y los
campos invalidos usan `aria-invalid` + `aria-describedby` para que lectores de
pantalla anuncien el error.

## Tres cosas que cambiaria si tuviera mas tiempo

1. Meter TanStack Query y sacar mis hooks: gano cache, refetch en background,
   optimistic updates y deduplicacion casi gratis.
2. Sincronizar filtros y pagina con la URL (`useSearchParams`), asi un enlace a
   "tickets criticos en progreso" es compartible.
3. Tests con Vitest + Testing Library + MSW para mockear el backend. Hoy no hay
   tests del front; con MSW puedo testear casos de error sin levantar nada.
