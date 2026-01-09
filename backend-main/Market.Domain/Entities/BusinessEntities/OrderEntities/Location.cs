using Market.Domain.Abstractions.Entities.BusinessEntitiesInterfaces;

namespace Market.Domain.Entities.BusinessEntities.OrderEntities;

public class Location : IEntity
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public List<Order> Orders { get; set; } = [];
}

public record CreateLocationDTO(
    string Name) : ICreateDTO;

public record ReadLocationDTO(
    Guid Id,
    string Name) : IReadDTO;

public record UpdateLocationDTO(
    string Name) : IUpdateDTO;

