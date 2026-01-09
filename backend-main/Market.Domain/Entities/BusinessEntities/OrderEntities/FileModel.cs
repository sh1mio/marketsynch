using Market.Domain.Abstractions.Entities.BusinessEntitiesInterfaces;

namespace Market.Domain.Entities.BusinessEntities.OrderEntities;

public class FileModel : IEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Path { get; set; }

    public Guid OrderId { get; set; }
    public Order Order { get; set; }
}
