using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaxApp.Application.Interfaces;
using TaxApp.Shared.DTOs;

namespace TaxApp.API.Controllers;

[ApiController]
[Authorize]
[Route("api/income")]
public class IncomeController : ApiControllerBase
{
    private readonly IIncomeService _svc;

    public IncomeController(IIncomeService svc) => _svc = svc;

    [HttpPost]
    public async Task<ActionResult<MonthlyRecordDto>> Upsert(MonthlyRecordRequest r, CancellationToken ct) =>
        Ok(await _svc.UpsertAsync(CurrentUserId, r, ct));

    [HttpGet]
    public async Task<ActionResult<List<MonthlyRecordDto>>> List([FromQuery] int? year, CancellationToken ct) =>
        Ok(await _svc.GetAllAsync(CurrentUserId, year, ct));

    [HttpGet("{year:int}/{month:int}")]
    public async Task<ActionResult<MonthlyRecordDto?>> Get(int year, int month, CancellationToken ct)
    {
        var r = await _svc.GetAsync(CurrentUserId, year, month, ct);
        return r is null ? NotFound() : Ok(r);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _svc.DeleteAsync(CurrentUserId, id, ct);
        return NoContent();
    }
}