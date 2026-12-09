public interface ICustomerAccountService
{
    Task<int?> EnsureCustomerAsync(string userId);
}