using Market.Domain.Abstractions.Mapper;
using Market.Domain.Entities.BusinessEntities.OrderEntities;
using Market.Domain.Entities.BusinessEntities.UserEntities;

namespace Market.Domain.Mapper.OrderMapper;

public static class OrderMapperExtension
{
    public static Order MapToEntity(this CreateOrderDTO dto)
        => dto.MapToEntity<Order>();
    public static ReadOrderDTO MapToRead(
        this Order order, 
        Location location,
        Direction direction,
        SubDirection subDirection)
    {
        return new ReadOrderDTO(
            order.Id,
            order.Title,
            order.Description,
            order.DeadLine,
            order.CreatedDate,
            order.UpdatedDate,
            location.Name,
            direction.Name,
            subDirection.Name);
    }
    public static ReadExtraInfoOrderDTO MapToExtraRead(
        this Order order,
        Location location,
        Direction direction,
        SubDirection subDirection,
        User user)
    {
        return new ReadExtraInfoOrderDTO(
            order.Id,
            order.Title,
            order.Description,
            order.DeadLine,
            order.CreatedDate,
            order.UpdatedDate,
            location.Name,
            direction.Name,
            subDirection.Name,
            user.CompanyName,
            user.FirstName,
            user.Name,
            user.Patronymic,
            user.Email,
            user.Phone);
    }

    public static Dictionary<string, object?> Map(this UpdateOrderDTO dto)
        => dto.Map();
}
