using System;
using System.Transactions;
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
        try
        {
            using (var scope = new TransactionScope(TransactionScopeOption.Required,
                new TransactionOptions
                {
                    IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted
                },
                TransactionScopeAsyncFlowOption.Enabled))
            {
                var customerExists = await _rentalContext.Customers
                    .AnyAsync(c => c.Id == customerId);

                if (!customerExists)
                    return (false, "Client introuvable.");

                var updatedRows = await _appContext.Movies
                    .Where(m => m.Id == movieId && m.IsAvailable)
                    .ExecuteUpdateAsync(setters => setters.SetProperty(m => m.IsAvailable, false));

                if (updatedRows == 0)
                {
                    var movieExists = await _appContext.Movies.AnyAsync(m => m.Id == movieId);

                    return movieExists? (false, "Ce film n'est pas disponible.") : (false, "Film introuvable.");
                }

                var rental = new Rental
                {
                    MovieId = movieId,
                    CustomerId = customerId,
                    RentedAt = DateTime.Now
                };

                _rentalContext.Rentals.Add(rental);

                await _rentalContext.SaveChangesAsync();

                scope.Complete();
            }

            return (true, "Location effectuée avec succès.");
        }
        catch (Exception)
        {
            return (false,"La location a échoué. Aucune modification ne doit être conservée.");
        }
    }
}