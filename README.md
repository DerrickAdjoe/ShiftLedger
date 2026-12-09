# ShiftLedger

**A web app that shows gig drivers what their work really pays.**

Gig drivers often work several apps at once (Instacart, Roadie, Amazon Flex, DoorDash and others). Each app reports its own earnings, but none of them shows what the driver actually keeps after gas, or which app pays best per hour. ShiftLedger brings every shift into one place, subtracts gas costs, and ranks the apps by real net pay per hour.

Built with **ASP.NET Core Razor Pages, C#, Entity Framework Core and SQLite** as the capstone project for CIT-250 at Central Ohio Technical College.

![Dashboard](docs/screenshots/dashboard.png)

## Features

- **Log shifts** for any gig app: date, hours, miles, gas cost, base earnings and tips
- **Edit and delete** shifts, with a confirmation step before deleting
- **Automatic calculations** for total pay, net pay (after gas) and net pay per hour
- **Dashboard** with net earnings, net per hour, net per mile and the best-paying app
- **App ranking** that compares net $/hr across every app the driver uses
- **Filter** the shift list by app, with a totals row for the shifts shown
- **Export to CSV** for taxes and mileage records (opens in Excel or Google Sheets)
- **Form validation** with clear error messages (required app, sensible ranges)
- **Responsive design** that works on phones and desktops

## Screenshots

| Dashboard | Shift list |
| --- | --- |
| ![Dashboard](docs/screenshots/dashboard.png) | ![Shift list](docs/screenshots/shifts.png) |

| Add a shift | Delete confirmation |
| --- | --- |
| ![Add a shift](docs/screenshots/add-shift.png) | ![Delete confirmation](docs/screenshots/delete.png) |

## Tech stack

| Layer | Technology |
| --- | --- |
| Framework | ASP.NET Core Razor Pages (.NET 10) |
| Language | C# |
| Data access | Entity Framework Core 10 |
| Database | SQLite (local file) |
| UI | Bootstrap 5, custom CSS |
| Version control | Git and GitHub |

## Getting started

**Requirements:** the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/DerrickAdjoe/ShiftLedger.git
cd ShiftLedger
dotnet run
```

Then open **http://localhost:5288** in a browser. The SQLite database (`shiftledger.db`) is created automatically on the first run, so no setup is needed.

## Project structure

```
ShiftLedger/
├── Data/
│   └── AppDbContext.cs          # EF Core database context (Shifts table)
├── Models/
│   ├── Shift.cs                 # Shift entity, validation rules and calculated pay
│   └── GigApps.cs               # List of supported gig apps
├── Services/
│   └── EarningsCalculator.cs    # Totals, per-app summaries and rankings
├── Pages/
│   ├── Index.cshtml             # Dashboard
│   ├── Shifts/                  # List, Create, Edit, Delete, Export pages + shared form
│   └── Shared/_Layout.cshtml    # Navigation and page layout
├── wwwroot/css/site.css         # Custom styles
└── Program.cs                   # Services, database setup and request pipeline
```

## How it works

- **Net pay** = base earnings + tips − gas cost
- **Net per hour** = net pay ÷ hours worked
- **Net per mile** = total net pay ÷ total miles
- Apps are ranked by net per hour across all of their shifts.

All calculations live in `EarningsCalculator`, separate from the pages, so the logic is easy to read and test. Totals are calculated in C# rather than in SQL because SQLite does not support summing `decimal` values.

## Future improvements

- User accounts so several drivers can keep separate logs
- Weekly and monthly views with charts over time
- Import earnings directly from gig app statements

## Author

**Derrick Adjoe**
GitHub: [@DerrickAdjoe](https://github.com/DerrickAdjoe)
