using Market.Domain.Entities.BusinessEntities.UserEntities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json.Linq;

namespace Market.Infrastructure.Services;

public class EmailHtmlCreator(IWebHostEnvironment appEnvironment) : IEmailHtmlCreator
{
    private readonly IWebHostEnvironment _appEnvironment = appEnvironment;
    public string CreateNewClientInfoHtml(User user, JObject jsonObject)
    {
        string htmlBody = string.Empty;

        using (StreamReader reader = new(_appEnvironment.ContentRootPath + "/HTMLs/NewClientNotify.razor"))
            htmlBody = reader.ReadToEnd();

        htmlBody = htmlBody.Replace("{companyName}", (string)jsonObject?["data"]?["НаимПолн"] ?? user.CompanyName);
        htmlBody = htmlBody.Replace("{inn}", (string)jsonObject?["data"]?["ИНН"] ?? user.Inn);
        htmlBody = htmlBody.Replace("{ogrn}", (string)jsonObject?["data"]?["ОГРН"] ?? "На Checko нет данных");
        htmlBody = htmlBody.Replace("{fio}", (string)jsonObject?["data"]?["Руковод"]?.FirstOrDefault()["ФИО"] ?? $"{user.FirstName} {user.Name} {user.Patronymic}");
        htmlBody = htmlBody.Replace("{phone}", user.Phone);
        htmlBody = htmlBody.Replace("{mail}", user.Email);
        htmlBody = htmlBody.Replace("{dataInfo}", (string)jsonObject["data"]["ИНН"] != null
            ? "Данные взяты с сайта Checko"
            : "Данные взяты у клиента. На Checko не найдено");

        return htmlBody;
    }

    public string CreateConfirmEmailHtml(User user, HostString url, string mailToken)
    {
        string htmlBody = string.Empty;

        using (StreamReader reader = new(_appEnvironment.ContentRootPath + "/HTMLs/ConfirmEmail.razor"))
            htmlBody = reader.ReadToEnd();

        htmlBody = htmlBody.Replace("{name}", user.Name);
        htmlBody = htmlBody.Replace("{confirmLink}", $"https://{url.Value}/confirm-email/{mailToken}");

        return htmlBody;
    }
}