using Market.Domain.Abstractions.Entities.BusinessEntitiesInterfaces;

namespace Market.Domain.Entities.BusinessEntities.UserEntities;

public class User : IEntity
{
    public Guid Id { get; set; }
    public string CompanyName { get; set; }
    public string Inn { get; set; }

    public string FirstName { get; set; }
    public string Name { get; set; }
    public string Patronymic { get; set; }

    public string Email { get; set; }
    public bool ConfirmEmail { get; set; } = false;

    public string Phone { get; set; }
    public bool ConfirmPhone { get; set; } = false;

    public string HashPassword { get; set; }
    public string Salt { get; set; }

    public string? ImgUrl { get; set; } = null;

    public bool PersonalDataConsent { get; set; }
    public bool InfoAdConsent { get; set; }
    public bool IsModerated { get; set; } = false;

    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; } = null;

    public string? RefreshToken { get; set; } = null;
    public DateTime? RefreshTokenExpireTime { get; set; } = null;

    public Guid RoleId { get; set; }
    public Role Role { get; set; }

    public List<ActiveSubscription> Subscriptions { get; set; } = [];

}

public record CreateUserDTO(
    Guid Id,
    string CompanyName,
    string Inn,
    string FirstName,
    string Name,
    string Patronymic,
    string Email,
    string Phone,
    string HashPassword,
    string Salt,
    string? ImgUrl,
    bool PersonalDataConsent,
    bool InfoAdConsent,
    bool IsModerated,
    Guid RoleId,
    DateTime CreatedDate) : ICreateDTO;

public record ReadUserDTO(
    string CompanyName,
    string Inn,
    string FirstName,
    string Name,
    string Patronymic,
    string Email,
    bool ConfirmEmail,
    string Phone,
    bool ConfirmPhone,
    string? ImgUrl,
    bool PersonalDataConsent,
    bool InfoAdConsent,
    bool IsModerated,
    DateTime CreatedDate,
    DateTime? UpdatedDate,
    string RoleName) : IReadDTO;

public record UpdateUserDTO(
    string? CompanyName,
    string? FirstName,
    string? Name,
    string? Patronymic,
    string? ImgUrl,
    bool? InfoAdConsent) : IUpdateDTO;
