# Martes · Objetivo: consultar clientes y renderizar con @for
Agenda sugerida (240 min): Kahoot 15, Postman 35, interfaces 25, HttpClient y subscribe 30, Lab 01 35, descanso 15, Lab 02 25, Lab 03 25, reto 25, cierre 10.
## Secuencia
- 00 [Supabase y Postman](./supabase/index.html): Prueba los endpoints
- 01 [Consultar clientes](./get/README.md): GET, next y error
- 02 [Buscar por ID](./parametros/README.md): Mismo JSON, filtro en URL
- 03 [Filtrar clientes](./filtros/README.md): Activos y primeros tres
- 04 [Reto final](./grid-api/README.md): Renderiza tarjetas con @for
- Extra [POST y formularios](./post/README.md): Opcional
- Extra [Otras formas de consumo](./consumo/README.md): Investiga después
## Postman
Importa la colección actualizada, ejecuta Login con cuenta propia y luego la carpeta Clase martes · GET básico. Compara JSON y status. Usa el JWT únicamente en memoria. No desactives RLS.
## Resultado
ClienteDto define el contrato. HttpClient devuelve Observable. subscribe inicia la consulta; next asigna el array y error muestra el fallo. @for recorre clientes. El profesor puede explicar signal como una variable reactiva ya vista el lunes. No es necesario usar pipe, map, HttpParams, finalize, AsyncPipe, firstValueFrom ni complete hoy. Investígalos como tarea. POST queda opcional.
## Nota técnica
transferCache:false evita transferir respuestas autenticadas en SSR; está en el servicio como configuración preparada, no es un objetivo de aprendizaje. Los métodos antiguos buscar(), crear(), editar() y colaboradores() se conservan para continuidad.
