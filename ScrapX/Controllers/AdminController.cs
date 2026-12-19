using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ScrapX.Data;
using ScrapX.Common;
using ScrapX.DTOs;
using ScrapX.Helpers;
using ScrapX.Services;

namespace ScrapX.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = Roles.Admin)]
public class AdminController(ScrapXContext db, IBusinessVerificationService businesses) : ControllerBase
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

    [HttpGet("verifications")]
    [ProducesResponseType(typeof(List<VerificationQueueItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> VerificationQueue([FromQuery] string status = "Pending")
        => Ok(await businesses.GetQueueAsync(status));

    [HttpPost("verifications/{businessId:int}/review")]
    [ProducesResponseType(typeof(VerificationQueueItemDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> ReviewVerification(
        int businessId,
        ReviewVerificationRequest request)
        => Ok(await businesses.ReviewAsync(User.GetUserId(), businessId, request));
}