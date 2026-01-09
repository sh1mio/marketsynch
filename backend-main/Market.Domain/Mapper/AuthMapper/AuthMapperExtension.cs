using Market.Domain.Entities.BusinessEntities.AuthEntitites;
using Market.Domain.Entities.BusinessEntities.UserEntities;
using Market.Domain.Mapper.UserMapper;

namespace Market.Domain.Mapper.AuthMapper;

public static class AuthMapperExtension
{
    public static User MapToEntity(
        this RegisterUserDTO dto, 
        string hashPassword,
        string salt,
        Role userRole)
    {
        return new CreateUserDTO(
            Guid.NewGuid(),
            dto.CompanyName,
            dto.Inn,
            dto.FirstName,
            dto.Name,
            dto.Patronymic,
            dto.Email,
            dto.Phone,
            hashPassword,
            salt,
            null,
            dto.PersonalDataConsent,
            dto.InfoAdConsent,
            false,
            userRole.Id,
            DateTime.UtcNow)
            .MapToEntity();
    }
}
