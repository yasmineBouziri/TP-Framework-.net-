using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TP.Models;

[Authorize(Roles = "Admin")]
public class CustomerController : Controller
{
    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _customerService.GetAllAsync());
    }

    public async Task<IActionResult> IndexSelect()
    {
        return View(await _customerService.GetListItemsAsync());
    }

    public async Task<IActionResult> Create()
    {
        await LoadMemberships();
        return View();
    }

    private async Task LoadMemberships()
    {
        ViewBag.Memberships = new SelectList(await _customerService.GetMembershipTypesAsync(), "Id", "Name");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Customer c)
    {
        if (!ModelState.IsValid)
        {
            await LoadMemberships();

            ViewBag.Errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return View(c);
        }

        await _customerService.CreateAsync(c);
        return RedirectToAction(nameof(Index));
    }
}
