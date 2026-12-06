using System;
using movieProject.Models;

namespace movieProject.ViewModels;

public class MovieDetailsViewModel
{
    public Movie Movie { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();
    public double AverageRating { get; set; }
}
