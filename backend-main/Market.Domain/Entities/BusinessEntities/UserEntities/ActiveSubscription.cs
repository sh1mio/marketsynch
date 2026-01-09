using Market.Domain.Abstractions.Entities.BusinessEntitiesInterfaces;
using Market.Domain.Entities.BusinessEntities.SubscriptionEntities;

namespace Market.Domain.Entities.BusinessEntities.UserEntities;

public class ActiveSubscription : IEntity
{
    public Guid Id { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public Guid SubscriptionInfoId { get; set; }
    public Subs﻿criptionInfo SubscriptionInfo { get; set; } 

    public Guid UserId { get; set; }
    public User User { get; set; }
}

public record CreateActiveSubscriptionDTO(
    DateTime StartDate,
    DateTime EndDate,
    Guid SubscriptionInfoId,
    Guid UserId) : ICreateDTO;

public record ReadActiveSubscriptionDTO(
    Guid Id,
    DateTime StartDate,
    DateTime EndDate,
    string SubscriptionInfoName) : IReadDTO;

public record UpdateActiveSubscriptionDTO(
    DateTime StartDate,
    DateTime EndDate,
    Guid SubscriptionInfoId) : IUpdateDTO;