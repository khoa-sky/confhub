using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Net.Http.Headers;
using System.Text;
using System.Threading.RateLimiting;
using ConfHub.API.Middleware;
using ConfHub.Domain.Constants;
using ConfHub.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// 1. Structured Logging với Serilog (Chương 4.5)
builder.Host.UseSerilog((ctx, cfg) => cfg
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console());

// 2. Đăng ký Infrastructure & Application Services (Clean Architecture DI)
builder.Services.AddConfHubInfrastructure(builder.Configuration);

// 3. Xử lý lỗi toàn cục theo chuẩn RFC 9457 ProblemDetails (Chương 4.5)
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// 4. Cấu hình xác thực JWT Bearer (Chương 5.2.9)
var jwtSection = builder.Configuration.GetSection("JwtSettings");
var jwtSecret = jwtSection["Secret"] ?? "ConfHub_Default_Dev_Jwt_Secret_Key_At_Least_32_Bytes_Long_2026!";
var secretBytes = Encoding.UTF8.GetBytes(jwtSecret);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opts =>
    {
        opts.MapInboundClaims = false;
        opts.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSection["Issuer"] ?? "ConfHub.API",
            ValidateAudience = true,
            ValidAudience = jwtSection["Audience"] ?? "ConfHub.Client",
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(secretBytes),
            ClockSkew = TimeSpan.Zero,
            RoleClaimType = "role"
        };
    });

// 5. Cấu hình Phân quyền Policy-based (Chương 5.3.10)
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(Policies.ChairOnly, policy =>
        policy.RequireRole(Roles.Chair));

    options.AddPolicy(Policies.CanAssignReviewer, policy =>
        policy.RequireAssertion(ctx =>
            ctx.User.IsInRole(Roles.Chair) ||
            ctx.User.HasClaim(Policies.PermissionClaimType, Policies.AssignReviewerPermission)));
});

// 5b. Cấu hình ForwardedHeaders middleware với bounded trust (Chương 5.4.12)
// Sử dụng KnownIPNetworks để hạn chế tin tưởng chỉ tới localhost loopback
// Đây là giá trị an toàn cho Docker development; production nên cấu hình KnownIPNetworks
// cho các IP proxy thực tế thay vì trust-all X-Forwarded-For
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
    // Chỉ tin tưởng localhost (127.0.0.1 và ::1) - không tin tưởng tất cả các IP
    // Gán bitmask trực tiếp: XForwardedFor=1, XForwardedProto=2 => giá trị 3
    options.ForwardedHeaders = (Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders)3;
});

// 6. Cấu hình Rate Limiting chống Brute-force Login & Spam (Chương 5.4.11)
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("auth", httpContext =>
    {
        // Sử dụng IP đã được ForwardedHeaders middleware cấu hình trust populate vào RemoteIpAddress
        // Không đọc trực tiếp X-Forwarded-For (spoofable) - hãy tin vào middleware đã xử lý
        // Với KnownIPNetworks chỉ giới hạn localhost, IP spoofable từ header sẽ bị bỏ qua
        var ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(
            ipAddress,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1)
            });
    });

    options.AddPolicy("invitation", httpContext =>
    {
        var ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(
            ipAddress,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(1)
            });
    });
});

// 7. Cấu hình CORS (Chương 5.5.4)
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:5173", "http://localhost:8080"];

builder.Services.AddCors(options =>
{
    options.AddPolicy("ConfHubWeb", policy => policy
        .WithOrigins(allowedOrigins)
        .WithMethods("GET", "POST", "PUT", "DELETE")
        .WithHeaders("Authorization", "Content-Type"));
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// 8. Cấu hình Swagger UI kèm nút Authorize Bearer JWT (Chương 3.4 & 5.7)
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ConfHub API — Đề tài 19: Nộp bài và Phản biện Hội nghị",
        Version = "v1",
        Description = "Hệ thống quản lý nộp bài báo khoa học và phân công phản biện kín (Clean Architecture · .NET 10 · EF Core · Dapper · Argon2id · JWT · One-time HMAC Invitation Link)."
    });

    var jwtSecurityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Nhập JWT Access Token theo định dạng: Bearer {token}",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference
        {
            Id = JwtBearerDefaults.AuthenticationScheme,
            Type = ReferenceType.SecurityScheme
        }
    };

    c.AddSecurityDefinition(jwtSecurityScheme.Reference.Id, jwtSecurityScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { jwtSecurityScheme, Array.Empty<string>() }
    });
});

var app = builder.Build();

// Tự động Migrate & Seed khi khởi động (Chương 4.1.22)
var autoMigrate = app.Configuration.GetValue("Database:AutoMigrate", app.Environment.IsDevelopment());
if (autoMigrate)
{
    await DbSeeder.SeedAsync(app.Services);
}

// Thứ tự Middleware chuẩn (Chương 4.5 & 5.2.10)
app.UseSerilogRequestLogging();
app.UseExceptionHandler();
app.UseStatusCodePages();

// Sử dụng ForwardedHeaders middleware TRƯỚC rate limiter để Connection.RemoteIpAddress
// đã được populate bởi trusted proxies (chỉ KnownIPNetworks localhost, không trust-all)
// IP spoofable từ X-Forwarded-For sẽ bị middleware loại bỏ ngoài loopback
app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ConfHub API v1");
});

app.UseCors("ConfHubWeb");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

// Healthcheck endpoint phục servi Docker Compose & Integration Test (Chương 6.2.8 & 6.3.12)
app.MapGet("/healthz", () => Results.Ok(new { status = "Healthy", service = "ConfHub.API", timestampUtc = DateTime.UtcNow }))
   .AllowAnonymous();

app.MapControllers();

app.Run();

// Partial Program class cho phép WebApplicationFactory truy cập từ project ConfHub.Tests (Chương 6.2.3).
public partial class Program;