using Market.Domain.Abstractions.Mapper;
using Market.Domain.Entities.BusinessEntities.OrderEntities;

namespace Market.Domain.Mapper.OrderMapper;

public static class SubDirectionMapperExtension
{
    public static SubDirection MapToEntity(this CreateSubDirectionDTO dto)
        => dto.MapToEntity<SubDirection>();
    public static ReadSubDirectionDTO MapToRead(this SubDirection subDirection)
        => subDirection.MapToRead<ReadSubDirectionDTO, SubDirection>();
    public static Dictionary<string, object?> Map(this UpdateSubDirectionDTO dto)
        => dto.Map();
}
