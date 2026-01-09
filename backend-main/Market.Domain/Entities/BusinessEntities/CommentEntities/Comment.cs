using Market.Domain.Abstractions.Entities.BusinessEntitiesInterfaces;
using Market.Domain.Entities.BusinessEntities.OrderEntities;
using Market.Domain.Entities.BusinessEntities.UserEntities;

namespace Market.Domain.Entities.BusinessEntities.CommentEntities;

public class Comment : IEntity
{
    public Guid Id { get; set; }
    public string Title { get; set; }

    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; } = null;

    public Guid UserId { get; set; }
    public User? User { get; set; }

    public Guid OrderId { get; set; }
    public Order? Order { get; set; }
}

public record CreateCommentDTO(
    string Title,
    DateTime CreatedDate,
    Guid UserId, 
    Guid OrderId) : ICreateDTO;

public record ReadCommentDTO(
    Guid Id,
    string Title,
    DateTime CreatedDate,
    DateTime? UpdatedDate,
    string UserInitials) : IReadDTO;

public record UpdateCommentDTO(
    string? Title,
    DateTime UpdatedDate) : IUpdateDTO;