# AirportManagement (.NET 8)

A ready-to-run solution for the TP AirportManagement workshops (Part 1 OOP + Part 2 LINQ, Delegates, Lambdas, Extension Methods).

## Solution Layout

```
AirportManagement.sln
AM.ApplicationCore/          (Class Library)
  ├─ Domain/
  │  ├─ PlaneType.cs
  │  ├─ Passenger.cs
  │  ├─ Staff.cs
  │  ├─ Traveller.cs
  │  ├─ Flight.cs
  │  ├─ Plane.cs
  │  └─ TestData.cs
  ├─ Interfaces/
  │  └─ IServicesFlight.cs
  └─ Services/
     ├─ ServicesFlight.cs
     └─ PassengerExtension.cs
AM.UI.Console/               (Console App)
  └─ Program.cs
```

## Requirements
- .NET SDK 8.0+
- Visual Studio Code (or Visual Studio 2022) recommended

## Quick Start

1) Open the solution folder in VS Code

2) Restore and build
```
# from solution root
dotnet build AirportManagement.sln -c Debug
```

3) Run the console app
```
cd AM.UI.Console
dotnet run
```

## What Program.cs Demonstrates
- Part 1 (OOP):
  - Domain classes creation
  - Overloads (CheckProfile), virtual/override (PassengerType)
  - Constructors (default, parameterized, initializer)
- Part 2 (LINQ & more):
  - GetFlightDate (FOR), GetFlightDatesv_2 (FOREACH)
  - GetFlights via switch filter
  - LINQ query syntax (dates, details, weekly count, averages)
  - OrderedDurationFlights
  - SeniorTravellers (IList<Traveller>) oldest first
  - Grouping by Destination
  - Delegates + Lambda tests
  - Extension method UpperFullName

## Expected Output (excerpt)
- Counts for programmed flights within 7 days from 2022-01-01
- Averages of EstimatedDuration by destination
- Grouped destinations and dates
- Delegate and lambda test outputs
- UpperFullName formatting example

## Troubleshooting
- If you see namespace errors, ensure AM.UI.Console references AM.ApplicationCore (already set in csproj).
- Ensure .NET 8 SDK is installed: `dotnet --info`.
- If your console does not print unicode box characters, that’s fine — messages should still show.
