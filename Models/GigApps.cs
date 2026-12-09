namespace ShiftLedger.Models;

/// <summary>
/// The gig apps a driver can choose from when logging a shift.
/// Kept in one place so the form dropdown and any filters stay in sync.
/// </summary>
public static class GigApps
{
    public static readonly string[] All =
    {
        "Instacart",
        "Roadie",
        "Amazon Flex",
        "DoorDash",
        "Uber Eats",
        "Walmart Spark",
        "Grubhub",
        "Other"
    };
}
