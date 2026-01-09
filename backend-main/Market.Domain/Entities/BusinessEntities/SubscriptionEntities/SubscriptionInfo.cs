using Market.Domain.Abstractions.Entities.BusinessEntitiesInterfaces;
using Market.Domain.Entities.BusinessEntities.UserEntities;
namespace Market.Domain.Entities.BusinessEntities.SubscriptionEntities;

public class Subs﻿criptionInfo : IEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Price { get; set; }
    public string Description { get; set; }
    public TimeSpan Duration { get; set; }

    public Guid RoleId { get; set; }
    public Role Role { get; set; }
}

public record CreateSubs﻿criptionInfoDTO(
    string Name,
    string Price,
    string Description,
    TimeSpan Duration,
    Guid RoleId) : ICreateDTO;
public record ReadSubs﻿criptionInfoDTO(
    Guid Id,
    string Name,
    string Price,
    string Description,
    TimeSpan Duration,
    Guid RoleId) : IReadDTO;
public record UpdateSubs﻿criptionInfoDTO(
    string? Name,
    string? Price,
    string? Description,
    TimeSpan? Duration,
    Guid? RoleId) : IUpdateDTO;
