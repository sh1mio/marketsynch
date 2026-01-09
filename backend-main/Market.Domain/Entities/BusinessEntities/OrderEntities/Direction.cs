using Market.Domain.Abstractions.Entities.BusinessEntitiesInterfaces;

namespace Market.Domain.Entities.BusinessEntities.OrderEntities;

public class Direction : IEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? ImgUrl { get; set; }

    public List<SubDirection> SubDirections { get; set; } = [];
}

public record CreateDirectionDTO(
    string Name,
    string? ImgUrl) : ICreateDTO;
public record ReadDirectionDTO(
    Guid Id, 
    string Name, 
    string? ImgUrl) : IReadDTO;
public record UpdateDirectionDTO(
    string Name) : IUpdateDTO;