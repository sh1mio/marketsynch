using Microsoft.AspNetCore.Authentication.JwtBearer;
using Market.Domain.Abstractions.Services;
using Market.Infrastructure.Services;
using System.Text.Json.Serialization;
using System.Text.Json;
using API.Interface.APIConfigurationsExtensions.WebApplicationBuilderConfigurations.SwaggerConfigurations;

namespace API.Interface.APIConfigurationsExtensions.WebApplicationBuilderConfigurations;

public static class WebApplicationBuilderExtension
{
    public static void Configure(this WebApplicationBuilder builder)
    {
        builder.Services.AddSwaggerGen(SwaggerCofig.Config);
        builder.Services.AddAuthorization();
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(o => o.TokenValidationParameters = AuthService.GetTokenValidationParameters());

        builder.Services.AddEndpointsApiExplorer();
        
        builder.Services.AddControllers().AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        });

        // Настройка CORS для работы с frontend
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowReactApp", policy =>
            {
                policy.WithOrigins("http://localhost:3000", "http://localhost:3001")
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .AllowCredentials();
            });
        });

        builder.DbConfigure();

        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<IEmailSender, EmailSender>();
        builder.Services.AddScoped<IPasswordService, PasswordService>();
        builder.Services.AddScoped<IEncryptService, EncryptService>();
        builder.Services.AddScoped<IEmailHtmlCreator, EmailHtmlCreator>();
    }   
}

