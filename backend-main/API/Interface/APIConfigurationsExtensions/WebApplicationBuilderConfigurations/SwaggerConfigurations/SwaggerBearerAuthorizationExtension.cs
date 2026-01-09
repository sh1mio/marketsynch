using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace API.Interface.APIConfigurationsExtensions.WebApplicationBuilderConfigurations.SwaggerConfigurations;

public static class SwaggerBearerAuthorizationExtension
{
    public static void AddBearerAuthorization(this SwaggerGenOptions options)
    {
        options.AddSecurityDefinition(
                name: "Bearer",
                new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Description = "Вставте в поле токен",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = JwtBearerDefaults.AuthenticationScheme
                }
            );
        options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Name = "Berar",
                    In = ParameterLocation.Header,
                    Reference = new OpenApiReference
                    {
                        Id = "Bearer",
                        Type = ReferenceType.SecurityScheme
                    }
                },
                new List<string>()
            }
        });
    }
}
