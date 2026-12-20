using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScrapX.Common;
using ScrapX.DTOs;
using ScrapX.Helpers;
using ScrapX.Services;

namespace ScrapX.Controllers;

[ApiController]
[Route("api/materials")]
public class MaterialsController(IMaterialCatalogService materials) : ControllerBase
{
    [HttpGet("household-items")]
    public async Task<IActionResult> SearchItems([FromQuery] string? search)
        => Ok(await materials.SearchItemsAsync(search, User.IsInRole(Roles.Admin)));

    [HttpGet("aliases")]
    public async Task<IActionResult> SearchAliases([FromQuery] string search)
        => Ok(await materials.SearchAliasesAsync(search));

    [Authorize(Roles = Roles.Admin)]
    [HttpPost("household-items")]
    public async Task<IActionResult> CreateItem(CreateHouseholdItemRequest request)
        => StatusCode(StatusCodes.Status201Created, await materials.CreateItemAsync(request));

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("household-items/{itemId:int}")]
    public async Task<IActionResult> UpdateItem(int itemId, UpdateHouseholdItemRequest request)
        => Ok(await materials.UpdateItemAsync(itemId, request));

    [Authorize(Roles = Roles.Admin)]
    [HttpPost("aliases")]
    public async Task<IActionResult> AddAlias(CreateMaterialAliasRequest request)
        => StatusCode(StatusCodes.Status201Created, await materials.AddAliasAsync(request));

    [Authorize(Roles = "Shop,Yard,LargeYard")]
    [HttpPost("category-suggestions")]
    public async Task<IActionResult> SuggestCategory(CreateCategorySuggestionRequest request)
    {
        var suggestion = await materials.CreateSuggestionAsync(User.GetUserId(), request);
        return StatusCode(StatusCodes.Status201Created, suggestion);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpGet("category-suggestions")]
    public async Task<IActionResult> GetSuggestions([FromQuery] string status = "Pending")
        => Ok(await materials.GetSuggestionsAsync(status));

    [Authorize(Roles = Roles.Admin)]
    [HttpPost("category-suggestions/{suggestionId:int}/review")]
    public async Task<IActionResult> ReviewSuggestion(
        int suggestionId,
        ReviewCategorySuggestionRequest request)
        => Ok(await materials.ReviewSuggestionAsync(User.GetUserId(), suggestionId, request));
}
