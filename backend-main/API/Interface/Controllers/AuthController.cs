using Market.Domain.Abstractions.Services;
using Market.Domain.Abstractions.Storage;
using Market.Domain.Entities.BusinessEntities.UserEntities;
using Market.Infrastructure.Storage.DataManipulations;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Market.Domain.Mapper.UserMapper;
using Market.Domain.Entities.BusinessEntities.AuthEntitites;
using Market.Domain.Mapper.AuthMapper;
using Newtonsoft.Json.Linq;
using Market.Infrastructure.Services;

namespace API.Interface.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(
    IRepository<User> userRepo, 
    IRepository<Role> roleRepo, 
    IAuthService auth,
    IEmailSender emailSender,
    IEncryptService encryptService,
    IPasswordService passwordService,
    IWebHostEnvironment appEnvironment,
    IEmailHtmlCreator htmlCreator) : ControllerBase
{
    private readonly IRepository<User> _userRepo = userRepo;
    private readonly IRepository<Role> _roleRepo = roleRepo;
    private readonly IAuthService _auth = auth;
    private readonly IEmailSender _emailSender = emailSender;
    private readonly IEncryptService _encryptService = encryptService;
    private readonly IPasswordService _passwordService = passwordService;
    private readonly IEmailHtmlCreator _htmlCreator = htmlCreator;
    private readonly IWebHostEnvironment _appEnvironment = appEnvironment;

    /// <summary>
    /// Конечная точка для регистрации
    /// </summary>
    /// <param name="dto">Объект, содержащий в себе все нужные данные для регистрации</param>
    /// <returns>Ничего не возвращает. Результатом является добавление пользователя в сервис</returns>
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserDTO dto)
    {
        //Идентификация пользователя для убеждения, что он не существует
        User? tryUser = await _userRepo.ReadAsync(manipulations: new DataManipulationDTO()
        {
            Filters = new Dictionary<string, object>
            {
                { "Inn", dto.Inn },
                { "Email", dto.Email },
                { "Phone", dto.Phone }
            }
        });
        if (tryUser != null)
            return BadRequest("Пользователь уже существует");

        //Создание пользователя с ролью "User"
        Role? userRole = await _roleRepo.ReadAsync(manipulations: new DataManipulationDTO() 
        { 
            Filters = new() 
            { 
                { "Name", "User" } 
            } 
        });
        
        // Если роль "User" не найдена, создаем её
        if (userRole == null)
        {
            userRole = new Role
            {
                Id = Guid.NewGuid(),
                Name = "User",
                Users = new List<User>()
            };
            await _roleRepo.CreateAsync(userRole);
        }
        
        string salt = _passwordService.GenerateSalt();
        User user = dto.MapToEntity(
            _passwordService.HashSHA256Password(dto.Password, salt),
            salt,
            userRole);

        //Отправка сообщения на почту со ссылкой на подтверждение почты
        try
        {
            await _emailSender.SendEmailAsync(
                user.Email, 
                "Подтверждение почты", 
                _htmlCreator.CreateConfirmEmailHtml(
                    user,
                    HttpContext.Request.Host,
                    _encryptService.Encrypt(user.Id.ToString()))
                );
        }
        catch (Exception ex)
        {
            // Логируем ошибку, но не прерываем регистрацию
            Console.WriteLine($"Ошибка при отправке email подтверждения: {ex.Message}");
        }

        //Отправка запроса на сервис Checko и получение информации о клитенте по ИНН
        try
        {
            HttpClient client = new();
            var checkoKey = "KtZJIyB8lh44tF4P";
            var checkoInfo = await client.GetStringAsync($"https://api.checko.ru/v2/company?key={checkoKey}&inn={user.Inn}");
            JObject jsonObject = JObject.Parse(checkoInfo);

            //Поменять почту на почту компании
            //Отправка сообщения на почту администратора с информацией о новом клиенте
            await _emailSender.SendEmailAsync(user.Email, "Новый клиент", _htmlCreator.CreateNewClientInfoHtml(user, jsonObject));
        }
        catch (Exception ex)
        {
            // Логируем ошибку, но не прерываем регистрацию
            // В production здесь должен быть логгер
            Console.WriteLine($"Ошибка при получении данных из Checko: {ex.Message}");
        }

        //Подтверждение номер телефона????

        //Добавление пользователя в БД
        await _userRepo.CreateAsync(user);
        return Created();
    }
    /// <summary>
    /// Конечная точка для входа
    /// </summary>
    /// <param name="dto">Логин(ИНН, номер телефона или почта) и пароль</param>
    /// <returns>Пара токенов: refresh и access</returns>
    [HttpPost("login")]
    public async Task<ActionResult<TokenRefreshDTO>> Login(LoginUserDTO dto)
    {
        //Идентификация пользователя и проверка его наличия
        User? user = await _userRepo.ReadAsync(
            manipulations: new DataManipulationDTO()
            {
                Filters = new Dictionary<string, object>
                {
                    { "Inn", dto.Login },
                    { "Email", dto.Login },
                    { "Phone", dto.Login }
                }
            }, 
            includes: 
            x => x.Role);
        if (user is null)
            return BadRequest("Такого пользователя нет");

        //Генерация токенов
        var accessToken = _auth.GenerateJwtToken(new Dictionary<string, string>
        {
            { "Id", user.Id.ToString() },
            { "Role", user.Role.Name }
        });
        var refreshToken = _auth.GenerateRefreshToken();
        var refreshTokenExpiryTime = DateTime.UtcNow.AddDays(30);

        //Добавление информации о refresh-токене в БД
        await _userRepo.UpdateAsync(user.Id, new Dictionary<string, object?>
        {
            { "RefreshToken", refreshToken },
            { "RefreshTokenExpireTime" , refreshTokenExpiryTime}
        });
        return Ok(new TokenRefreshDTO(accessToken, refreshToken));
    }
    /// <summary>
    /// Конечная точка для обновления пары токенов
    /// </summary>
    /// <param name="dto">Пара токенов</param>
    /// <returns>Пара новых токенов</returns>
    [HttpPost("refresh")]
    public async Task<ActionResult<TokenRefreshDTO>> RefreshTokens(TokenRefreshDTO dto)
    {
        //Проверка наличия id пользователя в токене
        string? stringUserId = _auth
            .GetPrincipalFromExpiredToken(dto.AccessToken)
            .FindFirstValue("Id");
        if (string.IsNullOrEmpty(stringUserId))
            return BadRequest("Токен некорректный");

        //Поиск пользователя в БД
        User? user = await _userRepo.ReadByIdAsync(new(stringUserId));
        if (user == null)
            return BadRequest("Такого пользователя нет");

        //Проверка времени жизни refresh токена
        if (user.RefreshToken != dto.RefreshToken || user.RefreshTokenExpireTime < DateTime.UtcNow)
            return Unauthorized("Действие токена истекло. Войдите в аккаунт заново");

        // Генерация нового access токена
        var accessToken = _auth.GenerateJwtToken(new Dictionary<string, string>
        {
            { "Id", user.Id.ToString() },
            { "Role", user.Role.Name }
        });
        return Ok(new TokenRefreshDTO(accessToken, dto.RefreshToken));
    }
    /// <summary>
    /// Конечная точка для подтвержедния почты
    /// </summary>
    /// <param name="mailToken">токен с почтой</param>
    /// <returns>Страница подтверждения почты</returns>
    [HttpGet("mail/{mailToken}")]
    public async Task<IActionResult> ConfirmedMail(string mailToken, [FromQuery] bool frontend = false)
    {
        Guid userId;
        try {
            userId = new(_encryptService.Decrypt(mailToken));
        } catch {
            if (frontend) return BadRequest(new { message = "Некорректный токен." });
            return BadRequest("Некорректный токен.");
        }
        User user = await _userRepo.ReadByIdAsync(userId);
        if (user == null)
        {
            if (frontend) return BadRequest(new { message = "Пользователь не найден." });
            return BadRequest("Пользователь не найден");
        }
        if (user.ConfirmEmail == true)
        {
            if (frontend) return Ok(new { message = "Почта уже подтверждена!" });
            return Content("Почта уже подтверждена!", "text/html");
        }
        await _userRepo.UpdateAsync(userId, new Dictionary<string, object?> { { "ConfirmEmail", true } });
        if (frontend)
            return Ok(new { message = "Почта успешно подтверждена!" });
        string htmlBody = string.Empty;
        using (StreamReader reader = new(_appEnvironment.ContentRootPath + "/HTMLs/ConfirmEmailSuccess.razor"))
            htmlBody = reader.ReadToEnd();
        return Content(htmlBody, "text/html");
    }
}
