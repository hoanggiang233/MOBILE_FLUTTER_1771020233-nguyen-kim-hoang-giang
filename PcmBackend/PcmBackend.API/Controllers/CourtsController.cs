using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PcmBackend.Infrastructure.Data;

namespace PcmBackend.API.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class CourtsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CourtsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetCourts()
    {
        var courts = await _context.Courts
            .Where(c => c.IsActive)
            .ToListAsync();

        return Ok(courts);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCourt(int id)
    {
        var court = await _context.Courts.FindAsync(id);
        if (court == null)
            return NotFound();

        return Ok(court);
    }
}
