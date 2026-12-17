# DigitalTwinSimulator

A Blazor Server application that simulates an industrial machine and presents
its sensor data in a live dashboard. A background service plays the role of the
machine, a shared state distributes the readings, and every reading is stored
in a SQLite database.

![Dashboard](DigitalTwinSimulator/wwwroot/Docs/Dashboard.png)

## Features

- **Machine simulator:** a background service produces a reading every 2 seconds
  (temperature, pressure, vibration, speed). Values change gradually, like on a
  real machine.
- **Live dashboard:** current values with range indicators and live charts of
  the last 60 readings, updated without a page refresh.
- **Machine status:** `Running`, `Warning` or `Fault`, derived from configurable
  limits for temperature and vibration.
- **Persistence:** every reading is saved to SQLite with Entity Framework Core.
- **Responsive UI:** a dark theme that adapts from desktop to phone.

## How it works

```
MachineSimulatorService  →  SensorDataState  →  MachineDashboard
   (creates readings)        (latest value,       (Blazor page, updates
         │                    last N readings,      on every change)
         │                    change event)
         └──────────────→  SQLite (EF Core)
```

1. `MachineSimulatorService` creates a reading at a fixed interval and decides the machine status.
2. `SensorDataState` is a singleton that holds the latest reading and a thread-safe history, and raises an event when new data arrives.
3. `MachineDashboard` subscribes to that event and re-renders. The charts are drawn as SVG by the reusable `SensorChart` component.
4. The simulator also saves each reading through `IDbContextFactory<AppDbContext>`.

## Tech stack

.NET 8 · Blazor Server · Entity Framework Core · SQLite · plain CSS (isolated styles and CSS variables)

## Getting started

Requirements: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

```bash
git clone https://github.com/hamedghd/DigitalTwinSimulator.git
cd DigitalTwinSimulator
dotnet run --project DigitalTwinSimulator
```

Open the URL shown in the console. The home page explains the project, and the
dashboard is at `/dashboard`. The SQLite database (`digitaltwin.db`) is created
automatically on the first start.

## Configuration

All simulator settings are in the `Simulator` section of `appsettings.json`:

| Setting | Meaning | Default |
|---|---|---|
| `IntervalSeconds` | Time between two readings | 2 |
| `HistorySize` | Number of readings kept for the charts | 60 |
| `MaxChangePercent` | Largest change per reading, as a percent of a sensor's range | 5 |
| `Temperature`, `Pressure`, `Vibration`, `Rpm` | `Min` and `Max` of each sensor | 20–100 °C, 1–10 bar, 0–5 mm/s, 1000–5000 rpm |
| `TemperatureWarning` / `TemperatureFault` | Limits for the machine status | 80 / 95 |
| `VibrationWarning` / `VibrationFault` | Limits for the machine status | 3.5 / 4.5 |

The database location is set in `ConnectionStrings:Default`.

## Project structure

```
DigitalTwinSimulator/
├── Components/      Pages (Home, MachineDashboard), layout, SensorChart component
├── Data/            AppDbContext
├── Migrations/      EF Core migrations
├── Models/          SensorData, MachineStatus
├── Services/        MachineSimulatorService, SensorDataState, SimulatorOptions
└── Program.cs       Service registration and app pipeline
```

## Ideas for extension

- Replace the simulator with real sensor data (for example via MQTT)
- A history page for the saved readings
- Start/stop control for the simulated machine