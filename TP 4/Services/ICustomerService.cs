using TP.Models;

public interface ICustomerService
{
    Task<List<Customer>> GetAllAsync();
    Task<List<CustomerListItemViewModel>> GetListItemsAsync();
    Task<List<MembershipType>> GetMembershipTypesAsync();
    Task CreateAsync(Customer customer);
}
