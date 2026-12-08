using Microsoft.Extensions.Options;
using MongoDB.Driver;
using TP.Models;
public class ReviewRepository : IReviewRepository
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewRepository(IOptions<MongoSettings> options)
    {
        var settings = options.Value;

        var client = new MongoClient(settings.ConnectionString);
        var database = client.GetDatabase(settings.Database);

        _reviews = database.GetCollection<Review>("reviews");
    }

    public async Task<List<Review>> GetByMovieAsync(int movieId)
    {
        return await _reviews
            .Find(r => r.MovieId == movieId)
            .SortByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task AddAsync(Review review)
    {
        review.CreatedAt = DateTime.UtcNow;
        await _reviews.InsertOneAsync(review);
    }

    public async Task<List<int>> GetRatingsByMovieAsync(int movieId)
    {
        return await _reviews
            .Find(r => r.MovieId == movieId)
            .Project(r => r.Rating)
            .ToListAsync();
    }
}