using Microsoft.AspNetCore.Diagnostics;
using TotalFlights.DTOs;
using TotalFlights.Exceptions;
using TotalFlights.Interfaces;
using TotalFlights.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<ICalculate, CalculateService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
}

app.UseHttpsRedirection();

app.UseExceptionHandler(exceptionHandlerApp => 
{
    exceptionHandlerApp.Run(async context =>
    {
        var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
        var detail = exceptionHandlerPathFeature?.Error?.Message ?? "An internal server error occurred.";

        if (exceptionHandlerPathFeature?.Error is InvalidOperationException)
        {
            context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        }
        else if (exceptionHandlerPathFeature?.Error is FlightNotFoundException)
        {
            context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        }

        await Results.Problem(detail: detail, statusCode: context.Response.StatusCode).ExecuteAsync(context); 
    });
});

app.MapPost("/calculate", (List<ItemDTO> input, ICalculate calculateService) =>
{
    var result = calculateService.CalculatePath(input);
    
    return Results.Ok(result);
});

app.Run();