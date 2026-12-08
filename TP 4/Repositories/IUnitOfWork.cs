public interface IUnitOfWork<TContext>
{
    Task<int> SaveChangesAsync();
}