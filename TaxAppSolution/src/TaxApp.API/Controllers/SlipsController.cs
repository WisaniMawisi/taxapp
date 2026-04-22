using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaxApp.Application.Interfaces;
using TaxApp.Shared.DTOs;

namespace TaxApp.API.Controllers;

[ApiController]
[Authorize]
[Route("api/slips")]
public class SlipsController : ApiControllerBase
{
    private readonly ISlipService _svc;
    public SlipsController(ISlipService svc) => _svc = svc;

    /// <summary>Upload a slip (image or PDF) WITHOUT OCR processing.</summary>
    [HttpPost]
    [RequestSizeLimit(20_000_000)]
    public async Task<ActionResult<SlipDto>> Upload(IFormFile file, CancellationToken ct)
    {
        if (file is null || file.Length == 0) return BadRequest("File required");
        await using var s = file.OpenReadStream();
        var dto = await _svc.UploadAsync(CurrentUserId, s, file.FileName, file.ContentType, ct);
        return Ok(dto);
    }

    /// <summary>Upload + run OCR + create an Expense automatically.</summary>
    [HttpPost("scan")]
    [RequestSizeLimit(20_000_000)]
    public async Task<ActionResult<ExpenseDto>> Scan(IFormFile file, CancellationToken ct)
    {
        if (file is null || file.Length == 0) return BadRequest("File required");
        await using var s = file.OpenReadStream();
        var expense = await _svc.ScanAndCreateExpenseAsync(CurrentUserId, s, file.FileName, file.ContentType, ct);
        return Ok(expense);
    }

    [HttpPost("{id:guid}/process")]
    public async Task<ActionResult<SlipDto>> Process(Guid id, CancellationToken ct) =>
        Ok(await _svc.ProcessOcrAsync(CurrentUserId, id, ct));

    [HttpGet]
    public async Task<ActionResult<List<SlipDto>>> List(CancellationToken ct) =>
        Ok(await _svc.GetAllAsync(CurrentUserId, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SlipDto>> Get(Guid id, CancellationToken ct)
    {
        var s = await _svc.GetAsync(CurrentUserId, id, ct);
        return s is null ? NotFound() : Ok(s);
    }

    [HttpGet("{id:guid}/file")]
    public async Task<IActionResult> Download(Guid id, CancellationToken ct)
    {
        var (stream, ct2, name) = await _svc.DownloadAsync(CurrentUserId, id, ct);
        return File(stream, string.IsNullOrEmpty(ct2) ? "application/octet-stream" : ct2, name);
    }
}