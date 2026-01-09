using Market.Domain.Validation;

namespace Market.Domain.Entities.BusinessEntities.AuthEntitites;
/// <summary>
/// Объект, содержащий в себе все нужные данные для регистрации
/// </summary>
/// <param name="CompanyName">Название компании</param>
/// <param name="Inn">ИНН юридического лица, содержащий 12 цифр. Присутствует алгоритмическая валидация</param>
/// <param name="FirstName"></param>
/// <param name="Name"></param>
/// <param name="Patronymic"></param>
/// <param name="Email"></param>
/// <param name="Phone"></param>
/// <param name="Password"></param>
/// <param name="PersonalDataConsent"></param>
/// <param name="InfoAdConsent"></param>
public record RegisterUserDTO(
    
    string CompanyName,
    //[InnValidation]
    string Inn,
    string FirstName,
    string Name,
    string Patronymic,
    [EmailValidation]
    string Email,
    //[PhoneValidation]
    string Phone,
    //[PasswordValidation]
    string Password,
    bool PersonalDataConsent,
    bool InfoAdConsent);

public record LoginUserDTO(
    string Login,
    string Password);

public record TokenRefreshDTO(
    string AccessToken,
    string RefreshToken);
