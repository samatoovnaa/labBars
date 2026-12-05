using backend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DictionariesController : ControllerBase
{
    private readonly AppDbContext _context;

    public DictionariesController(AppDbContext context) => _context = context;

    [HttpGet("statuses")]
    public async Task<IActionResult> GetStatuses()
    {
        var statuses = await _context.Statuses.OrderBy(s => s.SortOrder).ToListAsync();
        return Ok(statuses);
    }

    [HttpGet("roles")]
    public async Task<IActionResult> GetRoles()
    {
        var roles = await _context.Roles.OrderBy(r => r.SortOrder).ToListAsync();
        return Ok(roles);
    }
}