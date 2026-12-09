using Microsoft.EntityFrameworkCore;
using TP.Models;

public class GenreService : IGenreService
{
    private readonly IGenericRepository<Genre> _genres;
    private readonly IUnitOfWork<AppDbContext> _unitOfWork;

    public GenreService(IGenericRepository<Genre> genres, IUnitOfWork<AppDbContext> unitOfWork)
    {
        _genres = genres;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<Genre>> GetAllAsync()
    {
        return (await _genres.GetAllAsync()).OrderBy(g => g.Name).ToList();
    }

    public async Task<Genre?> GetByIdAsync(int id)
    {
        return await _genres.GetByIdAsync(id);
    }

    public async Task CreateAsync(Genre genre)
    {
        await _genres.AddAsync(genre);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(int id, Genre input)
    {
        var genre = await _genres.Query().FirstOrDefaultAsync(g => g.Id == id);
        if (genre == null)
            return false;

        genre.Name = input.Name;
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var genre = await _genres.GetByIdAsync(id);
        if (genre == null)
            return false;

        _genres.Remove(genre);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
}
