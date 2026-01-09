using Market.Domain.Abstractions.Mapper;
using Market.Domain.Entities.BusinessEntities.OrderEntities;

namespace Market.Domain.Mapper.OrderMapper;

public static class DirectionMapperExtension
{
    public static Direction MapToEntity(this CreateDirectionDTO dto)
        => dto.MapToEntity<Direction>();
    public static ReadDirectionDTO MapToRead(this Direction direction)
        => direction.MapToRead<ReadDirectionDTO,Direction>();
    public static Dictionary<string, object?> Map(this UpdateDirectionDTO dto)
        => dto.Map();
}
