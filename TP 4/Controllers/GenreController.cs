using Microsoft.AspNetCore.Mvc;
using TP.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
namespace TP.Controllers
{
   
   [Authorize(Roles = "Admin")]

    public class GenreController : Controller
    {
        // GET: GenreController



        private readonly AppDbContext _context;

        public GenreController(AppDbContext context)=> _context=context;
        public async Task<IActionResult> Index()
        {
            return View(await _context.Genres.AsNoTracking().ToListAsync());
        }

        public IActionResult Create()=> View();
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name")] Genre genre)
        {


            if (ModelState.IsValid)
            {
                _context.Genres.Add(genre);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));

            }
            return View();
        }

    }
}
