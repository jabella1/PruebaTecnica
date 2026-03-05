using System.Text.Json;
using Ardalis.GuardClauses;
using Carter;
using DotNetEnv;
using Microsoft.AspNetCore.Diagnostics;
using PruebaTW;
using PruebaTW.Domain.Options;
using PruebaTW.Domain.Validations;

var builder = WebApplication.CreateBuilder(args);


var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown";

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

Env.Load();

var configuration = builder.Configuration
    .AddEnvironmentVariables()
    .Build();
var connectionString = configuration.GetValue<string>(AppSettings.SectionKey) ?? throw new Exception("CONNECTIONSTRING is not set");
builder.Services.Configure<AppSettings>(appSettings =>
{
    appSettings.ConnectionString = connectionString!;
});

builder.Services.AddPruebaTecnicaServices(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler(app =>
{
   app.Run(async context =>
   {
       context.Response.ContentType = "application/json";
         var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>()?.Error;
         if (exceptionHandlerPathFeature is NotFoundException)
         {
             context.Response.StatusCode = 404;
         }
         else if (exceptionHandlerPathFeature is ConflictException)
         {
             context.Response.StatusCode = 409;
         }
         else
         {
             context.Response.StatusCode = 500;
         }
         var result = JsonSerializer.Serialize(new
         {
             error = exceptionHandlerPathFeature?.Message
         });
         await context.Response.WriteAsync(result);
   }); 
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Prueba tecnica API");
        c.DocumentTitle = "PruebaTecnica.API";
        c.DefaultModelsExpandDepth(-1);
        c.DisplayOperationId();
        c.DisplayRequestDuration();
    });
}

app.UseCors("AllowAll");
app.UseRouting();

app.MapCarter();

app.UseHttpsRedirection();

app.Run();