using Market.Domain.Abstractions.Entities.BusinessEntitiesInterfaces;
using System.Reflection;

namespace Market.Domain.Abstractions.Mapper;

public static class MapperExtension
{
    public static TEntity MapToEntity<TEntity>(this ICreateDTO dto) 
        where TEntity : class, IEntity, new()
    {
        var target = new TEntity();

        var sourceProperties = dto.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var targetProperties = typeof(TEntity).GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var sourceProperty in sourceProperties)
        {
            var targetProperty = targetProperties.FirstOrDefault(p =>
                p.Name == sourceProperty.Name &&
                p.PropertyType == sourceProperty.PropertyType);

            targetProperty?.SetValue(target, sourceProperty.GetValue(dto));
        }
        return target;
    }
    public static TReadDTO MapToRead<TReadDTO, TEntity>(this TEntity source)
         where TEntity : class, IEntity, new()
        where TReadDTO : class, IReadDTO
    {
        // Получаем все конструкторы целевого типа
        var targetConstructor = typeof(TReadDTO).GetConstructors().FirstOrDefault();

        // Получаем параметры конструктора
        var constructorParams = targetConstructor.GetParameters();

        // Создаем массив значений для конструктора
        var parameterValues = new object[constructorParams.Length];

        // Заполняем значения из исходного объекта
        for (int i = 0; i < constructorParams.Length; i++)
        {
            var param = constructorParams[i];
            var sourceProperty = source.GetType().GetProperty(param.Name);

            if (sourceProperty != null)
                parameterValues[i] = sourceProperty.GetValue(source);
            else
            {
                // Если свойство не найдено, проверяем есть ли значение по умолчанию
                if (param.HasDefaultValue)
                    parameterValues[i] = param.DefaultValue;
                else
                    throw new ArgumentException($"Отсутствует значение для параметра {param.Name}");
            }
        }

        // Создаем новый объект через конструктор
        var target = (TReadDTO)targetConstructor.Invoke(parameterValues);

        return target;
    }
    public static Dictionary<string, object?> Map(this IUpdateDTO dto, DateTime? updatedDate = null)
    {
        var result = dto
            .GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(x => x.GetValue(dto, null) != null)
            .ToDictionary(prop => prop.Name, prop => prop.GetValue(dto, null));
        if (updatedDate != null)
            result.Add("UpdatedDate", updatedDate);
        return result;
    }
}