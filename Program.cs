using Microsoft.EntityFrameworkCore;
using ShiftLedger.Data;

var builder = WebApplication.CreateBuilder(args);

// ---- Services ----
builder.Services.AddRazorPages();

// SQLite database stored in a local file (shiftledger.db)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("ShiftLedger")
                      ?? "Data Source=shiftledger.db"));

var app = builder.Build();

// Create the database and tables on first run if they don't exist yet
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// ---- Middleware pipeline ----
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();