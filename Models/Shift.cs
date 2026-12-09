using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShiftLedger.Models;

/// <summary>
/// One work shift logged by a gig driver.
/// Stores what was earned and spent, and calculates net pay automatically.
/// </summary>
public class Shift
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    [Display(Name = "App")]
    public string App { get; set; } = string.Empty;   // e.g. Instacart, Roadie, Amazon Flex

    [Required, DataType(DataType.Date)]
    public DateTime Date { get; set; } = DateTime.Today;

    [Range(0.25, 24, ErrorMessage = "Hours must be between 0.25 and 24.")]
    [Display(Name = "Hours worked")]
    public decimal HoursWorked { get; set; }

    [Range(0, 2000, ErrorMessage = "Miles must be between 0 and 2,000.")]
    public decimal Miles { get; set; }

    [Range(0, 1000), DataType(DataType.Currency)]
    [Display(Name = "Gas cost")]
    public decimal GasCost { get; set; }

    [Range(0, 5000), DataType(DataType.Currency)]
    [Display(Name = "Base earnings")]
    public decimal Earnings { get; set; }

    [Range(0, 5000), DataType(DataType.Currency)]
    public decimal Tips { get; set; }

    // ----- Calculated values (not stored in the database) -----

    /// <summary>Base earnings plus tips.</summary>
    [NotMapped, DataType(DataType.Currency), Display(Name = "Total pay")]
    public decimal TotalPay => Earnings + Tips;

    /// <summary>What the driver actually keeps after gas.</summary>
    [NotMapped, DataType(DataType.Currency), Display(Name = "Net pay")]
    public decimal NetPay => TotalPay - GasCost;

    /// <summary>Net pay per hour; 0 if no hours were entered.</summary>
    [NotMapped, DataType(DataType.Currency), Display(Name = "Net $/hr")]
    public decimal NetPerHour => HoursWorked > 0 ? NetPay / HoursWorked : 0;
}