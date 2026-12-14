# Lunes 14 · Guía metódica
## Objetivos
Explicar por qué una API común, modelar relaciones, probar GET con Postman, comprender DI y reutilizar Grid.
## Supabase (35 min)
Pregunta: cada alumno tiene una API distinta; ¿cómo garantizamos un contrato común? Supabase es BaaS con PostgreSQL, Auth y REST generado. Se eligió por rapidez y relaciones SQL, no porque sustituya todo backend propio. Abre Table Editor y muestra PK/FK. Pregunta antes de mostrar la tabla intermedia: María pasa de Chubb a Claro; ¿cómo guardamos el historial sin duplicar su ficha? La tabla clientes_colaboradores contiene cliente_id, colaborador_id, fecha_inicio, fecha_fin, rol_id y seniority_id. Cada entidad tiene relación 1:N con las asignaciones; el conjunto permite N:M histórico. Catálogo padre 1:N detalle.
## Postman (30 min)
1. Authentication > Users: crea usuario de práctica confirmado. La revisión encontró 0 usuarios.
2. Importa postman/vmtfabric.collection.json. En Variables configura email y password localmente. No publiques credenciales.
3. Abre 01 Login: POST /auth/v1/token?grant_type=password, header apikey y Content-Type application/json, Body raw JSON. Send. Espera 200 y access_token; el test lo guarda.
4. GET clientes: apikey y Authorization: Bearer {{access_token}}. Revisa status y Body. No dupliques Authorization en la pestaña Authorization.
5. GET columnas específicas, cliente 1, inexistente y relaciones. Predice resultados antes de Send. Sin JWT no debe entregar datos protegidos. POST se reserva para martes.
## Actividades Angular
- 01 Operaciones (25 min): Separar lógica matemática.
- 02 Contador compartido (25 min): Comprobar instancias y providers.
- 03 Directorio (25 min): Buscar y filtrar JSON local.
- 04 Grid dinámico (30 min): Reutilizar cabeceras y filas.
- 05 Demo API (10 min): Consultar Supabase con JWT.
- 06 Reto Home (15 min): Integrar servicio y Grid.
Cada Lab: enunciado, predicción, implementación, tres pruebas y explicación. Usa JSON local si todavía no hay cuenta. El martes se profundiza HTTP.
