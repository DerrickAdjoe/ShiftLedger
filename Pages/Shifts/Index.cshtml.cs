using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShiftLedger.Data;
using ShiftLedger.Models;
using ShiftLedger.Services;

namespace ShiftLedger.Pages.Shifts;

/// <summary>
/// Lists logged shifts, newest first, with an optional filter by app.
/// </summary>
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    /// <summary>App chosen in the filter dropdown (from the query string, e.g. ?AppFilter=Roadie).</summary>
    [BindProperty(SupportsGet = true)]
    public string? AppFilter { get; set; }

    public IList<Shift> Shifts { get; private set; } = new List<Shift>();

    /// <summary>Totals for the shifts currently shown.</summary>
    public DashboardSummary Totals { get; private set; } = new();

    public async Task OnGetAsync()
    {
        var query = _db.Shifts.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(AppFilter))
        {
            query = query.Where(s => s.App == AppFilter);
        }

        Shifts = await query
            .OrderByDescending(s => s.Date)
            .ThenByDescending(s => s.Id)
            .ToListAsync();

        Totals = EarningsCalculator.Summarize(Shifts);
    }
}
