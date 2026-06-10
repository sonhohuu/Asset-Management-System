using System.Text.Json.Serialization;
using RookiePhase2.API;
using RookiePhase2.API.Extensions;
using RookiePhase2.Repositories;
using RookiePhase2.Repositories.Persistence.Data;
using RookiePhase2.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGenWithAuth();
builder.Services
    .AddRepositoriesLayer(builder.Configuration)
    .AddServicesLayer(builder.Configuration)
    .AddPresenter(builder.Configuration);
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddCorsPolicy(builder.Configuration);

var app = builder.Build();
// Configure Global Exception Handler
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
app.MapOpenApi();
app.UseSwaggerWithUi();
app.UseCors("Client");

app.UseDefaultFiles();
app.UseStaticFiles();
//await app.ApplyMigrations();

// await app.ApplyMigrations();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapFallbackToFile("index.html");
app.Run();
