using API.Extensions;
using Application.Options;
using Domain.Common;
using Domain.Constants;
using Domain.Entities;
using Hangfire;
using Infrastructure.Authorization;
using Infrastructure.BackgroundJobs;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Seeder;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using OpenTelemetry.Logs;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
//using Hangfire.SqlServer;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;


namespace API;

public static class DependencyInjection
{
public static IServiceCollection AddApi(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        // ======== Rate Limiting =================

        services.Configure<RateLimitOptions>(
            configuration.GetSection(RateLimitOptions.SectionName));

        var rateLimitOptions = configuration
            .GetSection(RateLimitOptions.SectionName)
            .Get<RateLimitOptions>()
            ?? new RateLimitOptions();


        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode =
                StatusCodes.Status429TooManyRequests;

            foreach (var (name, policy) in rateLimitOptions.Policies)
            {
                options.AddFixedWindowLimiter(
                    name,
                    limiterOptions =>
                    {
                        limiterOptions.PermitLimit =
                            policy.PermitLimit;

                        limiterOptions.Window =
                            TimeSpan.FromSeconds(
                                policy.WindowSeconds);

                        limiterOptions.QueueLimit =
                            policy.QueueLimit;

                        limiterOptions.QueueProcessingOrder =
                            QueueProcessingOrder.OldestFirst;
                    });
            }

            options.OnRejected = async (context, token) =>
            {
                var auditLogger =
                    context.HttpContext.RequestServices
                        .GetRequiredService<IRateLimitAuditService>();

                await auditLogger.LogRejectedRequestAsync(
                    context.HttpContext,
                    token);

                var result = Result<object>.Failure(Error.RateLimited("Too many requests. Please slow down."));

                await context.HttpContext.Response.WriteAsJsonAsync(
                    result,
                    token);
            };
        });


        // ======== Controllers =================
        services
           .AddControllers()
           .AddJsonOptions(options =>
           {
               options.JsonSerializerOptions.Converters.Add(
                   new JsonStringEnumConverter());

               options.JsonSerializerOptions.ReferenceHandler =
                   ReferenceHandler.IgnoreCycles;
           });


            services.ConfigureHttpJsonOptions(options =>
            {
                options.SerializerOptions.Converters.Add(
                    new JsonStringEnumConverter());

                options.SerializerOptions.ReferenceHandler =
                    ReferenceHandler.IgnoreCycles;
            });

        services.AddEndpointsApiExplorer();

        // ======== Swagger =================

        services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition(
                "Bearer",
                new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description =
                        "Enter your JWT token. The token will be sent as: Bearer {token}"
                });

            options.AddSecurityRequirement(document =>
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference(
                        "Bearer",
                        document)] = []
                });
        });

        // ======== Authentication =================

        var jwtKey =
            configuration["Jwt:SigningKey"]
            ?? throw new InvalidOperationException(
                "JWT signing key is not configured.");

        var jwtIssuer =
            configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException(
                "JWT issuer is not configured.");

        var jwtAudience =
            configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException(
                "JWT audience is not configured.");

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = jwtIssuer,
                        ValidAudience = jwtAudience,

                        IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(jwtKey)),

                        ClockSkew = TimeSpan.FromSeconds(30)
                    };
            });

        // ======== Authorization =================

        services.AddAuthorization(options =>
        {
            options.AddPolicy(
                "AccessToken",
                policy =>
                {
                    policy.RequireAuthenticatedUser();

                    policy.RequireClaim(
                        "token_type",
                        "access");
                });

            options.AddPolicy(
                "OnboardingToken",
                policy =>
                {
                    policy.RequireAuthenticatedUser();

                    policy.RequireClaim(
                        "token_type",
                        "onboarding");
                });

            options.AddPolicy(
                "PendingPasswordChange",
                policy =>
                {
                    policy.RequireClaim(
                        "token_type",
                        "onboarding");

                    policy.RequireClaim(
                        "onboarding_step",
                        "PendingPasswordChange");
                });

            options.AddPolicy(
                "PendingMfaSetup",
                policy =>
                {
                    policy.RequireClaim(
                        "token_type",
                        "onboarding");

                    policy.RequireClaim(
                        "onboarding_step",
                        "PendingMfaSetup");
                });

            options.AddPolicy(
                Roles.SuperAdmin,
                policy =>
                {
                    policy.RequireClaim(
                        "token_type",
                        "access");

                    policy.RequireRole(
                        Roles.SuperAdmin);
                });

            options.AddPolicy(
                Permissions.UsersInvite,
                policy =>
                {
                    policy.RequireAuthenticatedUser();

                    policy.AddRequirements(
                        new PermissionRequirement(
                            Permissions.UsersInvite));
                });

            options.AddPolicy(
                Permissions.UsersInviteOperationsOfficer,
                policy =>
                {
                    policy.RequireAuthenticatedUser();

                    policy.AddRequirements(
                        new PermissionRequirement(
                            Permissions.UsersInviteOperationsOfficer));
                });

            options.AddPolicy(
                Permissions.UsersInviteExpeditionManager,
                policy =>
                {
                    policy.RequireAuthenticatedUser();

                    policy.AddRequirements(
                        new PermissionRequirement(
                            Permissions.UsersInviteExpeditionManager));
                });

            options.AddPolicy(
                Permissions.CreateExpedition,
                policy =>
                {
                    policy.RequireAuthenticatedUser();

                    policy.AddRequirements(
                        new PermissionRequirement(
                            Permissions.CreateExpedition));
                });
        });

        services.AddSingleton<
            IAuthorizationHandler,
            PermissionAuthorizationHandler>();

        // ======== OpenTelemetry =================

        services
          .AddOpenTelemetry()
          .ConfigureResource(resource =>
              resource.AddService(
                  environment.ApplicationName))
          .WithTracing(tracing =>
          {
              tracing
                  .AddAspNetCoreInstrumentation()
                  .AddEntityFrameworkCoreInstrumentation()
                  .AddOtlpExporter();
          });

        return services;
    }

    public static ILoggingBuilder AddApplicationOpenTelemetryLogging(
        this ILoggingBuilder logging)
    {
        logging.AddOpenTelemetry(options =>
        {
            options.IncludeFormattedMessage = true;
            options.IncludeScopes = true;
            options.AddConsoleExporter();
        });

        return logging;
    }


    public static void RegisterRecurringJobs(
    this IApplicationBuilder app)
    {
        //var options = app.ApplicationServices
        //    .GetRequiredService<IOptions<NewsletterOptions>>()
        //    .Value;

        RecurringJob.AddOrUpdate<MessageOutboxProcessor>(
            "process-outbox",
            processor => processor.Process(CancellationToken.None),
            "* * * * *");
    }

    public static async Task ApplyMigrationsAndSeeder(
        this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        if (app.Environment.IsDevelopment())
        {
            await dbContext.Database.MigrateAsync();
        }

        var bootstrapper =
            scope.ServiceProvider
                .GetRequiredService<Bootstrapper>();

        await bootstrapper.Run();
    }


    public static WebApplication UseApi(
        this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseRateLimiter();

        app.UseHangfireDashboard("/hangfire");

        app.RegisterRecurringJobs();

        app.MapControllers();

        return app;
    }

}