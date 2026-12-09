using Microsoft.EntityFrameworkCore;
using ShiftLedger.Models;

namespace ShiftLedger.Data;

/// <summary>
/// Connects the app to the SQLite database.
/// Each DbSet becomes a table.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Shift> Shifts => Set<Shift>();
}