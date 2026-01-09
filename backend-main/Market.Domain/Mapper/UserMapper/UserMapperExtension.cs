using Market.Domain.Abstractions.Entities.BusinessEntitiesInterfaces;
using Market.Domain.Abstractions.Mapper;
using Market.Domain.Entities.BusinessEntities.UserEntities;

namespace Market.Domain.Mapper.UserMapper;

public static class UserMapperExtension
{
    public static User MapToEntity(this CreateUserDTO dto)
    {
        User user = dto.MapToEntity<User>();
        return user;
    }
    public static ReadUserDTO MapToRead(this User user, Role role)
    {
        return new ReadUserDTO(user.CompanyName,
            user.Inn,
            user.FirstName,
            user.Name,
            user.Patronymic,
            user.Email,
            user.ConfirmEmail,
            user.Phone,
            user.ConfirmPhone,
            user.ImgUrl,
            user.PersonalDataConsent,
            user.InfoAdConsent,
            user.IsModerated,
            user.CreatedDate,
            user.UpdatedDate,
            role.Name);
    }
    public static Dictionary<string, object?> Map(this UpdateUserDTO dto, DateTime? updatedDate = null)
        => ((IUpdateDTO)dto).Map(updatedDate);
}

