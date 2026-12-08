using System;
using Microsoft.EntityFrameworkCore;

namespace TP.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres=> Set<Genre>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Action" },
            new Genre { Id = 2, Name = "Drame" },
            new Genre { Id = 3, Name = "Comédie" });

            modelBuilder.Entity<Movie>().HasData(
    new Movie { Id = 1, Name = "Inception",    GenreId = 4, IsAvailable = true },
    new Movie { Id = 2, Name = "Gladiator",    GenreId = 1, IsAvailable = true },
    new Movie { Id = 3, Name = "Interstellar", GenreId = 4, IsAvailable = true });
    }
}
