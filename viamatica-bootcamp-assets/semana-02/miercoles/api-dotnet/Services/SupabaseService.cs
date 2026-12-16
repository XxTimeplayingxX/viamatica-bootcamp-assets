using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;
public class SupabaseService(HttpClient http, IConfiguration config)
{
    public async Task<IActionResult> Consultar(string ruta, string authorization, CancellationToken ct)
    {
        if (!AuthenticationHeaderValue.TryParse(authorization, out var auth) ||
            !string.Equals(auth.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(auth.Parameter))
            return new UnauthorizedResult();
        var key = config["Supabase:PublishableKey"];
        if (string.IsNullOrWhiteSpace(key) || !key.StartsWith("sb_publishable_"))
            return new ObjectResult(new { message = "Configura Supabase:PublishableKey" }) { StatusCode = 500 };
        using var req = new HttpRequestMessage(HttpMethod.Get, ruta);
        req.Headers.Add("apikey", key);
        req.Headers.Authorization = auth;
        try {
            using var respuesta = await http.SendAsync(req, ct);
            var json = await respuesta.Content.ReadAsStringAsync(ct);
            return new ContentResult { Content = json, ContentType = "application/json", StatusCode = (int)respuesta.StatusCode };
        } catch (HttpRequestException) {
            return new ObjectResult(new { message = "Supabase no disponible" }) { StatusCode = 502 };
        } catch (OperationCanceledException) when (!ct.IsCancellationRequested) {
            return new ObjectResult(new { message = "Tiempo de espera agotado" }) { StatusCode = 504 };
        }
    }
}