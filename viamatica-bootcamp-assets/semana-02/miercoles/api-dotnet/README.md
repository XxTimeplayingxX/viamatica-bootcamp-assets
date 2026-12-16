# VmtFabric API .NET 10 — passthrough didáctico
Un proyecto, dos controladores, un servicio HTTP. No se conecta directamente a PostgreSQL. Reenvía el JWT del usuario a Supabase, que valida la sesión y RLS. No usa service_role ni publica tokens. Solo lectura y rutas fijas.
## Ejecutar (PowerShell)
```powershell
$env:Supabase__PublishableKey = "PEGA_LA_CLAVE_PUBLICA_DE_POSTMAN"
dotnet run --urls http://localhost:5080
```
SDK .NET 10 requerido. GET http://localhost:5080/api/clientes y /api/colaboradores. En Postman Login de Supabase primero, luego Authorization Bearer access_token. No necesitas apikey en la petición a .NET.
## CORS
Detén API; $env:CorsEnabled="false"; ejecuta de nuevo. Postman funciona con JWT válido; navegador Angular en localhost:4200 bloquea acceso por ausencia de cabeceras CORS (preflight OPTIONS por Authorization). Detén y pon $env:CorsEnabled="true", reinicia. Inspecciona OPTIONS y GET. CORS no autentica ni protege frente a Postman. No deshabilites seguridad del navegador. HTTP solo para localhost; HTTPS en producción.
## Pruebas
JWT válido: 200 y array; sin JWT: 401; inválido: rechazo de Supabase; API detenida: error de red en Angular. No guardar tokens ni respuestas privadas en GitHub.

## Swagger
Ejecuta dotnet restore y dotnet run --urls http://localhost:5080. Abre http://localhost:5080/swagger. Primero Login en Postman; pulsa Authorize y pega solo el access_token (sin Bearer). Try it out → Execute en GET /api/clientes y /api/colaboradores. Swagger está en el mismo origen de la API: no demuestra CORS entre Angular y .NET. El botón Authorize solo envía la cabecera; Supabase verifica el token.
## appsettings.json
En la carpeta api-dotnet cambia Supabase:PublishableKey por la clave pública de Postman (o usa variable de entorno). Cambia CorsEnabled a false y reinicia para la prueba; true para solucionar. Si existe variable CorsEnabled en PowerShell, prevalece sobre JSON; elimínala con Remove-Item Env:CorsEnabled -ErrorAction SilentlyContinue. No modifiques appsettings de Angular ni RLS. Program.cs registra AddCors antes de Build, ejecuta UseCors después de UseRouting y antes de MapControllers.
