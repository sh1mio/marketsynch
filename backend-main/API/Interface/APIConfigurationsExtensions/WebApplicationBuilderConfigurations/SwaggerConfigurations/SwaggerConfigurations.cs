using Swashbuckle.AspNetCore.SwaggerGen;

namespace API.Interface.APIConfigurationsExtensions.WebApplicationBuilderConfigurations.SwaggerConfigurations;

public static class SwaggerCofig
{
    public static void Config(SwaggerGenOptions options)
    {
        options.AddBearerAuthorization();
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        foreach (var fi in dir.EnumerateFiles("*.xml"))
        {
            options.IncludeXmlComments(fi.FullName);
            options.SchemaFilter<EnumTypesSchemaFilter>(fi.FullName);
        }
        options.DocumentFilter<EnumTypesDocumentFilter>();
    }
}
