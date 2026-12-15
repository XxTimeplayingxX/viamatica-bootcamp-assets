# Reto Home · Clientes desde Supabase

Integra las consultas en una pantalla de clientes. No uses datos estáticos ni Grid genérico todavía.

## Antes de programar
En Postman ejecuta Login y la petición GET clientes, Clientes activos y Primeros tres clientes. Observa el JSON, los tipos y el status. Copia únicamente tu access token al campo password local.

## Implementación
Copia HTML y CSS. Usa la interfaz ClienteDto de interfaces/cliente.interface.ts como contrato. Crea un servicio con HttpClient, llama al endpoint probado y consume su Observable mediante subscribe con next y error. Guarda los resultados y usa @for con track cliente.id para sustituir la tarjeta estática. Muestra errores y evita dobles peticiones mientras se consulta. Puedes usar signal para que la vista se actualice; no necesitas operadores RxJS.

## Pruebas
- Token válido: muestra los datos visibles y compara con Postman.
- Token inválido: muestra el error, no conserva datos anteriores.
- Resultado vacío: muestra un mensaje sin confundirlo con error.

No compartas tokens. Investiga complete, finalize, AsyncPipe y firstValueFrom: no son obligatorios hoy.
