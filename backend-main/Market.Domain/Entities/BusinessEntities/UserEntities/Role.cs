using Market.Domain.Abstractions.Entities.BusinessEntitiesInterfaces;

namespace Market.Domain.Entities.BusinessEntities.UserEntities;

public class Role : IEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; }

    public List<User> Users { get; set; } = [];
}

public record CreateRoleDTO(
    string Name) : ICreateDTO;

public record ReadRoleDTO(
    Guid Id,
    string Name) : IReadDTO;

public record UpdateRoleDTO(
    string Name) : IUpdateDTO;