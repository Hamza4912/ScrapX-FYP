using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScrapX.DTOs;
using ScrapX.Helpers;
using ScrapX.Services;

namespace ScrapX.Controllers;

[ApiController]
[Route("api/scrap-requests")]
[Authorize]
public class ScrapRequestsController(IScrapRequestService requests) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(typeof(ScrapRequestDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(CreateScrapRequestRequest request)
    {
        var created = await requests.CreateAsync(User.GetUserId(), request);
        return CreatedAtAction(nameof(GetById), new { requestId = created.RequestId }, created);
    }

    [HttpGet("mine")]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(typeof(List<ScrapRequestDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMine()
        => Ok(await requests.GetMineAsync(User.GetUserId()));

    [HttpGet("nearby")]
    [Authorize(Roles = "Shop")]
    [ProducesResponseType(typeof(List<ScrapRequestDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetNearby()
        => Ok(await requests.GetNearbyAsync(User.GetUserId()));

    [HttpGet("{requestId:int}")]
    [ProducesResponseType(typeof(ScrapRequestDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(int requestId)
        => Ok(await requests.GetByIdAsync(User.GetUserId(), requestId));

    [HttpPut("{requestId:int}")]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(typeof(ScrapRequestDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(int requestId, UpdateScrapRequestRequest request)
        => Ok(await requests.UpdateAsync(User.GetUserId(), requestId, request));

    [HttpPost("{requestId:int}/images")]
    [Authorize(Roles = "Customer")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ScrapRequestImageDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> AddImage(
        int requestId,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        var image = await requests.AddImageAsync(User.GetUserId(), requestId, file, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, image);
    }

    [HttpPost("{requestId:int}/cancel")]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Cancel(int requestId, CancelScrapRequestRequest request)
    {
        await requests.CancelAsync(User.GetUserId(), requestId, request);
        return NoContent();
    }

    [HttpPost("{requestId:int}/complete")]
    [ProducesResponseType(typeof(ScrapRequestDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Complete(int requestId, CompleteScrapRequestRequest request)
        => Ok(await requests.CompleteAsync(User.GetUserId(), requestId, request));

    [HttpPost("{requestId:int}/report")]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ReportIssue(int requestId, ReportScrapRequestIssueRequest request)
    {
        await requests.ReportIssueAsync(User.GetUserId(), requestId, request);
        return NoContent();
    }

    [HttpPost("{requestId:int}/rating")]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(typeof(RatingDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Rate(int requestId, CreateRatingRequest request)
        => StatusCode(StatusCodes.Status201Created,
            await requests.RateAsync(User.GetUserId(), requestId, request));

    [HttpGet("{requestId:int}/interests")]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(typeof(List<RequestInterestDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetInterests(int requestId)
        => Ok(await requests.GetInterestsAsync(User.GetUserId(), requestId));

    [HttpPost("{requestId:int}/interests/{interestId:int}/accept")]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(typeof(ScrapRequestDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> AcceptInterest(int requestId, int interestId)
        => Ok(await requests.AcceptInterestAsync(User.GetUserId(), requestId, interestId));

    [HttpPost("{requestId:int}/interest")]
    [Authorize(Roles = "Shop")]
    [ProducesResponseType(typeof(RequestInterestDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> ShowInterest(int requestId, ShowInterestRequest request)
    {
        var interest = await requests.ShowInterestAsync(User.GetUserId(), requestId, request);
        return StatusCode(StatusCodes.Status201Created, interest);
    }
}
