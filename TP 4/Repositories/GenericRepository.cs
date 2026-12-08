using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

public class GenericRepository<T, TContext> : IGenericRepository<T>
    where T : class
    where TContext : DbContext 
{
     private readonly TContext _context;
     private readonly DbSet<T> _dbSet;

    public  GenericRepository(TContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.AsNoTracking().ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.AsNoTracking().Where(predicate).ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public void Remove(T entity)
    {
        _dbSet.Remove(entity);
    }
    public IQueryable<T> Query()
    {
        return _dbSet.AsQueryable();
    }
}