using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaxApp.Application.Interfaces;
using TaxApp.Shared.DTOs;

namespace TaxApp.API.Controllers;

[ApiController]
[Authorize]
[Route("api/expenses")]
public class ExpensesController : ApiControllerBase
{
    private readonly IExpenseService _svc;
    public ExpensesController(IExpenseService svc) => _svc = svc;

    [HttpPost]
    public async Task<ActionResult<ExpenseDto>> Create(CreateExpenseRequest r, CancellationToken ct) =>
        Ok(await _svc.CreateAsync(CurrentUserId, r, ct));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ExpenseDto>> Update(Guid id, UpdateExpenseRequest r, CancellationToken ct) =>
        Ok(await _svc.UpdateAsync(CurrentUserId, id, r, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _svc.DeleteAsync(CurrentUserId, id, ct);
        return NoContent();
    }

    [HttpGet]
    public async Task<ActionResult<List<ExpenseDto>>> List([FromQuery] int? year, [FromQuery] int? month, CancellationToken ct) =>
        Ok(await _svc.GetAllAsync(CurrentUserId, year, month, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ExpenseDto>> Get(Guid id, CancellationToken ct)
    {
        var e = await _svc.GetAsync(CurrentUserId, id, ct);
        return e is null ? NotFound() : Ok(e);
    }
}