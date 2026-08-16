using Application.Behaviors;
using Application.Features.Auth.Commands;
using Application.Interfaces;
using Application.Options;
using Domain.Entities;
using Hangfire;
using Hangfire.SqlServer;
using Infrastructure.BackgroundJobs;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Persistence.Seeder;
using Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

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
            .AddOptions<JwtOptions>()
            .Bind(configuration.GetSection("Jwt"))
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.SigningKey),
                "JWT SigningKey must be configured.")
            .ValidateOnStart();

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

        // ========= EMAIL =========

        services.AddOptions<EmailOptions>()
            .Bind(configuration.GetSection(EmailOptions.SectionName))
            .Validate(
                options => Enum.IsDefined(options.Provider),
                "Invalid email provider configured.")
            .ValidateOnStart();

        services.AddKeyedScoped<IEmailService, GmailService>(
            "Gmail");

        //services.AddKeyedScoped<IEmailSender, SendGridEmailSender>(
        //    "SendGrid");

        services.AddScoped<IEmailService>(sp =>
        {
            var options =
                sp.GetRequiredService<IOptions<EmailOptions>>().Value;

            return sp.GetRequiredKeyedService<IEmailService>(
                options.Provider.ToString());
        });

        // ========= REPOSITORIES =========


        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<IOutboxMessageRepository, OutboxMessageRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IInvitationRepository, InvitationRepository>();

        // ======== SERVICES =========

        services.AddHttpContextAccessor();

        services.AddScoped<MessageOutboxProcessor>();
        services.AddScoped<Bootstrapper>();
        services.AddScoped<RoleSeeder>();
        services.AddScoped<AdminSeeder>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IInvitationTokenService, InvitationTokenService>();
        services.AddScoped<IRateLimitAuditService, RateLimitAuditService>();
        services.AddScoped<IEmailTemplateFactory, EmailTemplateFactory>();
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        services.AddScoped<ICurrentUser, CurrentUser>();


        return services;
    }
}