using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaxApp.Application.Interfaces;
using TaxApp.Shared.DTOs;

namespace TaxApp.API.Controllers;

[ApiController]
[Authorize]
[Route("api/tax")]
public class TaxController : ApiControllerBase
{
    private readonly ITaxService _svc;
    public TaxController(ITaxService svc) => _svc = svc;

    [HttpGet("summary/{year:int}")]
    public async Task<ActionResult<TaxSummaryDto>> Summary(int year, CancellationToken ct) =>
        Ok(await _svc.GetAnnualSummaryAsync(CurrentUserId, year, ct));

    [HttpGet("estimate/monthly")]
    public ActionResult<decimal> MonthlyEstimate([FromQuery] decimal monthlyIncome) =>
        Ok(_svc.CalculateMonthlyEstimate(monthlyIncome));

    [HttpGet("estimate/annual")]
    public ActionResult<decimal> AnnualEstimate([FromQuery] decimal taxableIncome) =>
        Ok(_svc.CalculateAnnualTax(taxableIncome));
}