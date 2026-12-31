using FluentValidation;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Scalar.AspNetCore;
using Serilog;
using TreasurySettlement.Application;
using TreasurySettlement.Application.Contracts;
using TreasurySettlement.Application.Services;
using TreasurySettlement.Domain.Exceptions;
using TreasurySettlement.Infrastructure;
using TreasurySettlement.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration).ReadFrom.Services(services).WriteTo.Console());

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddOpenApi();
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("treasury-settlement"))
    .WithTracing(tracing => tracing.AddAspNetCoreInstrumentation())
    .WithMetrics(metrics => metrics.AddAspNetCoreInstrumentation());

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TreasurySettlementDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.UseSerilogRequestLogging();
app.MapOpenApi();
app.MapScalarApiReference();

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (ValidationException ex)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new { errors = ex.Errors.Select(e => e.ErrorMessage) });
    }
    catch (DomainException ex)
    {
        context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        await context.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
});

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "treasury-settlement" }));

app.MapPost("/settlement/batches", async (OpenBatchRequest request, SettlementAppService service, CancellationToken ct) =>
{
    var created = await service.OpenAsync(request, ct);
    return Results.Created($"/settlement/batches/{created.Id}", created);
});

app.MapGet("/settlement/batches/{id:guid}", async (Guid id, SettlementAppService service, CancellationToken ct) =>
    Results.Ok(await service.GetAsync(id, ct)));

app.MapPost("/settlement/batches/{id:guid}/instructions", async (Guid id, AddInstructionRequest request, SettlementAppService service, CancellationToken ct) =>
    Results.Ok(await service.AddInstructionAsync(id, request, ct)));

app.MapPost("/settlement/batches/{id:guid}/close", async (Guid id, SettlementAppService service, CancellationToken ct) =>
    Results.Ok(await service.CloseAsync(id, ct)));

app.MapPost("/settlement/batches/{id:guid}/settle", async (Guid id, SettlementAppService service, CancellationToken ct) =>
    Results.Ok(await service.SettleAsync(id, ct)));

app.MapPost("/settlement/outbox/dispatch", async (OutboxDispatcher dispatcher, CancellationToken ct) =>
    Results.Ok(new { published = await dispatcher.DispatchPendingAsync(ct) }));

app.Run();

public partial class Program;
