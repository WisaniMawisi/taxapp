using TaxApp.Domain.Entities;

namespace TaxApp.Shared.DTOs;

public record CreateExpenseRequest(
    decimal Amount,
    ExpenseCategory Category,
    string? Vendor,
    string? Notes,
    DateTime Date,
    Guid? SlipId);

public record UpdateExpenseRequest(
    decimal Amount,
    ExpenseCategory Category,
    string? Vendor,
    string? Notes,
    DateTime Date);

public record ExpenseDto(
    Guid Id,
    decimal Amount,
    ExpenseCategory Category,
    string? Vendor,
    string? Notes,
    DateTime Date,
    ExpenseSource Source,
    Guid? SlipId);
