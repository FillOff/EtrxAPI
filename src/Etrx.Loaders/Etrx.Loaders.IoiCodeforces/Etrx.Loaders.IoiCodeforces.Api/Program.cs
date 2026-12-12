using Etrx.Loaders.IoiCodeforces.Api.Extensions;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilogLogging(builder.Configuration);

builder.Services
    .AddPresentation()
    .AddPersistence(builder.Configuration)
    .AddApplication(builder.Configuration)
    .AddExternalServices();

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

await app.RunAsync();
