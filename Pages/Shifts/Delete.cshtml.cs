using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShiftLedger.Data;
using ShiftLedger.Models;

namespace ShiftLedger.Pages.Shifts;

/// <summary>
/// Shows a shift and asks the user to confirm before deleting it.
/// </summary>
public class DeleteModel : PageModel
{
    private readonly AppDbContext _db;

    public DeleteModel(AppDbContext db) => _db = db;

    public Shift Shift { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var shift = await _db.Shifts.FindAsync(id);
        if (shift is null)
        {
            return NotFound();
        }

        Shift = shift;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var shift = await _db.Shifts.FindAsync(id);
        if (shift is not null)
        {
            _db.Shifts.Remove(shift);
            await _db.SaveChangesAsync();
            TempData["Message"] = "Shift deleted.";
        }

        return RedirectToPage("Index");
    }
}
