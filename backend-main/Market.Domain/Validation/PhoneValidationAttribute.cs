using System.ComponentModel.DataAnnotations;

namespace Market.Domain.Validation;

public class PhoneValidationAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (new PhoneAttribute().IsValid(value))
            return ValidationResult.Success;
        return new ValidationResult("Некорректный номер телефона");
    }
}

public class PasswordValidationAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string password)
            return new ValidationResult("Некорректный тип данных");

        // Проверяем, что пароль не пустой
        if (string.IsNullOrEmpty(password))
            return new ValidationResult("Пароль не может быть пустым");

        // Минимальная длина пароля
        if (password.Length < 8)
            return new ValidationResult("Длина пароля не может быть менее 8 символов");

        // Проверяем наличие цифр
        if (!password.Any(char.IsDigit))
            return new ValidationResult("Пароль должен содержать, как минимум, одну цифру");

        // Проверяем наличие букв
        if (!password.Any(char.IsLetter))
            return new ValidationResult("Пароль должен содержать, как минимум, одну букву");

        // Проверяем наличие заглавных букв
        if (!password.Any(char.IsUpper))
            return new ValidationResult("Пароль должен содержать, как минимум, одну заглавную букву");

        // Проверяем наличие строчных букв
        if (!password.Any(char.IsLower))
            return new ValidationResult("Пароль должен содержать, как минимум, одну строчную букву");

        // Проверяем наличие специальных символов
        if (!password.Any(c => !char.IsLetterOrDigit(c)))
            return new ValidationResult("Пароль должен содержать, как минимум, один специальный символ");

        return ValidationResult.Success;
    }
}
