using RookiePhase2.API;
using RookiePhase2.API.Extensions;
using RookiePhase2.Repositories;
using RookiePhase2.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGenWithAuth();
builder.Services
    .AddRepositoriesLayer(builder.Configuration)
    .AddServicesLayer(builder.Configuration)
    .AddPresenter(builder.Configuration);
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerWithUi();
}
app.MapOpenApi();
app.UseSwaggerWithUi();
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseHttpsRedirection();

app.MapControllers();
app.Run();
