using System.Linq.Expressions;
using FilmFlow.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FilmFlow.Data;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _db;
    private readonly DbSet<T> _set;

    public Repository(AppDbContext db)
    {
        _db = db;
        _set = db.Set<T>();
    }

    public IQueryable<T> Query() => _set;

    public async Task AddAsync(T entity) => await _set.AddAsync(entity);

    public void Remove(T entity) => _set.Remove(entity);

    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate) => _set.AnyAsync(predicate);

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}
