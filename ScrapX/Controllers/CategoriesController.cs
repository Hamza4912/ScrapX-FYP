using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScrapX.Common;
using ScrapX.DTOs;
using ScrapX.Services;
using System.ComponentModel.DataAnnotations;

namespace ScrapX.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(ICategoryService categories) : ControllerBase
{
    /// <summary>Top-level categories (material groups).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<CategoryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTopLevel([FromQuery] bool includeInactive = false)
        => Ok(await categories.GetChildrenAsync(null, CanSeeInactive(includeInactive)));

    /// <summary>The complete category tree.</summary>
    [HttpGet("tree")]
    [ProducesResponseType(typeof(List<CategoryTreeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTree([FromQuery] bool includeInactive = false)
        => Ok(await categories.GetTreeAsync(CanSeeInactive(includeInactive)));

    /// <summary>Search categories by English or Urdu name (partial, case-insensitive match).</summary>
    [HttpGet("search")]
    [ProducesResponseType(typeof(List<CategoryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery, Required] string name, [FromQuery] bool includeInactive = false)
        => Ok(await categories.SearchAsync(name, CanSeeInactive(includeInactive)));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, [FromQuery] bool includeInactive = false)
        => Ok(await categories.GetByIdAsync(id, CanSeeInactive(includeInactive)));

    /// <summary>Direct subcategories of a category.</summary>
    [HttpGet("{id:int}/children")]
    [ProducesResponseType(typeof(List<CategoryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetChildren(int id, [FromQuery] bool includeInactive = false)
        => Ok(await categories.GetChildrenAsync(id, CanSeeInactive(includeInactive)));

    [Authorize(Roles = Roles.Admin)]
    [HttpPost]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(CreateCategoryRequest request)
    {
        var created = await categories.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.CategoryId }, created);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(int id, UpdateCategoryRequest request)
        => Ok(await categories.UpdateAsync(id, request));

    [Authorize(Roles = Roles.Admin)]
    [HttpPatch("{id:int}/parent")]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Move(int id, MoveCategoryRequest request)
        => Ok(await categories.MoveAsync(id, request));

    /// <summary>Soft delete by English name. If several categories share the name, pass parentId to pick one.</summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("by-name")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeactivateByName([FromQuery, Required] string nameEn, [FromQuery] int? parentId)
    {
        await categories.DeactivateByNameAsync(nameEn, parentId);
        return NoContent();
    }

    // Only admins may see inactive categories; for everyone else the flag is ignored.
    private bool CanSeeInactive(bool requested) => requested && User.IsInRole(Roles.Admin);
}