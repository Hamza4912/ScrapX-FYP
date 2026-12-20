using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScrapX.Common;
using ScrapX.DTOs;
using ScrapX.Helpers;
using ScrapX.Services;

namespace ScrapX.Controllers;

[ApiController]
[Route("api/businesses/me")]
[Authorize(Roles = "Shop,Yard,LargeYard")]
public class BusinessesController(IBusinessVerificationService businesses) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(BusinessProfileDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMine()
        => Ok(await businesses.GetMineAsync(User.GetUserId()));

    [HttpPost]
    [ProducesResponseType(typeof(BusinessProfileDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(CreateBusinessProfileRequest request)
    {
        var profile = await businesses.CreateAsync(User.GetUserId(), request);
        return CreatedAtAction(nameof(GetMine), profile);
    }

    [HttpPut]
    [ProducesResponseType(typeof(BusinessProfileDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(UpdateBusinessProfileRequest request)
        => Ok(await businesses.UpdateAsync(User.GetUserId(), request));

    [HttpPost("photos")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(BusinessPhotoDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> AddPhoto(IFormFile file, CancellationToken cancellationToken)
    {
        var photo = await businesses.AddPhotoAsync(User.GetUserId(), file, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, photo);
    }

    [HttpGet("pinned-categories")]
    [ProducesResponseType(typeof(List<PinnedCategoryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPinnedCategories()
        => Ok(await businesses.GetPinnedCategoriesAsync(User.GetUserId()));

    [HttpPut("pinned-categories")]
    [ProducesResponseType(typeof(List<PinnedCategoryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SetPinnedCategories(SetPinnedCategoriesRequest request)
        => Ok(await businesses.SetPinnedCategoriesAsync(User.GetUserId(), request));
}
