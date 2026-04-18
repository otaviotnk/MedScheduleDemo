using MedSchedule.Api.Auth;
using MedSchedule.Api.Middleware;
using MedSchedule.Application.Auth;
using MedSchedule.Domain.AnimalBreeds.Repositories;
using MedSchedule.Domain.Doctors.Repositories;
using MedSchedule.Domain.Guardians.Repositories;
using MedSchedule.Domain.Patients.Repositories;
using MedSchedule.Domain.Scheduling.Repositories;
using MedSchedule.Infrastructure.Auth;
using MedSchedule.Infrastructure.Identity;
using MedSchedule.Infrastructure.Persistence;
using MedSchedule.Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Identity;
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
    var identityConnectionString = builder.Configuration.GetConnectionString("IdentityConnection");

    builder.Services.AddDbContext<MedScheduleDbContext>(opts =>
        opts.UseNpgsql(connectionString));

    builder.Services.AddDbContext<IdentityDbContext>(opts =>
        opts.UseNpgsql(identityConnectionString));

    builder.Services
        .AddIdentityCore<ApplicationUser>()
        .AddRoles<IdentityRole>()
        .AddSignInManager()
        .AddEntityFrameworkStores<IdentityDbContext>()
        .AddDefaultTokenProviders();

    builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
    builder.Services.AddScoped<IDoctorScheduleRepository, DoctorScheduleRepository>();
    builder.Services.AddScoped<IAuthRepository, AuthRepository>();
    builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
    builder.Services.AddScoped<IPatientRepository, PatientRepository>();
    builder.Services.AddScoped<IAnimalBreedRepository, AnimalBreedRepository>();
    builder.Services.AddScoped<IGuardianRepository, GuardianRepository>();

    builder.Services.AddScoped<ITokenService, TokenService>();
    builder.Services.AddScoped<IProfileResolver, DoctorProfileResolver>();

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

    builder.Services.AddOpenApi();
    builder.Services.AddWolverineHttp();

    builder.Services.AddCors(options =>
    {
        options.AddDefaultPolicy(builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
    });

    if (builder.Environment.IsDevelopment())
    {
        builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);
    }

    AuthConfiguration.AddAuthConfiguration(builder.Services, builder.Configuration);

    var app = builder.Build();

    app.UseMiddleware<DomainExceptionMiddleware>();
    app.UseSerilogRequestLogging();
    app.UseCors();

    using var contextScope = app.Services.CreateScope();

    if (app.Environment.IsDevelopment())
    {
        var dbContext = contextScope.ServiceProvider.GetRequiredService<MedScheduleDbContext>();
        var identityContext = contextScope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        dbContext.Database.Migrate();
        identityContext.Database.Migrate();

        app.MapOpenApi();
        app.MapScalarApiReference();
    }

    await AuthConfiguration.SeedAuthRoles(contextScope.ServiceProvider);

    app.UseAuthentication();
    app.UseAuthorization();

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