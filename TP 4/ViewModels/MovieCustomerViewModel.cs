using System;
using TP.Models;

namespace TP.ViewModels;

public class MovieCustomerViewModel
{
    public Movie Movie{get;set;}
    public List<Customer> Customer {get;set;}
    public bool IsAvailable { get; internal set; }
    public object? Id { get; internal set; }
}
