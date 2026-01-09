using Market.Domain.Abstractions.Mapper;
using Market.Domain.Entities.BusinessEntities.UserEntities;

namespace Market.Domain.Mapper.UserMapper;

public static class RoleMapperExtension
{
    public static Role MapToEntity(CreateRoleDTO dto)
        => dto.MapToEntity<Role>();
    public static ReadRoleDTO MapToRead(Role role)
        => role.MapToRead<ReadRoleDTO, Role>();
    public static Dictionary<string, object?> Map(UpdateRoleDTO dto)
        => dto.Map();
}
