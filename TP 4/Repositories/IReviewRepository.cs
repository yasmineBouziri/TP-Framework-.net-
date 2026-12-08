using TP.Models;
public interface IReviewRepository
{
    Task<List<Review>> GetByMovieAsync(int movieId);
    Task AddAsync(Review review);
    Task<List<int>> GetRatingsByMovieAsync(int movieId);
}