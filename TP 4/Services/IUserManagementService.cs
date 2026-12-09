using TP.ViewModels;

public interface IUserManagementService
{
    Task<List<UserListItemVm>> GetUsersAsync();
}
