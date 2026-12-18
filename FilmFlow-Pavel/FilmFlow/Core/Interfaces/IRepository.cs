using System.Linq.Expressions;

namespace FilmFlow.Core.Interfaces;

/// <summary>Repository pattern: Core познава само този интерфейс, а не Entity Framework.</summary>
public interface IRepository<T> where T : class
{
    IQueryable<T> Query();
    Task AddAsync(T entity);
    void Remove(T entity);
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
    Task<int> SaveChangesAsync();
}
