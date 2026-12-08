using System;
using TP.Models;

namespace TP.ViewModels;

public class MovieDetailsViewModel
{
    public Movie Movie { get; set; } = null!;

    public List<Review> Reviews { get; set; } = new();

    public double AverageRating { get; set; }

    public Review NewReview { get; set; } = new();
}