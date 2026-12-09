using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TP.Models;

namespace TP.Controllers
{
    public class GenreController : Controller
    {
        // GET: GenreController

        private readonly IGenreService _genreService;
        private readonly IMovieService _movieService;

        public GenreController(IGenreService genreService, IMovieService movieService)
        {
            _genreService = genreService;
            _movieService = movieService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            return View(await _genreService.GetAllAsync());
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var genre = await _genreService.GetByIdAsync(id);
            return genre == null ? NotFound() : View(genre);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name")] Genre genre)
        {
            if (!ModelState.IsValid)
                return View(genre);

            await _genreService.CreateAsync(genre);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var genre = await _genreService.GetByIdAsync(id);
            return genre == null ? NotFound() : View(genre);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Genre genre)
        {
            if (id != genre.Id)
                return BadRequest();
            if (!ModelState.IsValid)
                return View(genre);
            if (!await _genreService.UpdateAsync(id, genre))
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var genre = await _genreService.GetByIdAsync(id);
            return genre == null ? NotFound() : View(genre);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!await _movieService.CanDeleteGenreAsync(id))
                return Conflict("A genre with movies cannot be deleted.");
            if (!await _genreService.DeleteAsync(id))
                return NotFound();

            return RedirectToAction(nameof(Index));
        }
    }
}
