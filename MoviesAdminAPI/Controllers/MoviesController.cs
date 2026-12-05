using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesAdmin;
using MoviesAdmin.Models;
using MoviesAdminAPI.DTO;

namespace MoviesAdminAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly MoviesAdminContext _context;

        // Constructor
        public MoviesController(MoviesAdminContext context)
        {
            _context = context;
        }

        // GET /api/movies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MoviesAdmin.Models.Movie>>> GetAllMovies()
        {
            // Fetch real movies along with all related tables asynchronously
            var movies = await _context.Movie
                .Include(m => m.Director)
                .Include(m => m.Genre)
                .Include(m => m.AudienceRating)
                .Include(m => m.CriticReviews)
                .ToListAsync();

            return Ok(movies);
        }

        // GET /api/movies/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<object>> GetMovieById(int id)
        {
            var movie = await _context.Movie
                .Include(m => m.Director)
                .Include(m => m.Genre)
                .Include(m => m.AudienceRating)
                .Include(m => m.CriticReviews)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
            {
                return NotFound();
            }

            var publishedReviews = (movie.CriticReviews ?? Enumerable.Empty<CriticReview>())
                .Select(r => new
                {
                    r.Id,
                    CreatorName = r.GetType().GetProperty("CreatorName")?.GetValue(r)?.ToString()
                        ?? r.GetType().GetProperty("ReviewerName")?.GetValue(r)?.ToString()
                        ?? r.GetType().GetProperty("AuthorName")?.GetValue(r)?.ToString()
                        ?? "Anonymous"
                })
                .ToList();

            return Ok(new
            {
                movie.Id,
                movie.Title,
                movie.Synopsis,
                movie.Runtime,
                movie.ImageUrl,
                movie.ReleaseDate,
                movie.DirectorId,
                movie.Director,
                movie.Genre,
                movie.AudienceRating,
                PublishedReviews = publishedReviews
            });
        }
    }
}