using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TP.Models;
using TP.Services;
using TP.ViewModels;

namespace TP.Controllers
{
    [Authorize]
    public class RentalController : Controller
    {
        private readonly IRentalService _rentalService;
        private readonly ICustomerAccountService _customerAccount;
        private readonly UserManager<ApplicationUser> _userManager;

        public RentalController(IRentalService rentalService,
            ICustomerAccountService customerAccount,
            UserManager<ApplicationUser> userManager)
        {
            _rentalService = rentalService;
            _customerAccount = customerAccount;
            _userManager = userManager;
        }

        [HttpPost("Rental/Louer/{movieId:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Louer(int movieId)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null)
                return Challenge();

            var customerId = await _customerAccount.EnsureCustomerAsync(userId);
            if (customerId == null)
            {
                TempData["Error"] = "Impossible de trouver votre compte client.";
                return RedirectToAction("Details", "Movie", new { id = movieId });
            }

            var result = await _rentalService.RentAsync(movieId, customerId.Value);
            if (!result.Success)
            {
                TempData["Error"] = result.Error;
                return RedirectToAction("Details", "Movie", new { id = movieId });
            }

            TempData["Success"] = "Location enregistrée.";
            return RedirectToAction(nameof(MesLocations));
        }

        [HttpGet]
        public async Task<IActionResult> MesLocations()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null)
                return Challenge();

            var customerId = await _customerAccount.EnsureCustomerAsync(userId);
            if (customerId == null)
                return View(new List<RentalHistoryItemVm>());

            var history = await _rentalService.GetRentalHistoryAsync(customerId.Value);
            return View(history);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null)
                return Challenge();

            var customerId = await _customerAccount.EnsureCustomerAsync(userId);
            if (customerId == null)
                return NotFound();

            var rental = await _rentalService.GetRentalDetailsAsync(id, customerId.Value);
            return rental == null ? NotFound() : View(rental);
        }
    }
}