using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/[controller]")]
public class ClientesController(SupabaseService supabase) : ControllerBase
{
    [HttpGet]
    public Task<IActionResult> Listar(CancellationToken ct) =>
        supabase.Consultar("clientes?select=id,nombre,correo&order=id.asc", Request.Headers.Authorization.ToString(), ct);
}