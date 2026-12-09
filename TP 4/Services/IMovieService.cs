using TP.Models;
public interface IMovieService
{
    Task<List<Genre>> GetGenresAsync();
    Task<Movie?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task CreateAsync(Movie movie);
    Task<bool> UpdateAsync(int id, Movie input);
    Task<bool> DeleteAsync(int id);
    Task<List<Movie>> GetByGenreNameAsync(string genreName);
    Task<List<Movie>> GetAllOrderedAsync();
    Task<List<Movie>> GetByGenreIdAsync(int genreId);
    Task<List<Movie>> GetAvailableByGenreAsync(int genreId, int page, int pageSize);
    Task<PagedResult<Movie>> GetPagedAsync(string? sortOrder, int page, int pageSize);
    Task<List<MovieListItemVm>> GetMovieListAsync();
    Task<List<GenreCountVm>> GetMovieCountByGenreAsync();
    Task<List<Movie>> SearchAsync(string? keyword, int? genreId, bool onlyAvailable);
    Task<bool> CanDeleteGenreAsync(int genreId);
    string GetAvailableByGenreSql(int genreId, int page, int pageSize);
    Task<List<Movie>> GetAvailableByGenreBadAsync(int genreId, int page, int pageSize);
    string GetAvailableByGenreBadSql(int genreId);
}