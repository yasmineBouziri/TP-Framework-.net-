using TP.Models;

public interface IGenreService
{
    Task<List<Genre>> GetAllAsync();
    Task<Genre?> GetByIdAsync(int id);
    Task CreateAsync(Genre genre);
    Task<bool> UpdateAsync(int id, Genre input);
    Task<bool> DeleteAsync(int id);
}
