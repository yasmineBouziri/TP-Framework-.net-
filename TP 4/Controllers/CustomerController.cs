using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TP.Models;

public class CustomerController : Controller
{
    private readonly RentalDbContext _db;

    public CustomerController(RentalDbContext db)
    {
        _db = db;
    }
    public async Task<IActionResult> Index()
{
    var customers = await _db.Customers
        .AsNoTracking()
        .Include(c => c.MembershipType)
        .OrderBy(c => c.Name)
        .ToListAsync();
     
    return View(customers);
}

public async Task<IActionResult> IndexSelect()
{
    var customers = await _db.Customers
        .OrderBy(c => c.Name)
        .Select(c => new CustomerListItemViewModel
        {
            Name = c.Name,
            Email = c.Email,
            MembershipName = c.MembershipType!.Name,
            DiscountPercent = c.MembershipType!.DiscountPercent
        })
        .ToListAsync();

    return View(customers);
}

public IActionResult Create()
{
    LoadMemberships();
    return View();
}

private void LoadMemberships()
{
    ViewBag.Memberships = _db.MembershipTypes
        .AsNoTracking()
        .Select(m => new SelectListItem
        {
            Text = m.Name,
            Value = m.Id.ToString()
        })
        .ToList();
}
[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Create(Customer c)
{
    if (!ModelState.IsValid)
    {
        LoadMemberships();

        ViewBag.Errors = ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .ToList();

        return View(c);
    }

    _db.Customers.Add(c);
    _db.SaveChanges();
    return RedirectToAction(nameof(Index));
}
}
