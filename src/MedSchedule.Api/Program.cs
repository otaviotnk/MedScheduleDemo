using MedSchedule.Api.Middleware;
using MedSchedule.Application.Auth;
using MedSchedule.Domain.Scheduling.Repositories;
using MedSchedule.Infrastructure.Identity;
using MedSchedule.Infrastructure.Persistence;
using MedSchedule.Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Serilog;
using System.Text;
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
    var identityConnectionString = builder.Configuration.GetConnectionString("IdentityConnection");

    // ── EF Core ──────────────────────────────────────────────────────
    builder.Services.AddDbContext<MedScheduleDbContext>(opts =>
        opts.UseNpgsql(connectionString)
            .UseCamelCaseNamingConvention());

    builder.Services.AddDbContext<IdentityDbContext>(opts =>
        opts.UseNpgsql(identityConnectionString)
            .UseCamelCaseNamingConvention());

    builder.Services
        .AddIdentity<ApplicationUser, IdentityRole>()
        .AddEntityFrameworkStores<IdentityDbContext>()
        .AddDefaultTokenProviders();

    // ── Repositórios ─────────────────────────────────────────────────
    builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
    builder.Services.AddScoped<IDoctorScheduleRepository, DoctorScheduleRepository>();
    builder.Services.AddScoped<IAuthRepository, AuthRepository>();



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

    builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = "medschedule",
            ValidAudience = "medschedule",

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("SUA_CHAVE_SUPER_SECRETA"))
        };
    });

    builder.Services.AddAuthorization();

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

    app.UseAuthentication();
    app.UseAuthorization();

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