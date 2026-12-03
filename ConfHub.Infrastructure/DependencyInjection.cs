using ConfHub.Application.Interfaces;
using ConfHub.Application.Patterns;
using ConfHub.Application.Services;
using ConfHub.Domain.Interfaces;
using ConfHub.Infrastructure.Data;
using ConfHub.Infrastructure.Queries;
using ConfHub.Infrastructure.Repositories;
using ConfHub.Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace ConfHub.Infrastructure;

/// <summary>
/// [THÀNH VIÊN 1 - TEAM LEAD] Đăng ký Dependency Injection cho tầng Infrastructure và Application (Chương 3.2 & 4.3).
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Đăng ký DbContext (PostgreSQL / InMemory), Identity + Argon2id, Repositories + Decorator,
    /// Design Patterns (Factory, Strategy, Observer), Dapper Query và các Application Services.
    /// </summary>
    public static IServiceCollection AddConfHubInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<ConfHubDbContext>(options =>
        {
            if (string.IsNullOrWhiteSpace(connString) || connString.Equals("InMemory", StringComparison.OrdinalIgnoreCase))
            {
                options.UseInMemoryDatabase("ConfHubDb");
            }
            else
            {
                options.UseNpgsql(connString);
            }
        });

        // ASP.NET Core Identity + Argon2id Password Hasher (Chương 5.3.4)
        services.AddIdentityCore<AppUser>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<AppRole>()
            .AddEntityFrameworkStores<ConfHubDbContext>();

        services.AddSingleton<IArgon2PasswordHasher, Argon2PasswordHasher>();
        services.AddScoped<IPasswordHasher<AppUser>, IdentityArgon2PasswordHasher>();

        // Security & Token Services
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IInvitationTokenService, HmacInvitationTokenService>();
        services.AddScoped<IUserAccountService, IdentityUserAccountService>();

        // Redis cache-aside configuration (Chapter 4.5)
        var redisConnectionString = configuration.GetConnectionString("Redis");

        if (!string.IsNullOrWhiteSpace(redisConnectionString))
        {
            services.AddSingleton<RedisCacheService>(new RedisCacheService(redisConnectionString));
        }
        else
        {
            services.AddSingleton<RedisCacheService>(new RedisCacheService(string.Empty));
        }

        // Repositories & Unit of Work (Bọc EfPaperRepository bằng LoggingPaperRepository - Decorator Pattern)
        services.AddScoped<IUnitOfWork>(sp =>
        {
            var cache = sp.GetRequiredService<RedisCacheService>();
            return new EfUnitOfWork(sp.GetRequiredService<ConfHubDbContext>(), cache);
        });

        services.AddScoped<IConferenceRepository>(sp =>
        {
            var cache = sp.GetRequiredService<RedisCacheService>();
            return new EfConferenceRepository(sp.GetRequiredService<ConfHubDbContext>(), cache);
        });

        services.AddScoped<EfPaperRepository>();
        services.AddScoped<IPaperRepository, LoggingPaperRepository>();
        services.AddScoped<IReviewAssignmentRepository, EfReviewAssignmentRepository>();
        services.AddScoped<IReviewRepository, EfReviewRepository>();
        services.AddScoped<IRefreshTokenRepository, EfRefreshTokenRepository>();

        // Dapper Report Query
        services.AddScoped<IPaperReportQuery, DapperPaperReportQuery>();

        // Design Patterns: Factory, Strategy, Observer
        services.AddScoped<EmailNotificationService>();
        services.AddScoped<ConsoleNotificationService>();
        services.AddScoped<SlackNotificationService>();
        services.AddScoped<INotificationServiceFactory, NotificationServiceFactory>();

        services.AddScoped<IReportExportStrategy, CsvReportExportStrategy>();
        services.AddScoped<IReportExportStrategy, JsonReportExportStrategy>();

        services.AddScoped<IReviewObserver, AuditLogReviewObserver>();
        services.AddScoped<IReviewObserver, AuthorDecisionEmailObserver>();

        // Application Services
        services.AddScoped<AuthService>();
        services.AddScoped<PaperService>();
        services.AddScoped<ReviewAssignmentService>();
        services.AddScoped<ReviewService>();

        return services;
    }
}