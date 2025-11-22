using JobMatchApi.Data;
using JobMatchApi.Models;
using JobMatchApi.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobMatchApi.Controllers;

/// <summary>
/// API v1 de vagas. Demonstra boas práticas REST, paginação e HATEOAS.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
public class JobsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<JobsController> _logger;
    private const int MaxPageSize = 50;

    public JobsController(AppDbContext context, ILogger<JobsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET api/v1/jobs?pageNumber=1&pageSize=10
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<Job>>> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        if (pageNumber <= 0) pageNumber = 1;
        if (pageSize <= 0) pageSize = 10;
        pageSize = Math.Min(pageSize, MaxPageSize);

        var query = _context.Jobs.AsNoTracking().OrderBy(j => j.Id);

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var response = new PagedResponse<Job>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = totalPages
        };

        // HATEOAS links
        response.Links.Add(new LinkDto
        {
            Href = Url.Action(nameof(GetAll), new { pageNumber, pageSize }) ?? string.Empty,
            Rel = "self",
            Method = "GET"
        });

        if (response.HasNextPage)
        {
            response.Links.Add(new LinkDto
            {
                Href = Url.Action(nameof(GetAll), new { pageNumber = pageNumber + 1, pageSize }) ?? string.Empty,
                Rel = "next",
                Method = "GET"
            });
        }

        if (response.HasPreviousPage)
        {
            response.Links.Add(new LinkDto
            {
                Href = Url.Action(nameof(GetAll), new { pageNumber = pageNumber - 1, pageSize }) ?? string.Empty,
                Rel = "prev",
                Method = "GET"
            });
        }

        return Ok(response);
    }

    // GET api/v1/jobs/5
    [HttpGet("{id:int}", Name = nameof(GetById))]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Job>> GetById(int id)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job is null)
        {
            return NotFound();
        }

        // Exemplo de log (observabilidade)
        _logger.LogInformation("Job {JobId} retrieved", id);

        return Ok(job);
    }

    // POST api/v1/jobs
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Job>> Create(Job job)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();

        return CreatedAtRoute(nameof(GetById), new { id = job.Id }, job);
    }

    // PUT api/v1/jobs/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, Job job)
    {
        if (id != job.Id)
        {
            return BadRequest("ID da URL é diferente do corpo da requisição.");
        }

        var exists = await _context.Jobs.AnyAsync(j => j.Id == id);
        if (!exists)
        {
            return NotFound();
        }

        _context.Entry(job).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE api/v1/jobs/5
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job is null)
        {
            return NotFound();
        }

        _context.Jobs.Remove(job);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
