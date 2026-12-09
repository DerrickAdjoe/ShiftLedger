using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ShiftLedger.Data;

namespace ShiftLedger.Pages.Shifts;

/// <summary>
/// Downloads the shift log as a CSV file that opens in Excel or Google Sheets,
/// useful for taxes and mileage records. Respects the app filter if one is set.
/// </summary>
public class ExportModel : PageModel
{
    private readonly AppDbContext _db;

    public ExportModel(AppDbContext db) => _db = db;

    [BindProperty(SupportsGet = true)]
    public string? AppFilter { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var query = _db.Shifts.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(AppFilter))
        {
            query = query.Where(s => s.App == AppFilter);
        }

        var shifts = await query
            .OrderBy(s => s.Date)
            .ThenBy(s => s.Id)
            .ToListAsync();

        // Invariant culture keeps numbers as 12.50 (not 12,50) on every machine
        var inv = CultureInfo.InvariantCulture;
        var csv = new StringBuilder();
        csv.AppendLine("Date,App,Hours,Miles,Earnings,Tips,Gas cost,Total pay,Net pay,Net per hour");

        foreach (var s in shifts)
        {
            csv.AppendLine(string.Join(",",
                s.Date.ToString("yyyy-MM-dd", inv),
                Escape(s.App),
                s.HoursWorked.ToString(inv),
                s.Miles.ToString(inv),
                s.Earnings.ToString(inv),
                s.Tips.ToString(inv),
                s.GasCost.ToString(inv),
                s.TotalPay.ToString(inv),
                s.NetPay.ToString(inv),
                Math.Round(s.NetPerHour, 2).ToString(inv)));
        }

        var fileName = $"shiftledger-{DateTime.Today:yyyy-MM-dd}.csv";
        return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", fileName);
    }

    /// <summary>Wraps a value in quotes if it contains a comma or quote, as CSV requires.</summary>
    private static string Escape(string value) =>
        value.Contains(',') || value.Contains('"')
            ? $"\"{value.Replace("\"", "\"\"")}\""
            : value;
}
