using JobMatchApi.Data;
using JobMatchApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobMatchApi.Controllers;

/// <summary>
/// Versão 2 da API de vagas. Apenas para demonstrar versionamento de rota (/api/v2).
/// Aqui poderíamos adicionar novos campos ou um contrato de resposta diferente.
/// </summary>
[ApiController]
[Route("api/v2/[controller]")]
public class JobsV2Controller : ControllerBase
{
    private readonly AppDbContext _context;

    public JobsV2Controller(AppDbContext context)
    {
        _context = context;
    }

    // GET api/v2/jobs
    // Nesta versão, retornamos também o total de registros no cabeçalho de resposta.
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Job>>> GetAllV2()
    {
        var jobs = await _context.Jobs.AsNoTracking().ToListAsync();
        Response.Headers["X-Total-Count"] = jobs.Count.ToString();
        return Ok(new
        {
            ApiVersion = "2.0",
            Data = jobs
        });
    }
}
