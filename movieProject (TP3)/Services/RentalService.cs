using System;
using Microsoft.EntityFrameworkCore;
using movieProject.Models;
namespace movieProject.Services;

public class RentalService
{
    private readonly ApplicationDbContext _appContext;
    private readonly RentalDbContext _rentalContext;

    public RentalService(ApplicationDbContext appContext, RentalDbContext rentalContext)
    {
        _appContext = appContext;
        _rentalContext = rentalContext;
    }

    public async Task<(bool Success, string Message)> RentAsync(int movieId, int customerId)
    {
        var movie = await _appContext.Movies.FirstOrDefaultAsync(m => m.Id == movieId);

        if (movie == null)
            return (false, "Film introuvable.");

        if (!movie.IsAvailable)
            return (false, "Ce film n'est pas disponible.");

        var customer = await _rentalContext.Customers.FirstOrDefaultAsync(c => c.Id == customerId);

        if (customer == null)
            return (false, "Client introuvable.");

        var rental = new Rental
        {
            MovieId = movieId,
            CustomerId = customerId,
            RentedAt = DateTime.Now
        };

        _rentalContext.Rentals.Add(rental);

        try
        {
            await _rentalContext.SaveChangesAsync();

            movie.IsAvailable = false;
            await _appContext.SaveChangesAsync();

            return (true, "Location effectuée avec succès.");
        }
        catch
        {
            _rentalContext.Rentals.Remove(rental);

            try
            {
                await _rentalContext.SaveChangesAsync();
            }
            catch
            {
            }

            return (false, "Une erreur est survenue pendant la location.");
        }
    }
}