using Market.Domain.Abstractions.Mapper;
using Market.Domain.Entities.BusinessEntities.SubscriptionEntities;

namespace Market.Domain.Mapper.SubscriptionMapper;

public static class SubscriptionMapperExtension
{
    public static SubscriptionInfo MapToEntity(this CreateSubscriptionInfoDTO dto)
        => dto.MapToEntity<SubscriptionInfo>();
    public static ReadSubscriptionInfoDTO MapToRead(this SubscriptionInfo subscriptionInfo)
        => subscriptionInfo.MapToRead<ReadSubscriptionInfoDTO, SubscriptionInfo>();
    public static Dictionary<string, object?> Map(this UpdateSubscriptionInfoDTO dto)
        => dto.Map();
}
