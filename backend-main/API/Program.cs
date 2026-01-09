using API.Interface.APIConfigurationsExtensions.WebApplicationBuilderConfigurations;
using API.Interface.APIConfigurationsExtensions.WebApplicationConfigurations;

var builder = WebApplication.CreateBuilder();
builder.Configure();

var app = builder.Build();
app.Configure();

app.Run();
