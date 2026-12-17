using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ScrapX.Data;
using ScrapX.Common;

namespace ScrapX.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = Roles.Admin)]
public class AdminController(ScrapXContext db) : ControllerBase
{
    [HttpGet("stats")]
    public async Task<IActionResult> Stats()
    {
        var usersByRole = await db.AppUsers
            .GroupBy(u => u.UserRole)
            .Select(g => new { role = g.Key, count = g.Count() })
            .ToListAsync();

        var categories = await db.MaterialCategories.CountAsync();

        return Ok(new { usersByRole, categories });
    }
}