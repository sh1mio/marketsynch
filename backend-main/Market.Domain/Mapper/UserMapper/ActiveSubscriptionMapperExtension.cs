using Market.Domain.Abstractions.Mapper;
using Market.Domain.Entities.BusinessEntities.SubscriptionEntities;
using Market.Domain.Entities.BusinessEntities.UserEntities;

namespace Market.Domain.Mapper.UserMapper;

public static class ActiveSubscriptionMapperExtension
{
    public static ActiveSubscription MapToEntity(this CreateActiveSubscriptionDTO dto)
        => dto.MapToEntity<ActiveSubscription>();
    public static ReadActiveSubscriptionDTO MapToRead(
        this ActiveSubscription activeSubscription, 
        SubscriptionInfo subscriptionInfo)
    {
        return new ReadActiveSubscriptionDTO(
            activeSubscription.Id,
            activeSubscription.StartDate,
            activeSubscription.EndDate,
            subscriptionInfo.Name);
    }
    public static Dictionary<string, object?> Map(this UpdateActiveSubscriptionDTO dto)
        => dto.Map();
}
