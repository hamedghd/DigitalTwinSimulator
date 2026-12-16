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

// Create or update the database when the app starts
var dbFactory = app.Services.GetRequiredService<IDbContextFactory<AppDbContext>>();
using (var db = dbFactory.CreateDbContext())
{
    db.Database.Migrate();
}
app.Run();
