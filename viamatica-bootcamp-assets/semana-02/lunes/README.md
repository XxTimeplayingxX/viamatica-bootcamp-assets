# Lunes 14/12/2026 · Supabase, servicios y Grid (4 h)

Hoy pasamos de componentes con datos propios a servicios compartidos y una API común. Primero analizaremos tablas y probaremos con Postman; luego construiremos un Grid reutilizable y el directorio de colaboradores.

| Minutos | Actividad |
|---|---|
| 20 | Repaso y predicción |
| 35 | Supabase, PostgreSQL, tablas y RLS |
| 30 | Postman: login, GET y prueba negativa |
| 25 | Lab 01 |
| 25 | Lab 02 |
| 15 | Descanso |
| 25 | Lab 03 |
| 30 | Lab 04 |
| 25 | Home y demo API |
| 10 | Evaluación |

## Investiga antes de explicar
¿Qué es un servicio? ¿Qué significa inyección de dependencias? ¿Qué diferencia hay entre una API y una base de datos? ¿Qué es RLS?

## Laboratorios
- [Lab 01 · Servicio de operaciones](./operaciones/README.md): Crea OperacionesService con sumar y multiplicar. Inyéctalo desde el componente. Prueba 2 y 3, cero y números negativos.
- [Lab 02 · Estado compartido](./compartido/README.md): Crea dos instancias del componente ContadorPanel. Ambas deben compartir el valor a través de ContadorService. Incrementa desde A y comprueba B; reinicia desde el padre.
- [Lab 03 · Servicio de colaboradores](./directorio/README.md): Usa data/colaboradores.json. Define una interfaz, lista los 12 registros desde un servicio y busca por nombre, cédula o correo ignorando mayúsculas y espacios externos. Prueba una búsqueda inexistente.
- [Lab 04 · Grid reutilizable](./tabla/README.md): Construye un componente con dos inputs: columnas y datos. Usa @for anidado y acceso dinámico fila[columna.key]. Cambia entre clientes y colaboradores sin modificar Grid. Prueba una lista vacía.
- [Demo · Postman a Angular](./api-demo/README.md): Copia únicamente el access_token de tu propia sesión de Postman. Consulta la API desde Angular. No compartas ni guardes el token. Prueba token inválido y uno válido. El contenido de HttpClient se profundiza el martes.
- [Reto Home](./home/README.md)

## Postman
Importa postman/vmtfabric.collection.json. Configura email y password con una cuenta de práctica confirmada por el profesor. Ejecuta Login; el test guarda access_token. Ejecuta GET clientes, colaboradores y catálogos. Inspecciona Headers, Body, Status y JSON. Prueba GET sin JWT: debe impedir acceso a datos. No compartas tokens ni contraseñas. La clave publishable no reemplaza al JWT. No uses service_role. No exportes la colección con credenciales o tokens activos. Si aún no tienes cuenta usa los JSON de data/.

## Resultado
Grid reutilizado y directorio con búsqueda y filtros. Demo HTTP separada, el martes conectaremos el flujo completo.