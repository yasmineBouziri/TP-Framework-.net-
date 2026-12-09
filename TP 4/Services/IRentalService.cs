
using TP.Models;
public interface IRentalService
{
    Task<(bool Success, string? Error)> RentAsync(int movieId, int customerId);
    Task<List<Rental>> GetLastRentalsAsync(int customerId, int n);
    Task<double> GetAverageRentalsPerCustomerAsync();
    Task<List<MovieRentalCountVm>> GetMostRentedMoviesAsync(int top);
    Task<List<Movie>> GetNeverRentedMoviesAsync();
    Task<List<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId);
    Task<RentalHistoryItemVm?> GetRentalDetailsAsync(int rentalId, int customerId);
}