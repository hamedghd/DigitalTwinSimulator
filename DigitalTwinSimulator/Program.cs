using DigitalTwinSimulator.Components;
using DigitalTwinSimulator.Data;
using DigitalTwinSimulator.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddSingleton<SensorDataState>();
builder.Services.AddHostedService<MachineSimulatorService>();
builder.Services.Configure<SimulatorOptions>(
    builder.Configuration.GetSection("Simulator"));
// STEP 1 Learning:
// Add SignalR service to dependency injection container.
// Without this → hubs do not work.
builder.Services.AddSignalR();
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// STEP 1 Learning:
// Map realtime endpoint.
//
// Client later connects:
// /machinehub
app.MapHub<DigitalTwinSimulator.Hubs.MachineHub>("/machinehub");

app.Run();
