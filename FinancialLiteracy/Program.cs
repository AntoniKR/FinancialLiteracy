using FinancialLiteracy.Data;
using FinancialLiteracy.Models;
using FinancialLiteracy.Options;
using FinancialLiteracy.Services.Auth;
using FinancialLiteracy.Services.JWT;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Claims;
using FinancialLiteracy.Services.CurrentUser;
using FinancialLiteracy.Services.Banks;
using System.Text.Json.Serialization;

namespace FinancialLiteracy
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(
                        new JsonStringEnumConverter(allowIntegerValues: false));
                });


            builder.Services.AddDbContext<FinancialDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
            builder.Services.AddSingleton<IJwtService, JwtService>();
            builder.Services.AddScoped<IBankService, BankService>();
            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

            builder.Services.AddHttpContextAccessor();
            builder.Services.Configure<JwtOptions>(
                builder.Configuration.GetSection("Jwt"));

            // Создаем настройки JWT и ключа для использования токена JWT
            var jwtOptions = builder.Configuration
                .GetRequiredSection("Jwt")
                .Get<JwtOptions>() ?? throw new Exception("Не получилось найти настроки");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key));

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtOptions.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwtOptions.Audience,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true, 
                        IssuerSigningKey = key,
                        ClockSkew = TimeSpan.Zero,
                    };
                    options.MapInboundClaims = false;

                    options.Events = new JwtBearerEvents
                    {
                        OnTokenValidated = async context =>
                        {
                            var authService = context.HttpContext
                            .RequestServices
                            .GetRequiredService<IAuthService>(); // Получение сервиса 

                            if(!Guid.TryParse((context.Principal?
                                .FindFirstValue(JwtRegisteredClaimNames.Sub)), 
                                out var userId))
                            {
                                context.Fail("Invalid user ID");
                                return;

                            }
                            if(!await authService.UserExistsAsync(userId))
                            {
                                context.Fail("User not found");
                                return;
                            }
                               
                        }
                    };
                });


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
