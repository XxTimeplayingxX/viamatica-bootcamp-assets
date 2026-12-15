# Martes 15 de diciembre · HTTP, Postman y Supabase (4 horas)

Objetivo: probar una API, consumir datos mediante HttpClient, enviar formularios y reutilizar el Grid. No desactivar RLS. La autenticación integral se verá el jueves.

Agenda: repaso 15, investigación 10, HTTP/Postman 35, HttpClient 25, GET 25, parámetros 20, descanso 15, POST 35, formas de consumo 25, Grid/Home 25, cierre 10 = 240 min.

## Investigación
¿Qué es HTTP? ¿Qué es un Observable? ¿Qué diferencia hay entre header, body y query parameter? ¿Qué significa 401 vs 403?

## Actividad 00 · Supabase
Descarga o clona el repositorio y abre [supabase/index.html](./supabase/index.html) en el navegador. Ejecuta las consultas en Postman antes del Lab 01.

## Labs
- [Lab 01 · GET con HttpClient](./get/README.md): Consulta clientes desde el servicio. Usa subscribe con next/error, muestra loading, respuesta JSON y error. Prueba token válido, inválido y lista vacía cuando corresponda.
- [Lab 02 · Parámetros y GET por ID](./parametros/README.md): Consulta un cliente por ID mediante HttpParams. Entiende id=eq.1 de PostgREST. Si no hay resultado muestra un mensaje; no confundas [] con error HTTP.
- [Lab 03 · POST y Reactive Forms](./post/README.md): Registra un cliente propio. Valida nombre, correo y tarifa opcional no negativa. Usa Prefer: return=representation y confirma el nuevo ID mediante GET en Postman. No envíes created_by: el servidor lo asigna.
- [Lab 04 · subscribe, async y Promise](./consumo/README.md): Compara tres formas de consumir la misma consulta. subscribe: control explícito. AsyncPipe: suscripción del template. firstValueFrom: await una emisión. Observa Network y evita suscripciones duplicadas.
- [Lab 05 · Home: Grid conectado a la API](./grid-api/README.md): Reutiliza el Grid de lunes con datos HTTP. Alterna clientes y colaboradores, muestra carga, errores y estado vacío. No modifiques Grid. Este laboratorio es el puente a Home; preserva el listado local anterior.

## Postman
Usa la [colección del martes](./postman/vmtfabric-martes.collection.json). Login con tu usuario de práctica; GET clientes; GET por ID; POST cliente propio; GET de comprobación. No compartas tokens. En Angular pega temporalmente tu access_token en el campo password. No uses service_role. Si no tienes usuario, usa el JSON del lunes para practicar el Grid local.

## Reto
Compara subscribe, AsyncPipe y firstValueFrom. Observa Network. GET no modifica datos. POST sí: usa registros ficticios propios.
