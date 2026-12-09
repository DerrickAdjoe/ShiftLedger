using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShiftLedger.Data;
using ShiftLedger.Models;

namespace ShiftLedger.Pages.Shifts;

/// <summary>
/// Lists every logged shift, newest first.
/// </summary>
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    public IList<Shift> Shifts { get; private set; } = new List<Shift>();

    public async Task OnGetAsync()
    {
        Shifts = await _db.Shifts
            .OrderByDescending(s => s.Date)
            .ThenByDescending(s => s.Id)
            .AsNoTracking()
            .ToListAsync();
    }
}
