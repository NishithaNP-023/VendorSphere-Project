using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using VendorSphere.Api.Domain.Recommendation;
using VendorSphere.Api.Domain.Scoring;
using VendorSphere.Api.Infrastructure;
using VendorSphere.Api.Models;
using VendorSphere.Api.Repositories;
using VendorSphere.Api.Security;
using VendorSphere.Api.Services;

namespace VendorSphere.Api.Extensions;

public static class ServiceCollectionExtensions
{
    // Each new module adds two lines here, one repository and one service
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IPasswordService, PasswordService>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAuthService, AuthService>();

        services.AddScoped<IVendorRepository, VendorRepository>();
        services.AddScoped<IVendorService, VendorService>();

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductService, ProductService>();

        services.AddSingleton<IClock, SystemClock>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderService, OrderService>();

        services.AddScoped<IDeliveryService, DeliveryService>();
        services.AddScoped<DeliveryValidator>();

        services.AddScoped<ISettingsRepository, SettingsRepository>();
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddScoped<IEvaluationRepository, EvaluationRepository>();
        services.AddScoped<IEvaluationService, EvaluationService>();

        services.AddSingleton<IScoreCalculator, DeliveryScoreCalculator>();
        services.AddSingleton<IScoreCalculator, QualityScoreCalculator>();
        services.AddSingleton<IScoreCalculator, PricingScoreCalculator>();
        services.AddSingleton<ScoringEngine>();

        services.AddScoped<IUserService, UserService>();

        services.AddScoped<IOrganizationRepository, OrganizationRepository>();
        services.AddScoped<IOrganizationService, OrganizationService>();

        services.AddScoped<IRecommendationService, RecommendationService>();
        services.AddSingleton<IRankingStrategy, BalancedRanking>();
        services.AddSingleton<IRankingStrategy, UrgentRanking>();
        services.AddSingleton<IRankingStrategy, LowestCostRanking>();

        services.AddScoped<IDashboardService, DashboardService>();
        return services;
    }

    public static IServiceCollection AddJwtAuth(this IServiceCollection services, IConfiguration config)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = config["Jwt:Issuer"],
                ValidAudience = config["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)),
                ClockSkew = TimeSpan.Zero
            });
        services.AddAuthorization();
        return services;
    }
}