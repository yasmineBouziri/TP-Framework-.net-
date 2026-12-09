using System;
using TP.Models;

namespace TP.ViewModels;

public class MovieCustomerViewModel
{
    public Movie Movie{get;set;} = new();
    public List<Customer> Customer {get;set;} = new();
    public bool IsAvailable { get; internal set; }
    public object? Id { get; internal set; }
}
