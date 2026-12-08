using Microsoft.EntityFrameworkCore;
using TP.Models;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _movies;
    private readonly IGenericRepository<Genre> _genres;

    public MovieService(IMovieRepository movies, IGenericRepository<Genre> genres)
    {
     _movies = movies;
     _genres = genres;
    }

    public async Task<List<Movie>> GetByGenreNameAsync(string genreName)
    {
        return await _movies.Query()
            .Include(m => m.Genre)
            .Where(m => m.Genre!.Name == genreName)
            .ToListAsync();
    }

        public async Task<List<Movie>> GetAllOrderedAsync()
        {
          return await _movies.Query()
            .Include(m => m.Genre)
            .OrderBy(m => m.Name)
            .ThenBy(m => m.Genre!.Name)
            .ToListAsync();
        }

        public async Task<List<Movie>> GetByGenreIdAsync(int genreId)
         {
        return await _movies.Query()
            .Include(m => m.Genre)
            .Where(m => m.GenreId == genreId)
            .ToListAsync();
        }

        

         public async Task<List<Movie>> GetAvailableByGenreAsync(int genreId, int page, int pageSize)
    {
        return await _movies.Query()
            .Include(m => m.Genre)
            .Where(m => m.GenreId == genreId && m.IsAvailable)
            .OrderBy(m => m.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
        public async Task<PagedResult<Movie>> GetPagedAsync(string? sortOrder, int page, int pageSize)
    {
       
        if (pageSize < 1) pageSize = 5;
        if (pageSize > 50) pageSize = 50;
        if (page < 1) page = 1;

       
        var query = _movies.Query()
            .Include(m => m.Genre)
            .AsNoTracking();

        
        query = sortOrder switch
        {
            "name_desc"  => query.OrderByDescending(m => m.Name).ThenBy(m => m.Id),
            "genre"      => query.OrderBy(m => m.Genre!.Name).ThenBy(m => m.Id),
            "genre_desc" => query.OrderByDescending(m => m.Genre!.Name).ThenBy(m => m.Id),
            _            => query.OrderBy(m => m.Name).ThenBy(m => m.Id)
        };

        
        var totalItems = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));
        if (page > totalPages) page = totalPages;

       
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        
        return new PagedResult<Movie>
        {
            Items = items,
            Page = page,
            TotalPages = totalPages
        };
    }

        public async Task<List<MovieListItemVm>> GetMovieListAsync()
    {
        return await _movies.Query()
            .Select(m => new MovieListItemVm
            {
                Name = m.Name,
                GenreName = m.Genre!.Name,
                IsAvailable = m.IsAvailable
            })
            .ToListAsync();
    }

        public async Task<List<GenreCountVm>> GetMovieCountByGenreAsync()
    {
       
        var counts = await _movies.Query()
            .GroupBy(m => m.GenreId)
            .Select(g => new { GenreId = g.Key, Count = g.Count() })
            .ToListAsync();

        
        var genres = await _genres.GetAllAsync();

        
        return genres
            .Select(genre => new GenreCountVm
            {
                GenreName = genre.Name,
                MovieCount = counts.FirstOrDefault(c => c.GenreId == genre.Id)?.Count ?? 0
            })
            .OrderByDescending(x => x.MovieCount)
            .ThenBy(x => x.GenreName)
            .ToList();
    }

        public async Task<List<Movie>> SearchAsync(string? keyword, int? genreId, bool onlyAvailable)
    {
        IQueryable<Movie> query = _movies.Query()
            .Include(m => m.Genre);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var k = keyword.Trim().ToLower();
            query = query.Where(m => m.Name.ToLower().Contains(k));
        }

        if (genreId.HasValue)
        {
            query = query.Where(m => m.GenreId == genreId.Value);
        }

        if (onlyAvailable)
        {
            query = query.Where(m => m.IsAvailable);
        }

        return await query
            .OrderBy(m => m.Name)
            .ToListAsync();
    }

        public async Task<bool> CanDeleteGenreAsync(int genreId)
    {
       
        var hasMovies = await _movies.Query().AnyAsync(m => m.GenreId == genreId);

        return !hasMovies;
    }

        public string GetAvailableByGenreSql(int genreId, int page, int pageSize)
    {
        return _movies.Query()
            .Include(m => m.Genre)
            .Where(m => m.GenreId == genreId && m.IsAvailable)
            .OrderBy(m => m.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToQueryString();
    }

    public async Task<List<Movie>> GetAvailableByGenreBadAsync(int genreId, int page, int pageSize)
    {
        var all = await _movies.Query()
            .Include(m => m.Genre)
            .Where(m => m.GenreId == genreId && m.IsAvailable)
            .OrderBy(m => m.Name)
            .ToListAsync();                  
        return all
            .Skip((page - 1) * pageSize)         
            .Take(pageSize)
            .ToList();
    }


    public string GetAvailableByGenreBadSql(int genreId)
    {
        return _movies.Query()
            .Include(m => m.Genre)
            .Where(m => m.GenreId == genreId && m.IsAvailable)
            .OrderBy(m => m.Name)
            .ToQueryString();
    }
}