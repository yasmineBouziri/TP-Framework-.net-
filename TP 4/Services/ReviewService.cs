using System;

namespace TP.Services;

using Microsoft.Extensions.Options;
using MongoDB.Driver;
using TP.Models;

public class ReviewService
{
    private readonly Lazy<IMongoCollection<Review>> _reviews;

    public ReviewService(IOptions<MongoSettings> options)
    {
        var settings = options.Value;
        _reviews = new Lazy<IMongoCollection<Review>>(() =>
        {
            if (string.IsNullOrWhiteSpace(settings.ConnectionString))
                throw new InvalidOperationException("MongoSettings:ConnectionString must be configured through a secret provider.");
            if (string.IsNullOrWhiteSpace(settings.Database))
                throw new InvalidOperationException("MongoSettings:Database must be configured.");

            var client = new MongoClient(settings.ConnectionString);
            return client.GetDatabase(settings.Database).GetCollection<Review>("reviews");
        });
    }

    public async Task<List<Review>> GetByMovieAsync(int movieId)
{
    return await _reviews.Value
        .Find(r => r.MovieId == movieId)
        .SortByDescending(r => r.CreatedAt)
        .ToListAsync();
}

public async Task AddAsync(Review review)
{
    review.CreatedAt = DateTime.UtcNow;
    await _reviews.Value.InsertOneAsync(review);
}

public async Task<double> GetAverageRatingAsync(int movieId)
{
    var ratings = await _reviews.Value
        .Find(r => r.MovieId == movieId)
        .Project(r => r.Rating)
        .ToListAsync();

    return ratings.Count == 0 ? 0 : ratings.Average();
}

}