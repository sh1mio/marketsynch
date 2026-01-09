using Market.Domain.Entities.BusinessEntities.CommentEntities;
using Market.Domain.Entities.BusinessEntities.OrderEntities;
using Market.Domain.Entities.BusinessEntities.SubscriptionEntities;
using Market.Domain.Entities.BusinessEntities.UserEntities;
using Market.Domain.Abstractions.Storage;
using Market.Infrastructure.Storage;


namespace API.Interface.APIConfigurationsExtensions.WebApplicationBuilderConfigurations;

public static class BuilderDbConfigurationExtension
{
    public static void DbConfigure(this WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<SqLiteDbContext>();

        List<Type> entities = [
            typeof(Comment),
            typeof(Direction),
            typeof(Order),
            typeof(SubDirection),
            typeof(SubscriptionInfo),
            typeof(ActiveSubscription),
            typeof(Role),
            typeof(User),
            typeof(Location),
            typeof(FileModel)
        ];
        
        foreach (var entity in entities)
            builder.Services.AddScoped(
                typeof(IRepository<>).MakeGenericType(entity),
                typeof(BaseRepository<>).MakeGenericType(entity)
            );
    }
}

