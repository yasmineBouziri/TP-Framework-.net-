using System;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace movieProject.Models;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "genre.json");
        var genres = JsonSerializer.Deserialize<List<Genre>>(
            File.ReadAllText(path),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? new List<Genre>();

        modelBuilder.Entity<Genre>().HasData(genres);

        modelBuilder.Entity<Movie>().HasData(
            new Movie { Id = 1, Name = "Inception",    GenreId = 1, IsAvailable = true },
            new Movie { Id = 2, Name = "Gladiator",    GenreId = 1, IsAvailable = true },
            new Movie { Id = 3, Name = "Interstellar", GenreId = 2, IsAvailable = true });
    }
}
