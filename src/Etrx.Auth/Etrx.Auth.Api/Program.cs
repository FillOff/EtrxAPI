using Etrx.Auth.Api.Extensions;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.AddSerilog();

builder.Services
    .AddPresentation()
    .AddApplication()
    .AddPersistence(builder.Configuration)
    .AddRedisCache(builder.Configuration)
    .AddDlApi(builder.Configuration)
    .AddCoreApi(builder.Configuration)
    .AddJwtAuthentication(builder.Configuration);

var app = builder.Build();

app.UseForwardedHeaders();
app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
