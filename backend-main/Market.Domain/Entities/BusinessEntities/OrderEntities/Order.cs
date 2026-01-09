using Market.Domain.Abstractions.Entities.BusinessEntitiesInterfaces;
using Market.Domain.Entities.BusinessEntities.CommentEntities;
using Market.Domain.Entities.BusinessEntities.UserEntities;
using System.Numerics;

namespace Market.Domain.Entities.BusinessEntities.OrderEntities;

public class Order : IEntity
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateOnly DeadLine { get; set; }

    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }

    public Guid LocationId { get; set; }
    public Location Location { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; }

    public Guid DirectionId { get; set; }
    public Direction Direction { get; set; }

    public Guid SubDirectionId { get; set; }
    public SubDirection SubDirection { get; set; }

    public FileModel FileModel { get; set; }
    public List<Comment> Comments { get; set; } = [];
}

public record CreateOrderDTO(
    string Title,
    string Description,
    DateOnly DeadLine,
    DateTime CreatedDate,
    Guid LocationId,
    Guid UserId,
    Guid DirectionId,
    Guid SubDirectionId) : ICreateDTO;

public record ReadOrderDTO(
    Guid Id,
    string Title,
    string Description,
    DateOnly DeadLine,
    DateTime CreatedDate,
    DateTime? UpdatedDate,
    string LocationName,
    string DirectionName,
    string SubDirectionName) : IReadDTO;

public record ReadExtraInfoOrderDTO(
    Guid Id,
    string Title,
    string Description,
    DateOnly DeadLine,
    DateTime CreatedDate,
    DateTime? UpdatedDate,
    string LocationName,
    string DirectionName,
    string SubDirectionName,
    string UserCompanyName,
    string UserFirstName,
    string UserName,
    string UserPatronymic,
    string UserEmail,
    string UserPhone) : IReadDTO;

public record UpdateOrderDTO(
    string? Title,
    string? Description,
    DateOnly? DeadLine,
    DateTime? UpdatedDate,
    Guid? LocationId,
    Guid? DirectionId,
    Guid? SubDirectionId) : IUpdateDTO;