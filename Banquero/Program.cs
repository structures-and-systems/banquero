using System.Text.Json.Serialization;

using Banquero.Models;
using Banquero.Simulation;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddSingleton<SimulationService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/simulation", (SimulationService simulation) => simulation.GetSnapshot());
app.MapPut("/api/simulation/controls", UpdateControls);
app.MapPost("/api/simulation/month", (SimulationService simulation) => simulation.Advance(1));
app.MapPost("/api/simulation/year", (SimulationService simulation) => simulation.Advance(12));
app.MapPost("/api/simulation/reset", (SimulationService simulation) => simulation.Reset());
app.MapFallbackToFile("index.html");

app.Run();

static IResult UpdateControls(SimulationControls controls, SimulationService simulation)
{
    if (!SimulationControls.IsValid(controls))
    {
        return Results.BadRequest("Interest rate must be between 0 and 30, and economic stress between 0 and 100.");
    }

    return Results.Ok(simulation.UpdateControls(controls));
}
