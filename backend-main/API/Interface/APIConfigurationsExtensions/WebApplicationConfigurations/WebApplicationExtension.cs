namespace API.Interface.APIConfigurationsExtensions.WebApplicationConfigurations;

public static class WebApplicationExtension
{
    public static void Configure(this WebApplication app)
    {
        app.UseCors("AllowReactApp");
        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseSwagger();
        app.UseSwaggerUI();
        app.MapControllers();
    }
}
