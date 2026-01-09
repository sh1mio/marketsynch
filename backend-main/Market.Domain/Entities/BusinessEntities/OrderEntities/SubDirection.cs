using Market.Domain.Abstractions.Entities.BusinessEntitiesInterfaces;

namespace Market.Domain.Entities.BusinessEntities.OrderEntities;

public class SubDirection : IEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; }

    public Guid DirectionId { get; set; }
    public Direction Direction { get; set; }
}

public record CreateSubDirectionDTO(
    string Name, 
    Guid DirectionId) : ICreateDTO;
public record ReadSubDirectionDTO(
    Guid Id, 
    string Name) : IReadDTO;
public record UpdateSubDirectionDTO(
    string Name) : IUpdateDTO;