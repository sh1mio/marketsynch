using Market.Domain.Entities.BusinessEntities.UserEntities;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json.Linq;

namespace Market.Infrastructure.Services
{
    public interface IEmailHtmlCreator
    {
        string CreateConfirmEmailHtml(User user, HostString url, string mailToken);
        string CreateNewClientInfoHtml(User user, JObject jsonObject);
    }
}