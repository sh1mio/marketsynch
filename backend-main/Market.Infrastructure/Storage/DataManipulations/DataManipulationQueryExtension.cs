using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using Market.Domain.Abstractions.Storage;
using Microsoft.EntityFrameworkCore;

namespace Market.Infrastructure.Storage.DataManipulations;

public static class DataManipulationQueryExtension
{
    public static IQueryable<TEntity> Filter<TEntity>(
        this IQueryable<TEntity> query, 
        Dictionary<string, object>? filters = null)
    {
        if (filters == null)
            return query;
        StringBuilder sb = new StringBuilder();
        sb.AppendJoin("||", filters.Index().Select(f => $"{f.Item.Key} == @{f.Index}") );

        return query.Where(sb.ToString(), [.. filters.Values]);
    }

    public static IQueryable<TEntity> Sorting<TEntity>(
        this IQueryable<TEntity> query, 
        string? propertyName, 
        SortEnum sortOrder = SortEnum.Ascending)
    {
        if (string.IsNullOrEmpty(propertyName))
            return query;

            
        return sortOrder switch
        {
            SortEnum.Ascending => query.OrderBy(propertyName),
            SortEnum.Descending => query.OrderBy(propertyName).Reverse()
        };       
    }

    public static IQueryable<TEntity> Including<TEntity>(
        this IQueryable<TEntity> query, 
        Expression<Func<TEntity, object>>[]? includes = null)
        where TEntity : class
    {
        return includes.Aggregate(query, (current, include) => current.Include(include));
    }

    public static IQueryable<TEntity> Pagination<TEntity>(
        this IQueryable<TEntity> query,
        int? pageNumber = null,
        int? pageSize = null)
    {
        if (pageNumber == null || pageSize == null)
            return query;
        return query
                .Skip((pageNumber.Value - 1) * pageSize.Value) 
                .Take(pageSize.Value);
    }

    public static IQueryable<TEntity> Searcher<TEntity>(this IQueryable<TEntity> query, string? search)
    {

        if (string.IsNullOrEmpty(search))
            return query;

        // Создаем список предикатов для каждого строкового свойства
        var predicates = new List<Expression<Func<TEntity, bool>>>();

        // Получаем все публичные строковые свойства сущности
        var stringProperties = typeof(TEntity)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.PropertyType == typeof(string))
            .ToList();

        // Создаем предикат для каждого свойства
        foreach (var property in stringProperties)
        {
            // Создаем параметр для выражения
            var param = Expression.Parameter(typeof(TEntity), "x");

            // Создаем выражение доступа к свойству
            var propertyAccess = Expression.Property(param, property);

            // Создаем выражение Contains
            var containsMethod = typeof(string).GetMethod(
                nameof(string.Contains),
                [typeof(string), typeof(StringComparison)]);

            var predicateBody = Expression.Call(
                propertyAccess,
                containsMethod,
                Expression.Constant(search, typeof(string)),
                Expression.Constant(StringComparison.OrdinalIgnoreCase));

            // Создаем финальный предикат
            var predicate = Expression.Lambda<Func<TEntity, bool>>(
                predicateBody,
                [param]);

            predicates.Add(predicate);
        }

        // Объединяем все предикаты с помощью OR
        if (predicates.Count == 0)
            return query;

        var combinedPredicate = predicates
            .Aggregate((current, next) =>
                Expression.Lambda<Func<TEntity, bool>>(
                    Expression.Or(current.Body, next.Body),
                    current.Parameters));

        return query.Where(combinedPredicate);
    }
}
