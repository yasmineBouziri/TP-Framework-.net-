using Microsoft.EntityFrameworkCore;
using TP.Models;

public class CustomerService : ICustomerService
{
    private readonly IGenericRepository<Customer> _customers;
    private readonly IGenericRepository<MembershipType> _membershipTypes;
    private readonly IUnitOfWork<RentalDbContext> _unitOfWork;

    public CustomerService(
        IGenericRepository<Customer> customers,
        IGenericRepository<MembershipType> membershipTypes,
        IUnitOfWork<RentalDbContext> unitOfWork)
    {
        _customers = customers;
        _membershipTypes = membershipTypes;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<Customer>> GetAllAsync()
    {
        return await _customers.Query()
            .AsNoTracking()
            .Include(c => c.MembershipType)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<List<CustomerListItemViewModel>> GetListItemsAsync()
    {
        return await _customers.Query()
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CustomerListItemViewModel
            {
                Name = c.Name,
                Email = c.Email,
                MembershipName = c.MembershipType == null ? "" : c.MembershipType.Name,
                DiscountPercent = c.MembershipType == null ? 0 : c.MembershipType.DiscountPercent
            })
            .ToListAsync();
    }

    public async Task<List<MembershipType>> GetMembershipTypesAsync()
    {
        return (await _membershipTypes.GetAllAsync()).OrderBy(m => m.Name).ToList();
    }

    public async Task CreateAsync(Customer customer)
    {
        await _customers.AddAsync(customer);
        await _unitOfWork.SaveChangesAsync();
    }
}
