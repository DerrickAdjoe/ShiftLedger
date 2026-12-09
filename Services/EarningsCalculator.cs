using ShiftLedger.Models;

namespace ShiftLedger.Services;

/// <summary>Totals for one gig app across all of its shifts.</summary>
public record AppSummary(string App, int ShiftCount, decimal Hours, decimal NetPay)
{
    /// <summary>Net pay per hour for this app; 0 if no hours.</summary>
    public decimal NetPerHour => Hours > 0 ? NetPay / Hours : 0;
}

/// <summary>Overall totals shown on the dashboard.</summary>
public class DashboardSummary
{
    public int ShiftCount { get; init; }
    public decimal TotalHours { get; init; }
    public decimal TotalMiles { get; init; }
    public decimal TotalGas { get; init; }
    public decimal TotalPay { get; init; }
    public decimal TotalNet { get; init; }

    public decimal NetPerHour => TotalHours > 0 ? TotalNet / TotalHours : 0;
    public decimal NetPerMile => TotalMiles > 0 ? TotalNet / TotalMiles : 0;

    /// <summary>Apps ranked from best to worst net $/hour.</summary>
    public IReadOnlyList<AppSummary> ByApp { get; init; } = Array.Empty<AppSummary>();

    /// <summary>The app with the highest net $/hour, or null if no shifts.</summary>
    public AppSummary? BestApp => ByApp.FirstOrDefault();
}

/// <summary>
/// Pure calculation logic, kept out of the pages so it is easy to read and test.
/// Totals are worked out in memory because SQLite cannot sum decimal columns.
/// </summary>
public static class EarningsCalculator
{
    public static DashboardSummary Summarize(IEnumerable<Shift> shifts)
    {
        var list = shifts.ToList();

        var byApp = list
            .GroupBy(s => s.App)
            .Select(g => new AppSummary(
                g.Key,
                g.Count(),
                g.Sum(s => s.HoursWorked),
                g.Sum(s => s.NetPay)))
            .OrderByDescending(a => a.NetPerHour)
            .ToList();

        return new DashboardSummary
        {
            ShiftCount = list.Count,
            TotalHours = list.Sum(s => s.HoursWorked),
            TotalMiles = list.Sum(s => s.Miles),
            TotalGas = list.Sum(s => s.GasCost),
            TotalPay = list.Sum(s => s.TotalPay),
            TotalNet = list.Sum(s => s.NetPay),
            ByApp = byApp
        };
    }
}
