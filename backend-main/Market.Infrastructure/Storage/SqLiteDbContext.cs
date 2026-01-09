using Market.Domain.Abstractions.Services;
using Market.Domain.Entities.BusinessEntities.CommentEntities;
using Market.Domain.Entities.BusinessEntities.OrderEntities;
using Market.Domain.Entities.BusinessEntities.SubscriptionEntities;
using Market.Domain.Entities.BusinessEntities.UserEntities;
using Microsoft.EntityFrameworkCore;

namespace Market.Infrastructure.Storage;

public class SqLiteDbContext : DbContext
{
    private readonly IAuthService _authService;
    private readonly IPasswordService _passwordService;
    public DbSet<Comment> Comments { get; set; } = null!;

    public DbSet<Direction> Directions { get; set; } = null!;
    public DbSet<Location> Locations { get; set; }= null!;
    public DbSet<Order> Orders { get; set; }= null!;
    public DbSet<SubDirection> SubDirections { get; set; }= null!;
    public DbSet<FileModel> Files { get; set; } = null!;

    public DbSet<SubscriptionInfo> SubscriptionInfos { get; set; }= null!;

    public DbSet<ActiveSubscription> ActiveSubscriptions { get; set; }= null!;
    public DbSet<Role> Roles { get; set; }= null!;
    public DbSet<User> Users { get; set; }= null!;

    public SqLiteDbContext(IAuthService authService, IPasswordService passwordService)
    {
        _authService = authService;
        _passwordService = passwordService;
        var isInit = Database.EnsureCreated();
        if(isInit)
            InitData();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data source = DataBase/market.db");
    }

