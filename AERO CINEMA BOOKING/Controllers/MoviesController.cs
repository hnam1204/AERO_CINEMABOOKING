using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using AERO_CINEMA_BOOKING.Models;

namespace AERO_CINEMA_BOOKING.Controllers
{
    public class MoviesController : Controller
    {
        private CinemaDbContext db = new CinemaDbContext();

        public ActionResult Index(string keyword, int? genreId, MovieStatus? status)
        {
            var movies = db.Movies
                .Include(m => m.MovieGenres.Select(mg => mg.Genre))
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                movies = movies.Where(m => m.Title.Contains(keyword));
            }

            if (genreId.HasValue)
            {
                movies = movies.Where(m => m.MovieGenres.Any(mg => mg.GenreId == genreId.Value));
            }

            if (status.HasValue)
            {
                movies = movies.Where(m => m.Status == status.Value);
            }

            ViewBag.Genres = db.Genres.OrderBy(g => g.GenreName).ToList();
            ViewBag.Keyword = keyword;
            ViewBag.GenreId = genreId;
            ViewBag.Status = status;

            return View(movies.OrderByDescending(m => m.CreatedAt).ToList());
        }

        public ActionResult NowShowing()
        {
            var movies = db.Movies
                .Include(m => m.MovieGenres.Select(mg => mg.Genre))
                .Where(m => m.Status == MovieStatus.NowShowing)
                .OrderByDescending(m => m.CreatedAt)
                .ToList();

            ViewBag.Title = "Phim đang chiếu";

            return View("Index", movies);
        }

        public ActionResult ComingSoon()
        {
            var movies = db.Movies
                .Include(m => m.MovieGenres.Select(mg => mg.Genre))
                .Where(m => m.Status == MovieStatus.ComingSoon)
                .OrderByDescending(m => m.ReleaseDate)
                .ToList();

            ViewBag.Title = "Phim sắp chiếu";

            return View("Index", movies);
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var movie = db.Movies
                .Include(m => m.MovieGenres.Select(mg => mg.Genre))
                .Include(m => m.Showtimes.Select(s => s.Room))
                .FirstOrDefault(m => m.MovieId == id.Value);

            if (movie == null)
            {
                return HttpNotFound();
            }

            var showtimes = db.Showtimes
                .Include(s => s.Room)
                .Where(s => s.MovieId == id.Value
                         && s.Status == ShowtimeStatus.Available
                         && s.ShowDate >= DateTime.Today)
                .OrderBy(s => s.ShowDate)
                .ThenBy(s => s.StartTime)
                .ToList();

            ViewBag.Showtimes = showtimes;

            return View(movie);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}