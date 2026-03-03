
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LoanPilot.Infrastructure;
using LoanPilot.Domain.Entities;

namespace LoanPilot.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private readonly LoanPilotDbContext _context;

    public LoansController(LoanPilotDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Create(LoanApplication loan)
    {
        _context.LoanApplications.Add(loan);
        await _context.SaveChangesAsync();
        return Ok(loan);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var loans = await _context.LoanApplications.ToListAsync();
        return Ok(loans);
    }
}
