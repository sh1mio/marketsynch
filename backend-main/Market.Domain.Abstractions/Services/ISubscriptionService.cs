namespace Market.Domain.Abstractions.Services;

public interface ISubscriptionService
{
    Task Subscribe(Guid userid, Guid subscribeInfoId);
    Task Unsubscribe(Guid userid, Guid activeSubscribeId);
    Task<bool> IsSubscriptionActive(Guid userid, Guid activeSubscriptionId);
}
