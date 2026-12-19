using Microsoft.AspNetCore.Mvc;
using ScrapX.DTOs;
using ScrapX.Services;

namespace ScrapX.Controllers;

[ApiController]
[Route("api/quality-grades")]
public class QualityGradesController(IQualityGradeService qualityGrades) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<QualityGradeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
        => Ok(await qualityGrades.GetAllAsync());
}