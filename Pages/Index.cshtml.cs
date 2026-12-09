using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShiftLedger.Data;
using ShiftLedger.Models;
using ShiftLedger.Services;

namespace ShiftLedger.Pages;

/// <summary>
/// Dashboard: overall earnings, best-paying app and the most recent shifts.
/// </summary>
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    public DashboardSummary Summary { get; private set; } = new();
    public IList<Shift> RecentShifts { get; private set; } = new List<Shift>();

    public async Task OnGetAsync()
    {
        var shifts = await _db.Shifts.AsNoTracking().ToListAsync();

        Summary = EarningsCalculator.Summarize(shifts);
        RecentShifts = shifts
            .OrderByDescending(s => s.Date)
            .ThenByDescending(s => s.Id)
            .Take(5)
            .ToList();
    }
}
