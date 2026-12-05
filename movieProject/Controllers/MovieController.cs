using Microsoft.AspNetCore.Mvc;
using movieProject.Models;
using movieProject.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using movieProject.Services;
using MongoDB.Bson;

namespace movieProject.Controllers
{
    [Route("Movie")]
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ReviewService _reviews;

        public MovieController(ApplicationDbContext context, ReviewService reviews)
        {
            _context = context;
            _reviews = reviews;
        }

        [Route("Index1")]
        //TP1
        public IActionResult Index1()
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
        }

        [Route("")]
        [Route("Index")]
        public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = 5)
        {
            if (pageSize < 1) pageSize = 5;
            if (pageSize > 50) pageSize = 50;
            if (page < 1) page = 1;

            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSort"] = (string.IsNullOrEmpty(sortOrder) || sortOrder == "name") ? "name_desc" : "name";
            ViewData["GenreSort"] = sortOrder == "genre" ? "genre_desc" : "genre";

            var query = _context.Movies.Include(m => m.Genre).AsNoTracking();

            query = sortOrder switch
            {
                "name_desc"  => query.OrderByDescending(m => m.Name).ThenBy(m => m.Id),
                "genre"      => query.OrderBy(m => m.Genre!.Name).ThenBy(m => m.Id),
                "genre_desc" => query.OrderByDescending(m => m.Genre!.Name).ThenBy(m => m.Id),
                _            => query.OrderBy(m => m.Name).ThenBy(m => m.Id)
            };

            var totalItems = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));
            if (page > totalPages) page = totalPages;

            var movies = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewData["Page"] = page;
            ViewData["PageSize"] = pageSize;
            ViewData["TotalPages"] = totalPages;

            return View(movies);
        }

        [HttpGet]
        [Route("Create")]
        public IActionResult Create()
        {
            ViewData["GenreId"] = new SelectList(_context.Genres, "Id", "Name");
            return View();
        }
        
        [HttpPost]
        [Route("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name, GenreId")] Movie movie)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreId"] = new SelectList(_context.Genres, "Id", "Name");
            return View(movie);
        }

        [HttpGet]
        [Route("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
                return NotFound();

            ViewData["GenreId"] = new SelectList(_context.Genres, "Id", "Name", movie.GenreId);
            return View(movie);
        }

        [HttpPost]
        [Route("Edit/{id:int}")]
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

        [Route("Edit1/{id:int}")]
        public IActionResult Edit1(int id)
        {
            return Content("Test Id: " + id);
        }

        [Route("movie/released/{year:int:length(4)}/{month:int:range(1,12)?}")]
        public IActionResult ByRelease(int year, int month)
        {
            return Content($"Year: {year}, Month: {month}");
        }

        //TP1
        [Route("Details1")]
        public IActionResult Details1()
        {
            var viewModel = new MovieCustomerViewModel();
            viewModel.Movie = new Movie
            {
                Id = 1,
                Name = "Movie 1"
            };
            viewModel.Customer = new List<Customer>
            {
                new Customer
                {
                    Id = 1,
                    Name = "Customer 1"
                },
                new Customer
                {
                    Id = 2,
                    Name = "Customer 2"
                },
                new Customer
                {
                    Id = 3,
                    Name = "Customer 3"
                }
            };
            return View(viewModel);
        }

        [HttpGet]
        [Route("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
                return NotFound();

            return View(movie);
        }

        [Route("Details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _context.Movies
                .Include(m => m.Genre)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
                return NotFound();

            var reviews = await _reviews.GetByMovieAsync(id);

            var viewModel = new MovieDetailsViewModel
            {
                Movie = movie,
                Reviews = reviews
            };

            return View(viewModel);
        }

        [HttpPost]
        [Route("AddReview/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int id, int rating, string? comment, string? tags, List<string>? extraKeys, List<string>? extraValues)
        {
            var exists = await _context.Movies.AnyAsync(m => m.Id == id);
            if (!exists)
                return NotFound();

            if (rating < 0 || rating > 5)
                return RedirectToAction(nameof(Details), new { id });

            var review = new Review
            {
                MovieId = id,
                Rating = rating,
                Comment = comment,
                Tags = (tags ?? "")
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToList()
            };

            var reserved = new HashSet<string>(StringComparer.OrdinalIgnoreCase){
                "_id", "Id", "MovieId", "Rating", "Comment", "Tags", "CreatedAt", "Extra" 
            };

            var extra = new BsonDocument();

            if (extraKeys != null && extraValues != null)
            {
                var count = Math.Min(Math.Min(extraKeys.Count, extraValues.Count), 10);

                for (int i = 0; i < count; i++)
                {
                    var key = extraKeys[i]?.Trim();
                    var value = extraValues[i]?.Trim();

                    if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(value)) continue;
                    if (key.Length > 30 || value.Length > 200) continue;
                    if (key.StartsWith('$') || key.Contains('.') || reserved.Contains(key)) continue;

                    extra[key] = value;
                }
            }

            if (extra.ElementCount > 0)
                review.Extra = extra;
    
            await _reviews.AddAsync(review);

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ActionName("Delete")]
        [Route("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);

            if (movie != null)
            {
                _context.Movies.Remove(movie);
                await _context.SaveChangesAsync();

                await _reviews.DeleteByMovieAsync(id);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Route("DeleteReview/{id:length(24)}")]
        public async Task<IActionResult> DeleteReview(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return NotFound();

            var review = await _reviews.GetByIdAsync(id);
            if (review == null)
                return NotFound();

            var movie = await _context.Movies
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == review.MovieId);

            ViewData["MovieName"] = movie?.Name;
            return View(review);
        }

        [HttpPost]
        [ActionName("DeleteReview")]
        [Route("DeleteReview/{id:length(24)}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteReviewConfirmed(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return NotFound();

            var review = await _reviews.GetByIdAsync(id);
            if (review == null)
                return RedirectToAction(nameof(Index));

            await _reviews.DeleteAsync(id);

            return RedirectToAction(nameof(Details), new { id = review.MovieId });
        }


    }
}
