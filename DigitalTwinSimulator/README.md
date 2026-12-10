# DigitalTwinSimulator

A small Blazor Server app that simulates a machine and shows its sensor
data live in the browser.

I started this project to learn Blazor and to get a better feel for what a
"digital twin" actually is. Right now it's an early prototype: a
background service generates fake readings (temperature, pressure,
vibration, RPM) every two seconds, and a dashboard updates in real time.

## What works
- Background simulator producing sensor data
- Live dashboard at `/dashboard`

## What I'm working on next
- Charts and a short history of readings
- More realistic simulated data
- Machine status and alerts
- Saving data to a database

## Run it
You need the .NET 8 SDK.

    dotnet run --project DigitalTwinSimulator

Then open the URL shown in the console and go to `/dashboard`.