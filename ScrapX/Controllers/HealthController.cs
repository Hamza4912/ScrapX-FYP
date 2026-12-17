using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ScrapX.Data;

namespace ScrapX.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController(ScrapXContext db) : ControllerBase
{
    [HttpGet("db")]
    public async Task<IActionResult> CheckDatabase()
    {
        var users = await db.AppUsers.CountAsync();
        var categories = await db.MaterialCategories.CountAsync();
        var businesses = await db.BusinessProfiles.CountAsync();

        return Ok(new { status = "connected", users, categories, businesses });
    }
}