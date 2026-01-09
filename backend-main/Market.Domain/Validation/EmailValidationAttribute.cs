using System.ComponentModel.DataAnnotations;
using System.Net;

namespace Market.Domain.Validation;

public class EmailValidationAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string mail)
            return new ValidationResult("Некорректный тип данных");

        if (!new EmailAddressAttribute().IsValid(mail))
            return new ValidationResult("Некорректная почта");
        
        try
        {
            string[] parts = mail.Split('@');
            string domain = parts[1];
            IPHostEntry host = Dns.GetHostEntry(domain);
            return ValidationResult.Success;
        }
        catch (Exception)
        {
            return new ValidationResult("Некорректная почта");
        }  
    }
}
