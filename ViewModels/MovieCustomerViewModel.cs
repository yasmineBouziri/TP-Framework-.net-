using System;
using movieProject.Models;

namespace movieProject.ViewModels;

public class MovieCustomerViewModel
{
    public Movie Movie { get; set; }
    public List<Customer> Customer { get; set; }
}
