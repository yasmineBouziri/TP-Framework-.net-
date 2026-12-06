using System;

namespace movieProject.ViewModels;

public class CustomerListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string MembershipName { get; set; } = "";
    public decimal Discount { get; set; }
}
