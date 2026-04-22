using HollowCrescentPrism;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// Bind to the port provided by the hosting platform (Render sets PORT).
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
app.Urls.Add($"http://0.0.0.0:{port}");

app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();

// API endpoint: calculates the volume of a hollow crescent prism.
app.MapPost("/api/calculate", (CrescentInput input) =>
{
    var result = VolumeCalculator.Calculate(input);
    return Results.Ok(result);
});

app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

app.Run();
