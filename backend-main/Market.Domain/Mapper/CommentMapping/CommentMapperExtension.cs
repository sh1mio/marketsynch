using Market.Domain.Abstractions.Mapper;
using Market.Domain.Entities.BusinessEntities.CommentEntities;
using Market.Domain.Entities.BusinessEntities.UserEntities;

namespace Market.Domain.Mapper.CommentMapping;

public static class CommentMapperExtension
{
    public static Comment MapToEntity(this CreateCommentDTO dto) 
        => dto.MapToEntity<Comment>();
    public static ReadCommentDTO MapToRead(this Comment comment, User user)
    {
        return new ReadCommentDTO(
            comment.Id,
            comment.Title,
            comment.CreatedDate,
            comment.UpdatedDate,
            $"{user.FirstName} {user.Name[0]}. {user.Patronymic[0]}.");
    }
    public static Dictionary<string, object?> Map(this UpdateCommentDTO dto)
        => dto.Map();
}
