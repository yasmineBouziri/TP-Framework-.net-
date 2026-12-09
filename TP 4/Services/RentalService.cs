using Microsoft.EntityFrameworkCore;
using TP.Models;

public class RentalService : IRentalService
{
    private readonly IGenericRepository<Rental> _rentals;
    private readonly IGenericRepository<Customer> _customers;
    private readonly IMovieRepository _movies;
    private readonly IUnitOfWork<AppDbContext> _catalogUnitOfWork;
    private readonly IUnitOfWork<RentalDbContext> _rentalUnitOfWork;

    public RentalService(
        IGenericRepository<Rental> rentals,
        IGenericRepository<Customer> customers,
        IMovieRepository movies,
        IUnitOfWork<AppDbContext> catalogUnitOfWork,
        IUnitOfWork<RentalDbContext> rentalUnitOfWork)
    {
        _rentals = rentals;
        _customers = customers;
        _movies = movies;
        _catalogUnitOfWork = catalogUnitOfWork;
        _rentalUnitOfWork = rentalUnitOfWork;
    }

    public async Task<(bool Success, string? Error)> RentAsync(int movieId, int customerId)
    {
        var movie = await _movies.Query().FirstOrDefaultAsync(m => m.Id == movieId);
        if (movie == null)
            return (false, "Film introuvable.");

        if (!movie.IsAvailable)
            return (false, "Ce film n'est pas disponible.");

        var customerExists = await _customers.Query().AnyAsync(c => c.Id == customerId);
        if (!customerExists)
            return (false, "Client introuvable.");
        
        //await Task.Delay(8000);

        movie.IsAvailable = false;
        try
        {
            await _catalogUnitOfWork.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return (false, "Ce film vient d'être loué par un autre client.");
        }

        try
        {
            await _rentals.AddAsync(new Rental
            {
                MovieId = movieId,
                CustomerId = customerId,
                RentedAt = DateTime.UtcNow
            });
            await _rentalUnitOfWork.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            movie.IsAvailable = true;
            await _catalogUnitOfWork.SaveChangesAsync();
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
            var customerCount = await _customers.Query().CountAsync();
            if (customerCount == 0)
                return 0;

        var counts = await _rentals.Query()
            .GroupBy(r => r.CustomerId)
            .Select(g => g.Count())
            .ToListAsync();

            return (double)counts.Sum() / customerCount;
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
                RentalId = r.Id,
                MovieTitle = movieNames.TryGetValue(r.MovieId, out var name) ? name : "(film supprimé)",
                RentedAt = r.RentedAt
            })
            .ToList();
    }

    public async Task<RentalHistoryItemVm?> GetRentalDetailsAsync(int rentalId, int customerId)
    {
        var rental = await _rentals.Query()
            .FirstOrDefaultAsync(r => r.Id == rentalId && r.CustomerId == customerId);
        if (rental == null)
            return null;

        var movie = await _movies.Query()
            .Where(m => m.Id == rental.MovieId)
            .Select(m => m.Name)
            .FirstOrDefaultAsync();

        return new RentalHistoryItemVm
        {
            RentalId = rental.Id,
            MovieTitle = movie ?? "(film supprimé)",
            RentedAt = rental.RentedAt
        };
    }
}