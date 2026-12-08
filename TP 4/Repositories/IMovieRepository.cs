using TP.Models;
public interface IMovieRepository : IGenericRepository<Movie>
{
    Task<IEnumerable<Movie>> GetByGenreAsync(int genreId);
    Task<IEnumerable<Movie>> GetAvailableAsync();
}