using System;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using movieProject.Models;

namespace movieProject.Services;

public class ReviewService
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewService(IMongoClient client, IOptions<MongoSettings> options)
    {
        var db = client.GetDatabase(options.Value.DatabaseName);
        _reviews = db.GetCollection<Review>("reviews");
    }

    public Task<List<Review>> GetByMovieAsync(int movieId) =>
        _reviews.Find(r => r.MovieId == movieId)
                .SortByDescending(r => r.CreatedAt)
                .ToListAsync();

    public Task AddAsync(Review review) => _reviews.InsertOneAsync(review);

    public Task DeleteByMovieAsync(int movieId) =>
        _reviews.DeleteManyAsync(r => r.MovieId == movieId);

    public async Task<Review?> GetByIdAsync(string id) =>
        await _reviews.Find(r => r.Id == id).FirstOrDefaultAsync();
    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _reviews.DeleteOneAsync(r => r.Id == id);
        return result.DeletedCount > 0;
    }
    public async Task<double> GetAverageRatingAsync(int movieId)
    {
        var reviews = await GetByMovieAsync(movieId);

        if (!reviews.Any())
            return 0;

        return reviews.Average(r => r.Rating);
    }
}
