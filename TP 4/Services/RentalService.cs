using Microsoft.EntityFrameworkCore;
using TP.Models;

public class RentalService : IRentalService
{
    private readonly AppDbContext _catalog;
private readonly RentalDbContext _rental;
private readonly IGenericRepository<Rental> _rentals;
private readonly IMovieRepository _movies;

public RentalService(AppDbContext catalog, RentalDbContext rental,
    IGenericRepository<Rental> rentals, IMovieRepository movies)
{
    _catalog = catalog;
    _rental = rental;
    _rentals = rentals;
    _movies = movies;
}
    public async Task<(bool Success, string? Error)> RentAsync(int movieId, int customerId)
{
    var movie = await _catalog.Movies.FirstOrDefaultAsync(m => m.Id == movieId);
    if (movie == null)
        return (false, "Film introuvable.");

    if (!movie.IsAvailable)
        return (false, "Ce film n'est pas disponible.");

    var customerExists = await _rental.Customers.AnyAsync(c => c.Id == customerId);
    if (!customerExists)
        return (false, "Client introuvable.");


    movie.IsAvailable = false;
    await _catalog.SaveChangesAsync();

    try
    {
        _rental.Rentals.Add(new Rental
        {
            MovieId = movieId,
            CustomerId = customerId,
            RentedAt = DateTime.UtcNow
        });
        await _rental.SaveChangesAsync();
    }
    catch (Exception)
    {
        
    try
    {
        movie.IsAvailable = false;
        await _catalog.SaveChangesAsync();
    }
    catch (DbUpdateConcurrencyException)
    {
        return (false, "Ce film vient d'être loué par un autre client.");
    }

        return (false, "La location a échoué. Réessayez.");
    }

    return (true, null);
}
    public async Task<List<Rental>> GetLastRentalsAsync(int customerId, int n)
    {
        return await _rentals.Query()
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt)
            .Take(n)
            .ToListAsync();
    }

        public async Task<double> GetAverageRentalsPerCustomerAsync()
    {
        
        var counts = await _rentals.Query()
            .GroupBy(r => r.CustomerId)
            .Select(g => g.Count())
            .ToListAsync();

       
        if (counts.Count == 0)
            return 0;

        return counts.Average();
    }

        public async Task<List<MovieRentalCountVm>> GetMostRentedMoviesAsync(int top)
    {
        
        var topRentals = await _rentals.Query()
            .GroupBy(r => r.MovieId)
            .Select(g => new { MovieId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.MovieId)
            .Take(top)
            .ToListAsync();

        
        var movieIds = topRentals.Select(x => x.MovieId).ToList();
        var movies = await _movies.Query()
            .Where(m => movieIds.Contains(m.Id))
            .ToListAsync();

   
        return topRentals
            .Select(x => new MovieRentalCountVm
            {
                Title = movies.FirstOrDefault(m => m.Id == x.MovieId)?.Name ?? "(film supprimé)",
                RentalCount = x.Count
            })
            .ToList();
    }

       public async Task<List<Movie>> GetNeverRentedMoviesAsync()
    {
        
        var rentedIds = await _rentals.Query()
            .Select(r => r.MovieId)
            .Distinct()
            .ToListAsync();

      
        return await _movies.Query()
            .Include(m => m.Genre)
            .Where(m => !rentedIds.Contains(m.Id))
            .OrderBy(m => m.Name)
            .ToListAsync();
    }

        public async Task<List<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId)
    {
       
        var rentals = await _rentals.Query()
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt)
            .ToListAsync();

        var movieIds = rentals.Select(r => r.MovieId).Distinct().ToList();
        var movieNames = await _movies.Query()
            .Where(m => movieIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => m.Name);


        return rentals
            .Select(r => new RentalHistoryItemVm
            {
                MovieTitle = movieNames.TryGetValue(r.MovieId, out var name) ? name : "(film supprimé)",
                RentedAt = r.RentedAt
            })
            .ToList();
    }
}