using Market.Domain.Abstractions.Mapper;
using Market.Domain.Entities.BusinessEntities.OrderEntities;

namespace Market.Domain.Mapper.OrderMapper;

public static class LocationMapperExtension
{
    public static Location MapToEntity(this CreateLocationDTO dto)
        => dto.MapToEntity<Location>();
    public static ReadLocationDTO MapToRead(this Location location)
        => location.MapToRead<ReadLocationDTO, Location>();
    public static Dictionary<string, object?> Map(this UpdateLocationDTO dto)
        => dto.Map();
}
