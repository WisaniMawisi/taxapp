using Microsoft.EntityFrameworkCore;
using TaxApp.Application.Interfaces;
using TaxApp.Domain.Entities;

namespace TaxApp.Infrastructure.Data;

public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<MonthlyRecord> MonthlyRecords => Set<MonthlyRecord>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Slip> Slips => Set<Slip>();

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => base.SaveChangesAsync(ct);

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Email).IsUnique();
            e.HasIndex(x => x.GoogleId);
            e.Property(x => x.Email).HasMaxLength(255).IsRequired();
            e.Property(x => x.FullName).HasMaxLength(255).IsRequired();
        });

        b.Entity<MonthlyRecord>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.UserId, x.Year, x.Month }).IsUnique();
            e.Property(x => x.Income).HasPrecision(18, 2);
            e.Property(x => x.TaxPaid).HasPrecision(18, 2);
            e.HasOne(x => x.User).WithMany(u => u.MonthlyRecords).HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Expense>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.UserId);
            e.HasIndex(x => x.Date);
            e.Property(x => x.Amount).HasPrecision(18, 2);
            e.Property(x => x.Vendor).HasMaxLength(255);
            e.Property(x => x.Notes).HasMaxLength(1000);
            e.HasOne(x => x.User).WithMany(u => u.Expenses).HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Slip).WithOne(s => s.Expense!).HasForeignKey<Expense>(x => x.SlipId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        b.Entity<Slip>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.UserId);
            e.Property(x => x.FilePath).HasMaxLength(1000).IsRequired();
            e.Property(x => x.OriginalFileName).HasMaxLength(500);
            e.Property(x => x.ContentType).HasMaxLength(100);
            e.Property(x => x.ExtractedAmount).HasPrecision(18, 2);
            e.Property(x => x.ExtractedVendor).HasMaxLength(255);
            e.Property(x => x.RawOcrText).HasColumnType("nvarchar(max)");
            e.HasOne(x => x.User).WithMany(u => u.Slips).HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        base.OnModelCreating(b);
    }
}
