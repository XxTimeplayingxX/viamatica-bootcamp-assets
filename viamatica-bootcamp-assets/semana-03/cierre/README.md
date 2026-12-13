# Lunes 21 · Cierre integrador VmtFabric (240 min)
Objetivo: demostrar autonomía integrando lo aprendido, no introducir otro framework.
Agenda: Kahoot 20; mapa de conceptos 25; Postman 25; reto guiado 85; descanso 15; QA en parejas 35; demostraciones 25; retroalimentación 10.
## Reto final
Construye una pantalla protegida de clientes. Reutiliza Grid y los servicios de jueves.
1. Muestra título y cantidad mediante interpolación. Usa property/event binding y un componente hijo para el resumen.
2. Configura una ruta protegida y enlaces al detalle o consulta por ID.
3. Crea un formulario reactivo con nombre obligatorio (3 caracteres tras trim), correo válido y tarifa opcional no negativa. Muestra errores tras touched; evita doble envío.
4. Consulta y crea registros propios mediante HttpClient. Comprueba POST y GET por ID en Postman.
5. Implementa búsqueda local con valueChanges, debounceTime(400), distinctUntilChanged y toSignal; usa computed para filtrar las filas.
6. Muestra carga, error y vacío. Verifica que no se modifica un cliente de otro usuario; no DELETE.
## QA
Login válido/inválido, acceso sin sesión, nombre espacios, correo incorrecto, tarifa negativa, alta válida, GET por ID, filtro sin resultados, salir y volver a ruta protegida. No compartas tokens.
## Evaluación /100
Componentes y bindings 15; navegación 10; formularios y UX 20; servicios y HTTP 20; RxJS/Signals 15; Postman y seguridad 15; explicación 5.
Entrega: código, evidencia de Network/Postman sin credenciales, explicación de 3 minutos. Usa JSON local si no tienes cuenta; la comprobación HTTP queda pendiente.
