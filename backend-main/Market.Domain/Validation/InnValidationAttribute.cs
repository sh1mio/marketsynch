using System.ComponentModel.DataAnnotations;

namespace Market.Domain.Validation;

public class InnValidationAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if(value is not string inn)
            return new ValidationResult("Некорректный тип данных");

        // Проверяем длину ИНН
        if (inn.Length != 10 && inn.Length != 12)
            return new ValidationResult("Длина ИНН должна быть равна либо 10, либо 12 символов");

        foreach (var ch in inn)
            if(!char.IsDigit(ch))
                return new ValidationResult("Инн может состоять только из цифр");

        // Преобразуем строку в массив цифр
        var digits = inn.Select(c => c - '0').ToArray();

        // Коэффициенты для расчета контрольных цифр
        var coefficients10 = new[] { 2, 4, 10, 3, 5, 9, 4, 6, 8 };
        var coefficients11 = new[] { 7, 2, 4, 10, 3, 5, 9, 4, 6, 8 };
        var coefficients12 = new[] { 3, 7, 2, 4, 10, 3, 5, 9, 4, 6, 8 };

        // Для ИНН организации (10 цифр)
        if (inn.Length == 10)
        {
            // Расчет контрольной цифры
            int sum = 0;
            for (int i = 0; i < 9; i++)
                sum += digits[i] * coefficients10[i];

            int controlDigit = (sum % 11) % 10;
            return controlDigit == digits[9] ? 
                ValidationResult.Success : 
                new ValidationResult("Некорректный ИНН");
        }

        // Для ИНН физ. лица и ИП (12 цифр)
        if (inn.Length == 12)
        {
            // Первая контрольная цифра
            int sum1 = 0;
            for (int i = 0; i < 10; i++)
                sum1 += digits[i] * coefficients11[i];

            int controlDigit1 = (sum1 % 11) % 10;

            // Вторая контрольная цифра
            int sum2 = 0;
            for (int i = 0; i < 11; i++)
                sum2 += digits[i] * coefficients12[i];

            int controlDigit2 = (sum2 % 11) % 10;

            return controlDigit1 == digits[10] && controlDigit2 == digits[11] ?
                ValidationResult.Success :
                new ValidationResult("Некорректный ИНН");
        }

        return new ValidationResult("Некорректный ИНН");
    }
}
