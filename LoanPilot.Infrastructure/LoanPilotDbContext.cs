
using Microsoft.EntityFrameworkCore;
using LoanPilot.Domain.Entities;

namespace LoanPilot.Infrastructure;

public class LoanPilotDbContext : DbContext
{
    public LoanPilotDbContext(DbContextOptions<LoanPilotDbContext> options) : base(options) { }

    public DbSet<LoanApplication> LoanApplications => Set<LoanApplication>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LoanApplication>().HasKey(x => x.Id);
        modelBuilder.Entity<LoanApplication>().Property(x => x.ApplicantName).IsRequired().HasMaxLength(200);
    }
}
