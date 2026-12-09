using TP.Models;

public class MovieRepository : GenericRepository<Movie, AppDbContext>, IMovieRepository
{
    public MovieRepository(AppDbContext context) : base(context)
    {
    }
}
