using System.Text.Json.Serialization;
using Microsoft.AspNetCore.HostFiltering;
using MoodleHub.Api;
using MoodleHub.Api.Endpoints;
using MoodleHub.Core;
using MoodleHub.Core.Configuration;
using MoodleHub.Storage;
using Scalar.AspNetCore;

// The settings lie next to the program, wherever it is started from
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory,
});

// The API has no authentication, so loopback is fixed in code and ASPNETCORE_URLS cannot widen it
builder.WebHost.ConfigureKestrel(kestrel => kestrel.ListenLocalhost(builder.Configuration.GetValue("Port", 5180)));

// Stops DNS rebinding: a website whose name resolves to 127.0.0.1 still sends its own Host header
builder.Services.Configure<HostFilteringOptions>(o =>
{
    o.AllowedHosts = ["localhost", "127.0.0.1", "[::1]"];
    o.AllowEmptyHosts = false;
});

builder.Services.AddMoodleHubCore();
builder.Services.AddOptions<MoodleOptions>().BindConfiguration(MoodleOptions.SectionName).ValidateOnStart();
builder.Services.AddMoodleHubStorage(builder.Configuration["DataDirectory"]);
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapOpenApi();
app.MapScalarApiReference(o => o
    .WithTitle("MoodleHub")
    .DisableAgent()
    .DisableMcp()
    .DisableTelemetry()
    .DisableDefaultFonts());
app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();

app.MapInstanceEndpoints();
app.MapHubEndpoints();

app.Run();
