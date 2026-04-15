using MedSchedule.Api.Middleware;
using MedSchedule.Domain.Scheduling.Repositories;
using MedSchedule.Infrastructure.Persistence;
using MedSchedule.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.Http;
using Wolverine.Postgresql;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((ctx, _, config) =>
        config.ReadFrom.Configuration(ctx.Configuration));

    var connectionString = builder.Configuration.GetConnectionString("MedScheduleContext");

    // ── EF Core ──────────────────────────────────────────────────────
    builder.Services.AddDbContext<MedScheduleDbContext>(opts =>
        opts.UseNpgsql(connectionString)
            .UseCamelCaseNamingConvention());

    // ── Repositórios ─────────────────────────────────────────────────
    builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
    builder.Services.AddScoped<IDoctorScheduleRepository, DoctorScheduleRepository>();

    

    // ── Wolverine ────────────────────────────────────────────────────
    builder.Host.UseWolverine(opts =>
    {
        // Outbox nativo — garante entrega dos domain events mesmo se o broker cair
        opts.PersistMessagesWithPostgresql(connectionString, schemaName: "wolverine");

        // Wolverine commita DbContext + outbox na mesma transação
        opts.UseEntityFrameworkCoreTransactions();

        opts.Discovery.IncludeAssembly(
            typeof(MedSchedule.Application.Scheduling.Handlers.ScheduleAppointmentHandler).Assembly);

        opts.Policies.AutoApplyTransactions();
        opts.Policies.UseDurableLocalQueues();
    });

    // ── API ──────────────────────────────────────────────────────────
    builder.Services.AddOpenApi();
    builder.Services.AddWolverineHttp();

    var app = builder.Build();    

    app.UseMiddleware<DomainExceptionMiddleware>();
    app.UseSerilogRequestLogging();

    if (app.Environment.IsDevelopment())
    {
        using var migrationScope = app.Services.CreateScope();
        var dbContext = migrationScope.ServiceProvider.GetRequiredService<MedScheduleDbContext>();
        dbContext.Database.Migrate();

        app.MapOpenApi();
        app.MapScalarApiReference();
    }

    app.MapWolverineEndpoints();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Aplicação encerrada inesperadamente");
}
finally
{
    Log.CloseAndFlush();
}