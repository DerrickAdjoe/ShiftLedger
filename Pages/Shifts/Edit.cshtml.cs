using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShiftLedger.Data;
using ShiftLedger.Models;

namespace ShiftLedger.Pages.Shifts;

/// <summary>
/// Loads an existing shift into the form and saves changes to it.
/// </summary>
public class EditModel : PageModel
{
    private readonly AppDbContext _db;

    public EditModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Shift Shift { get; set; } = new();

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

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _db.Attach(Shift).State = EntityState.Modified;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // The shift was deleted by someone else while this form was open
            if (!await _db.Shifts.AnyAsync(s => s.Id == Shift.Id))
            {
                return NotFound();
            }
            throw;
        }

        TempData["Message"] = "Shift updated.";
        return RedirectToPage("Index");
    }
}
