using Microsoft.EntityFrameworkCore;
using TP.Models;
public class MovieRepository : GenericRepository<Movie, AppDbContext>, IMovieRepository
{
    private readonly AppDbContext _db;

    public MovieRepository(AppDbContext context) : base(context)
    {
        _db = context;
    }

    public async Task<IEnumerable<Movie>> GetByGenreAsync(int genreId)
    {
        return await _db.Movies
            .Include(m => m.Genre)
            .Where(m => m.GenreId == genreId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Movie>> GetAvailableAsync()
    {
        return await _db.Movies
            .Include(m => m.Genre)
            .Where(m => m.IsAvailable)
            .ToListAsync();
    }
}