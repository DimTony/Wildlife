using Application.Behaviors;
using Application.Features.Auth.Commands;
using Application.Interfaces;
using Domain.Entities;
using Hangfire;
using Hangfire.SqlServer;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ========= DATABASE =========

        var connectionString =
            configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException(
                "Default database connection string is not configured.");

        services.AddDbContext<AppDbContext>((sp, options) =>
        {
            options.UseSqlServer(connectionString);
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // ========= IDENTITY =========

        services
            .AddIdentityCore<User>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;

                options.User.RequireUniqueEmail = true;

                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan =
                    TimeSpan.FromMinutes(15);
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

        // ========= HANGFIRE =========

        //var connectionString =
        //    configuration.GetConnectionString("Default")
        //    ?? throw new InvalidOperationException(
        //        "Default database connection string is not configured.");

        services
            .AddHangfire(config =>
                config
                    .SetDataCompatibilityLevel(
                        CompatibilityLevel.Version_180)
                    .UseSimpleAssemblyNameTypeSerializer()
                    .UseRecommendedSerializerSettings()
                    .UseSqlServerStorage(
                        connectionString,
                        new SqlServerStorageOptions
                        {
                            CommandBatchMaxTimeout =
                                TimeSpan.FromMinutes(5),

                            SlidingInvisibilityTimeout =
                                TimeSpan.FromMinutes(5),

                            QueuePollInterval =
                                TimeSpan.Zero,

                            UseRecommendedIsolationLevel = true,
                            DisableGlobalLocks = true
                        }));

        services.AddHangfireServer(options =>
        {
            options.WorkerCount = 5;
            options.Queues =
            [
                "default",
                "email"
            ];
        });

        // ========= PIPELINE =========

        services.AddMediatR(cfg =>
           cfg.RegisterServicesFromAssembly(
               typeof(RegisterCommand).Assembly));

        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(ValidationBehaviour<,>));

        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(TransactionBehavior<,>));

        services.AddTransient(
         typeof(IPipelineBehavior<,>),
         typeof(AuditBehavior<,>));

        // ========= REPOSITORIES =========


        services.AddScoped<IAuditLogRepository, AuditLogRepository>();

        // ======== SERVICES =========

        services.AddHttpContextAccessor();

        services.AddScoped<IRateLimitAuditService, RateLimitAuditService>();

        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        services.AddScoped<IUserContext, UserContext>();


        return services;
    }
}