namespace TaxApp.Application.Interfaces;

using TaxApp.Domain.Entities;

public interface IAppDbContext
{
    Microsoft.EntityFrameworkCore.DbSet<User> Users { get; }
    Microsoft.EntityFrameworkCore.DbSet<MonthlyRecord> MonthlyRecords { get; }
    Microsoft.EntityFrameworkCore.DbSet<Expense> Expenses { get; }
    Microsoft.EntityFrameworkCore.DbSet<Slip> Slips { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
