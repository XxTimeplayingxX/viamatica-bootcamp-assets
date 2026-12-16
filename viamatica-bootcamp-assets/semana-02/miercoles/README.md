# Miércoles 16 · RxJS, Signals, login e interceptor
Objetivo: login y colaboradores reales sin pegar JWT manualmente. Agenda 15+30+25+20+40+15+35+45+15 = 240 min.
- Lab 01: RxJS: of, map y tap — emisiones
- Lab 02: Signals: set, update, computed — signals
- Lab 03: Login con Supabase — login
- Lab 04: Interceptor: inspeccionar Network — interceptor
- Lab 05: Colaboradores API — colaboradores
Postman: importa colección del miércoles, Login, GET colaboradores con estado, GET sin JWT. Compara status y JSON. El estado viene de catalogo_detalle; no se muestran asignaciones ni cédulas. Sesión en memoria; recargar exige login. Guard solo comprueba presencia del token, RLS autoriza en servidor. Cierre local no revoca tokens. No refresco automático. No desactives RLS. Extras anteriores de RxJS quedan disponibles.

[Postman](./postman/vmtfabric-miercoles.collection.json)