    public void InitData()
    {
        var userRole = new Role() 
        { 
            Id = Guid.NewGuid(), 
            Name = "User" 
        };
        var activeCustomerRole = new Role() 
        { 
            Id = Guid.NewGuid(), 
            Name = "ActiveCustomer" 
        };
        var activeContractorRole = new Role() 
        { 
            Id = Guid.NewGuid(), 
            Name = "ActiveContractor" 
        };
        var adminRole = new Role() 
        { 
            Id = Guid.NewGuid(), 
            Name = "Admin" 
        };

        Roles.AddRange(userRole,
            activeCustomerRole,
            activeContractorRole,
            adminRole);

        List<Direction> directions = [
        new Direction { Id = Guid.NewGuid(), Name = "Наружная реклама" },
        new Direction { Id = Guid.NewGuid(), Name = "Реклама в помещениях" },
        new Direction { Id = Guid.NewGuid(), Name = "Реклама на транспорте" },
        new Direction { Id = Guid.NewGuid(), Name = "Производство" },
        new Direction { Id = Guid.NewGuid(), Name = "Event" },
        new Direction { Id = Guid.NewGuid(), Name = "Инернет-маркетинг" },
        new Direction { Id = Guid.NewGuid(), Name = "Дизайн и брендинг" },
        new Direction { Id = Guid.NewGuid(), Name = "PR и СМИ" },
        new Direction { Id = Guid.NewGuid(), Name = "Маркетинг" }
        ];
        Directions.AddRange(directions);

        List<SubDirection> subDirections = [
            new SubDirection { Id = Guid.NewGuid(), Name = "Билборды", DirectionId = directions[0].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Экраны", DirectionId = directions[0].Id},
            new SubDirection { Id = Guid.NewGuid(), Name = "Сити-форматы", DirectionId = directions[0].Id},
            new SubDirection { Id = Guid.NewGuid(), Name = "Афиши", DirectionId = directions[0].Id},
            new SubDirection { Id = Guid.NewGuid(), Name = "Расклейка листовок", DirectionId = directions[0].Id},
            new SubDirection { Id = Guid.NewGuid(), Name = "другое", DirectionId = directions[0].Id},

            new SubDirection { Id = Guid.NewGuid(), Name = "Бизнес-центры", DirectionId = directions[1].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Многоквартирные дома", DirectionId = directions[1].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Почта России", DirectionId = directions[1].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Магазины", DirectionId = directions[1].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "ТРЦ", DirectionId = directions[1].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "другое", DirectionId = directions[1].Id },

            new SubDirection { Id = Guid.NewGuid(), Name = "Трамваи", DirectionId = directions[2].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Автобусы", DirectionId = directions[2].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Тролейбусы", DirectionId = directions[2].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Метрополитен", DirectionId = directions[2].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Такси", DirectionId = directions[2].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "РЖД", DirectionId = directions[2].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Авиа", DirectionId = directions[2].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Другое", DirectionId = directions[2].Id },

            new SubDirection { Id = Guid.NewGuid(), Name = "Вывески", DirectionId = directions[3].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Таблички", DirectionId = directions[3].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Световые короба", DirectionId = directions[3].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Полиграфия", DirectionId = directions[3].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Баннера", DirectionId = directions[3].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Информационные стенды", DirectionId = directions[3].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Штендеры", DirectionId = directions[3].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Другое", DirectionId = directions[3].Id },

            new SubDirection { Id = Guid.NewGuid(), Name = "Организация мероприятий", DirectionId = directions[4].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Спонсорство и партнерсво", DirectionId = directions[4].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Презентации", DirectionId = directions[4].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Фото/видеосъемка", DirectionId = directions[4].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "другое", DirectionId = directions[4].Id },

            new SubDirection { Id = Guid.NewGuid(), Name = "Создание сайтов и приложений", DirectionId = directions[5].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "SEO", DirectionId = directions[5].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Контекстная реклама", DirectionId = directions[5].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Реклама на сайтах", DirectionId = directions[5].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Внедрение CRM", DirectionId = directions[5].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "SERM-маркетинг", DirectionId = directions[5].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Аудио/видео реклама", DirectionId = directions[5].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Таргетированная реклама", DirectionId = directions[5].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Смс/аудио/wa рассылки", DirectionId = directions[5].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Блогинг", DirectionId = directions[5].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Другое", DirectionId = directions[5].Id },

            new SubDirection { Id = Guid.NewGuid(), Name = "Создание брендбука", DirectionId = directions[6].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Ребрендинг", DirectionId = directions[6].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Дизайн - сопровождение", DirectionId = directions[6].Id },

            new SubDirection { Id = Guid.NewGuid(), Name = "Печатные издания", DirectionId = directions[6].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Информационные сетевые ресурсы ", DirectionId = directions[6].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Радио", DirectionId = directions[6].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "ТВ", DirectionId = directions[6].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Другое", DirectionId = directions[6].Id },

            new SubDirection { Id = Guid.NewGuid(), Name = "Разработка стартегии", DirectionId = directions[7].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "SMM стратегия", DirectionId = directions[7].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Создание книги продаж", DirectionId = directions[7].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Аналитика и исследования", DirectionId = directions[7].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Медиапланирование", DirectionId = directions[7].Id },
            new SubDirection { Id = Guid.NewGuid(), Name = "Другое", DirectionId = directions[7].Id },
            ];
        SubDirections.AddRange(subDirections);

        var salt = _passwordService.GenerateSalt();
        var hashPassword = _passwordService.HashSHA256Password("05968902", salt);
        var refreshToken = _authService.GenerateRefreshToken();

        var admin = new User()
        {
            Id = Guid.NewGuid(),
            CompanyName = "Синхрон Маркет",
            Inn = "Не обязательно для админа",
            FirstName = "Старцев",
            Name = "Кирилл",
            Patronymic = "Максимович",
            Email = "s.t.a.r.t.s.e.v.it@yandex.ru",
            Phone = "8(922)579-56-96",
            HashPassword = hashPassword,
            Salt = salt,
            ImgUrl = null,
            PersonalDataConsent = true,
            InfoAdConsent = true,
            IsModerated = true,
            CreatedDate = DateTime.UtcNow,
            UpdatedDate = null,
            RefreshToken = refreshToken,
            RefreshTokenExpireTime = DateTime.UtcNow.AddDays(30),
            Role = adminRole
        };
        Users.AddRange(admin);
        
        var ekat = new Location()
        { Id = Guid.NewGuid(), Name = "Екатеринбург" };
        Locations.Add(ekat);

        var order = new Order()
        {
            Id = Guid.NewGuid(),
            Title = "Test",
            Description = "Test",
            DeadLine = new DateOnly(),
            CreatedDate = DateTime.UtcNow,
            LocationId = ekat.Id,
            UserId = admin.Id,
            DirectionId = directions[0].Id,
            SubDirectionId = subDirections[0].Id,
        };
        Orders.Add(order);
        SaveChanges();
    }
}
