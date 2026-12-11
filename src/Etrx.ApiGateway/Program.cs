using Etrx.ApiGateway.Extensions;
using Etrx.ApiGateway.Middlewares;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

builder.Host.AddSerilog();

builder.Services.AddSessionRevocation(builder.Configuration);
builder.Services.AddOcelot(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseRouting();
app.UseCors();
app.UseMiddleware<RevokedSessionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference(options =>
    {
        options.Title = "Etrx API Gateway";
        options.AddServer("/");
        options.AddDocument("auth", "Auth Service", "/openapi/auth.json");
        options.AddDocument("core", "Core Service", "/openapi/core.json");
    });

    app.MapGet("/", () => Results.Redirect("/scalar"));
}

app.MapWhen(ctx => ctx.GetEndpoint() is null, ocelotApp =>
{
    ocelotApp.UseOcelot().GetAwaiter().GetResult();
});

app.Run();
