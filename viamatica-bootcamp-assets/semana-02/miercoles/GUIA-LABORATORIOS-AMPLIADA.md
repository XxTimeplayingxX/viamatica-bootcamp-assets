# Guía ampliada · miércoles
## Lab A — Interceptor
Archivo: src/app/core/interceptors/auth.interceptor.ts; registro en src/app/app.config.ts. Antes de copiar, predice qué ocurre con req.url, token vacío y URL externa. req es HttpRequest inmutable, clone crea copia, setHeaders agrega Authorization, next(req) continúa la cadena. En .NET solo Bearer; Supabase directo también apikey. En login no se modifica la petición. Inspecciona Network sin mostrar token.
## Lab B — Swagger y passthrough
Ejecuta API según api-dotnet/README.md. Login en Postman; Authorize en Swagger. Prueba ambos controladores. Dibuja Angular → .NET → Supabase y respuesta inversa. Observa que .NET devuelve JSON y status. No JWT: 401. No guardar credenciales.
## Lab C — CORS
Edita api-dotnet/appsettings.json: CorsEnabled false, reinicia. Postman y Swagger mismo origen funcionan; Angular localhost:4200 falla. Network: OPTIONS, posible status 0. Cambia a true, reinicia y verifica. Lee AddCors antes de Build y UseCors después de UseRouting. No desactivar seguridad del navegador.
## Lab D — Angular y estado local
Ruta /labs/semana-02/miercoles/dotnet. Crea interfaces ClienteResumen y ColaboradorResumen según Swagger; servicio HttpClient GET a http://localhost:5080/api/clientes y /colaboradores. El interceptor añade JWT. Consume con next/error, controla cargando, datos, error, consultado. Usa markForCheck después de callbacks si la app es zoneless. Prueba API detenida, token inválido y resultado vacío.
## Lab E — RxJS
Ruta emisiones. of(1,2,3) emite tres números; map transforma cada uno; tap observa sin modificar el valor; subscribe next recibe 2,4,6. Predice qué cambia al poner tap antes de map. of([1,2,3]) emite un solo array.
## Lab F — Store
Ruta store. Dos paneles inyectan el mismo ContadorStore root. BehaviorSubject guarda el último valor; next publica, asObservable expone lectura, AsyncPipe suscribe y actualiza HTML. Prueba incrementar A, B, reiniciar. Compara dos contadores locales independientes. Ruta estado-api: agrupa datos, cargando, error, consultado en un objeto. No uses error() del Subject para fallos HTTP: publica un estado de error para permitir reintentar. Store de clientes provisto por pantalla.
## Lab G — Signals
Ruta signals. Compara signal/set/update/computed con BehaviorSubject; no reemplaces el ejercicio obligatorio sin Signals.
## Referencias
https://angular.dev/guide/http/interceptors
https://angular.dev/guide/http/setup
https://angular.dev/guide/signals
https://angular.dev/api/common/AsyncPipe
https://rxjs.dev/api/index/function/of
https://rxjs.dev/api/operators/map
https://rxjs.dev/api/operators/tap
https://rxjs.dev/api/index/class/BehaviorSubject
https://learn.microsoft.com/aspnet/core/security/cors?view=aspnetcore-10.0
https://learn.microsoft.com/aspnet/core/tutorials/getting-started-with-swashbuckle
