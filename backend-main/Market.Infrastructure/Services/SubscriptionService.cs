using Market.Domain.Abstractions.Services;
using Market.Domain.Abstractions.Storage;
using Market.Domain.Entities.BusinessEntities.SubscriptionEntities;
using Market.Domain.Entities.BusinessEntities.UserEntities;

namespace Market.Infrastructure.Services;


public class SubscriptionService(
    IRepository<SubscriptionInfo> subscriptionRepo, 
    IRepository<ActiveSubscription> activeSubscriptionRepo,
    IRepository<User> userRepo,
    IRepository<Role> roleRepo) : ISubscriptionService
{
    private readonly IRepository<SubscriptionInfo> _subscriptionRepo = subscriptionRepo;
    private readonly IRepository<ActiveSubscription> _activeSubscriptionRepo = activeSubscriptionRepo;
    private readonly IRepository<User> _userRepo = userRepo;
    private readonly IRepository<Role> _roleRepo = roleRepo;

    public async Task<bool> IsSubscriptionActive(Guid userId, Guid activeSubscribtionId)
    {
        var subscription = await _activeSubscriptionRepo.ReadByIdAsync(activeSubscribtionId) 
            ?? throw new Exception("Подписка не найдена");

        if (subscription.UserId != userId)
            throw new Exception("Подписка не принадлежит пользователю");

        return subscription.EndDate <= DateTime.UtcNow;
    }

    public async Task Subscribe(Guid userId, Guid subscriptionInfoId)
    {
        // Проверка существования пользователя и автора контента
        var user = await _userRepo.ReadByIdAsync(userId, x => x.Role) 
            ?? throw new Exception("Пользователь не найден");

        var subscriptionInfo = await _subscriptionRepo.ReadByIdAsync(subscriptionInfoId)
            ?? throw new Exception("Подписка не найдена");

        var role = await _roleRepo.ReadByIdAsync(subscriptionInfo.RoleId) 
            ?? throw new Exception("Роль не найдена");

        if(user.Role != null)
        {
            //Если подписка уже есть?
        }

        if(user?.Role?.Name == "ActiveContractor")
        {

        }

        // Создание объекта подписки
        var activeSubscription = new ActiveSubscription
        {
            StartDate = DateTime.UtcNow,
            SubscriptionInfoId = subscriptionInfo.Id,
            UserId = userId,
            EndDate = DateTime.UtcNow + subscriptionInfo.Duration
        };

        await _userRepo.UpdateAsync(userId, new Dictionary<string, object?>
        {
            { "Role", user.Role }
        });

        // Проведение платежа
        //await _paymentService.ProcessPaymentAsync(dto.UserId, dto.Price);

        // Сохранение подписки
        await _activeSubscriptionRepo.CreateAsync(activeSubscription);

        // Отправка уведомления
        //await _emailService.SendSubscriptionConfirmation(user.Email, subscription);
    }

    public async Task Unsubscribe(Guid userId, Guid activeSubscriptionId)
    {
        var activeSubscription = await _activeSubscriptionRepo.ReadByIdAsync(activeSubscriptionId, x => x.SubscriptionInfo) 
            ?? throw new Exception("Подписка не найдена");

        if (activeSubscription.UserId != userId)
            throw new Exception("Подписка не принадлежит пользователю");

        var user = await _userRepo.ReadByIdAsync(userId, x => x.Role)
            ?? throw new Exception("Пользователь не найден");
   
        var role = await _roleRepo.ReadByIdAsync(activeSubscription.SubscriptionInfo.RoleId)
            ?? throw new Exception("Роль не найдена");

        await _userRepo.UpdateAsync(userId, new Dictionary<string, object?>
        {
            { "Roles", user.Role }
        });

        await _activeSubscriptionRepo.DeleteAsync(activeSubscriptionId);

        // Отмена платежа
        //await _paymentService.CancelPaymentAsync(subscription.UserId);

        // Уведомление пользователя
        //await _emailService.SendSubscriptionCancellation(subscription.User.Email,subscription);
    }
}
