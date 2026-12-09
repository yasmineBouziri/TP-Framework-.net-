using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TP.Models;
using TP.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using TP.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
namespace TP.Controllers
{
    
    
    
    
    public class MovieController : Controller
    {
        
        
        
private readonly AppDbContext _context;
private readonly IRentalService _IRentalService;
private readonly ReviewService _reviewService;
private readonly IMovieService _IMovieService;
private readonly ICustomerAccountService _customerAccount;
public MovieController(AppDbContext context, IRentalService IRentalService, ReviewService reviewService , IMovieService IMovieService ,ICustomerAccountService customerAccount )
{
    _context = context;
    _IRentalService = IRentalService;
    _reviewService = reviewService;
    _IMovieService = IMovieService;
    _customerAccount=customerAccount;
    
}

[Authorize(Roles = "Admin")]
       public IActionResult Create()
{
    LoadGenres();
    return View();
}

private void LoadGenres()
{
    ViewBag.Genres = _context.Genres
        .AsNoTracking()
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
        LoadGenres();
        return View(movie);
    }

    movie.IsAvailable = true;

    _context.Movies.Add(movie);
    await _context.SaveChangesAsync();
    return RedirectToAction(nameof(Index));
}


[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Rent(int id)
{
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
    var customerId = await _customerAccount.EnsureCustomerAsync(userId);
    if (customerId == null)
    {
     TempData["Error"] = "Impossible de trouver votre compte client.";
     return RedirectToAction(nameof(Index));
    }
    var result = await _IRentalService.RentAsync(id, customerId.Value);

    if (result.Success)
        TempData["Success"] = "Location enregistrée.";
    else
        TempData["Error"] = result.Error;

    return RedirectToAction(nameof(Details), new { id });
}
[HttpGet]

[Authorize(Roles = "Admin")]
public async Task<IActionResult> Edit(int id)
{
    var movie = await _context.Movies.FindAsync(id);
    if (movie == null)
        return NotFound();

    ViewData["GenreId"] = new SelectList(_context.Genres, "Id", "Name", movie.GenreId);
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

    var movie = await _context.Movies.FindAsync(id);
    if (movie == null)
        return NotFound();

    if (ModelState.IsValid)
    {
        movie.Name = input.Name;
        movie.GenreId = input.GenreId;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    ViewData["GenreId"] = new SelectList(_context.Genres, "Id", "Name", input.GenreId);
    return View(input);
}

[HttpGet]
[Authorize(Roles = "Admin")]
//[Route("Delete/{id:int}")]
public async Task<IActionResult> Delete(int id)
{
    var movie = await _context.Movies
        .Include(m => m.Genre)
        .AsNoTracking()
        .FirstOrDefaultAsync(m => m.Id == id);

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
    var movie = await _context.Movies.FindAsync(id);

    if (movie != null)
    {
        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();
    }

    return RedirectToAction(nameof(Index));
}

[AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
{
    if (id == null)
        return NotFound();

    var movie = await _context.Movies
        .AsNoTracking()
        .Include(m => m.Genre)
        .FirstOrDefaultAsync(m => m.Id == id);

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
   
    var movieExists = await _context.Movies.AnyAsync(m => m.Id == id);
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
