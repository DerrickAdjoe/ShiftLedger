using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShiftLedger.Data;
using ShiftLedger.Models;

namespace ShiftLedger.Pages.Shifts;

/// <summary>
/// Adds a new shift after validating the form.
/// </summary>
public class CreateModel : PageModel
{
    private readonly AppDbContext _db;

    public CreateModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Shift Shift { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Show the form again with error messages if anything is invalid
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _db.Shifts.Add(Shift);
        await _db.SaveChangesAsync();

        TempData["Message"] = "Shift added.";
        return RedirectToPage("Index");
    }
}
