using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TP.Models;
using TP.ViewModels;

public class UserManagementService : IUserManagementService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserManagementService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<List<UserListItemVm>> GetUsersAsync()
    {
        return await _userManager.Users
            .OrderBy(user => user.Email)
            .Select(user => new UserListItemVm
            {
                Email = user.Email ?? "",
                City = user.City ?? ""
            })
            .ToListAsync();
    }
}
