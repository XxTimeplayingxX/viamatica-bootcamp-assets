# Jueves 17 · JWT y operaciones autorizadas

Objetivo: comprender autenticación y autorización, consumir datos desde una sesión y proteger navegación. Repaso 20; JWT/RLS 35; Postman 30; login 40; descanso 15; guard y renovación 35; Home 45; QA 20 = 240.

- [Lab 01 · Login JWT](./login/README.md): Implementa un formulario reactivo de correo y contraseña. Consume Auth, guarda la sesión en memoria y navega a la pantalla protegida. No imprimas ni expongas tokens.
- [Lab 02 · Sesión y guard](./sesion/README.md): Protege la ruta con un guard y muestra el estado de sesión sin imprimir el JWT. Renueva manualmente el token y limpia la sesión local. Comprueba que la ruta redirige al login al salir.
- [Lab 03 · Clientes autenticados](./clientes/README.md): Carga el Grid con clientes autorizados. Crea y edita únicamente registros propios; demuestra que los registros de ejemplo son de solo lectura. No implementes DELETE porque el permiso no está concedido.

Postman: prueba sin JWT, login, GET, POST y PATCH propio. No DELETE. El guard protege UX; RLS es la seguridad real. Sesión didáctica en memoria, renovación manual, salida local (no revoca token servidor). El acceso expira; no equivale a un sistema de autenticación de producción.