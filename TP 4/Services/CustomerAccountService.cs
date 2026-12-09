using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TP.Models;

public class CustomerAccountService : ICustomerAccountService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IGenericRepository<Customer> _customers;
    private readonly IGenericRepository<MembershipType> _memberships;
    private readonly IUnitOfWork<RentalDbContext> _rentalUow;

    public CustomerAccountService(
        UserManager<ApplicationUser> userManager,
        IGenericRepository<Customer> customers,
        IGenericRepository<MembershipType> memberships,
        IUnitOfWork<RentalDbContext> rentalUow)
    {
        _userManager = userManager;
        _customers = customers;
        _memberships = memberships;
        _rentalUow = rentalUow;
    }

    public async Task<int?> EnsureCustomerAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return null;


        if (user.CustomerId.HasValue) return user.CustomerId;

        var existing = await _customers.Query()
            .FirstOrDefaultAsync(c => c.Email == user.Email);

        int customerId;
        if (existing != null)
        {
            customerId = existing.Id;
        }
        else
        {
           
            var membership = await _memberships.Query()
                .OrderBy(m => m.Id)
                .FirstOrDefaultAsync();
            if (membership == null) return null;

            var customer = new Customer
            {
                Name = user.Email ?? user.UserName ?? "Client",
                Email = user.Email,
                MembershipTypeId = membership.Id
            };
            await _customers.AddAsync(customer);
            await _rentalUow.SaveChangesAsync();
            customerId = customer.Id;
        }

       
        user.CustomerId = customerId;
        await _userManager.UpdateAsync(user);
        return customerId;
    }
}