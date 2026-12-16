using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/[controller]")]
public class ColaboradoresController(SupabaseService supabase) : ControllerBase
{
    [HttpGet]
    public Task<IActionResult> Listar(CancellationToken ct) =>
        supabase.Consultar("colaboradores?select=id,nombre,apellido,correo&order=id.asc", Request.Headers.Authorization.ToString(), ct);
}