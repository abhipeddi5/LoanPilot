using System;
namespace LoanPilot.Domain.Entities;

public class LoanApplication
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ApplicantName { get; set; } = string.Empty;
    public decimal Income { get; set; }
    public decimal LoanAmount { get; set; }
    public string Status { get; set; } = "Draft";
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}
