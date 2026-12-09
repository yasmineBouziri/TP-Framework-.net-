using Microsoft.AspNetCore.Mvc;
using TP.Models;
using TP.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using TP.Services;
using Microsoft.AspNetCore.Authorization;
namespace TP.Controllers
{
    
    
    
    
    public class MovieController : Controller
    {
        
        
        
private readonly ReviewService _reviewService;
private readonly IMovieService _IMovieService;
public MovieController(ReviewService reviewService, IMovieService IMovieService)
{
    _reviewService = reviewService;
    _IMovieService = IMovieService;
}

[Authorize(Roles = "Admin")]
[ActionName("Create")]
public async Task<IActionResult> create()
{
    await LoadGenres();
    return View();
}

private async Task LoadGenres()
{
    ViewBag.Genres = (await _IMovieService.GetGenresAsync())
        .Select(g => new SelectListItem
        {
            Text = g.Name,
            Value = g.Id.ToString()
        })
        .ToList();
}
        
        // GET: MovieController
       /* public IActionResult Index()
        {
            Movie movie = new Movie{
                Id = 1,
                Name = "Movie 1" 
            };
            List<Movie> movies = new List<Movie>()
            {
                
                new Movie{
                    Id = 2,
                    Name = "Movie 2" 
                },
                new Movie{
                    Id = 3,
                    Name = "Movie 3" 
                },
                new Movie{
                    Id = 4,
                    Name = "Movie 4" 
                },  
            };
            return View(movies);




        }*/

[AllowAnonymous]
public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = 5)
{

    ViewData["CurrentSort"] = sortOrder;
    ViewData["NameSort"] = (string.IsNullOrEmpty(sortOrder) || sortOrder == "name") ? "name_desc" : "name";
    ViewData["GenreSort"] = sortOrder == "genre" ? "genre_desc" : "genre";


    var result = await _IMovieService.GetPagedAsync(sortOrder, page, pageSize);

    ViewData["Page"] = result.Page;
    ViewData["PageSize"] = pageSize;
    ViewData["TotalPages"] = result.TotalPages;

    return View(result.Items);
}
       
       
       
        /*[HttpGet]
        [Route("Create")]
        
        public IActionResult Create()
        {
            ViewData["GenreId"] = new SelectList(_context.Genres, "Id", "Name");
            return View();
        }
       */


[Authorize(Roles = "Admin")]
 [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
{
    if (!ModelState.IsValid)
    {
        await LoadGenres();
        return View(movie);
    }

    await _IMovieService.CreateAsync(movie);
    return RedirectToAction(nameof(Index));
}

[HttpGet]

[Authorize(Roles = "Admin")]
public async Task<IActionResult> Edit(int id)
{
    var movie = await _IMovieService.GetByIdAsync(id);
    if (movie == null)
        return NotFound();

    ViewData["GenreId"] = new SelectList(await _IMovieService.GetGenresAsync(), "Id", "Name", movie.GenreId);
    return View(movie);
}

    [HttpPost]
    [Authorize(Roles = "Admin")]
//[Route("Edit/{id:int}")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId")] Movie input)
{
    if (id != input.Id)
        return BadRequest();

    if (ModelState.IsValid)
    {
        if (!await _IMovieService.UpdateAsync(id, input))
            return NotFound();
        return RedirectToAction(nameof(Index));
    }

    ViewData["GenreId"] = new SelectList(await _IMovieService.GetGenresAsync(), "Id", "Name", input.GenreId);
    return View(input);
}

[HttpGet]
[Authorize(Roles = "Admin")]
//[Route("Delete/{id:int}")]
public async Task<IActionResult> Delete(int id)
{
    var movie = await _IMovieService.GetByIdAsync(id);

    if (movie == null)
        return NotFound();

    return View(movie);
}

[HttpPost]
[Authorize(Roles = "Admin")]
[ActionName("Delete")]
//[Route("Delete/{id:int}")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(int id)
{
    if (!await _IMovieService.DeleteAsync(id))
        return NotFound();

    return RedirectToAction(nameof(Index));
}

[AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
{
    if (id == null)
        return NotFound();

    var movie = await _IMovieService.GetByIdAsync(id.Value);

    if (movie == null)
        return NotFound();

    var vm = new MovieDetailsViewModel
    {
        Movie = movie,
        Reviews = await _reviewService.GetByMovieAsync(movie.Id),
        AverageRating = await _reviewService.GetAverageRatingAsync(movie.Id),
        NewReview = new Review { MovieId = movie.Id }
    };

    return View(vm);
}
   
[HttpPost]
[ValidateAntiForgeryToken]
[Authorize]
public async Task<IActionResult> AddReview(
    int id,
    [Bind("Rating,Comment,Spoiler,Language")] Review review,
    string? tags)
{
   
    var movieExists = await _IMovieService.ExistsAsync(id);
    if (!movieExists)
        return NotFound();

   
    if (review.Rating < 1 || review.Rating > 5)
    {
        TempData["ReviewError"] = "La note doit être comprise entre 1 et 5.";
        return RedirectToAction(nameof(Details), new { id });
    }

    
    review.MovieId = id;
    review.Tags = string.IsNullOrWhiteSpace(tags)
        ? new List<string>()
        : tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

  
    await _reviewService.AddAsync(review);

    TempData["ReviewSuccess"] = "Merci pour votre avis.";
    return RedirectToAction(nameof(Details), new { id });
}



public IActionResult ShowSql()
{
    var good = _IMovieService.GetAvailableByGenreSql(1, 2, 5);
    var bad  = _IMovieService.GetAvailableByGenreBadSql(1);

    var text = "=== GOOD VERSION (Skip/Take before ToList) ===\n" + good +
               "\n\n=== BAD VERSION (ToList too early) ===\n" + bad;
    return Content(text, "text/plain");
}
    }

}
