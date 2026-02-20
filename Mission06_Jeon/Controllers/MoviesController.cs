using Microsoft.AspNetCore.Mvc;
using Mission06_Jeon.Models;

// Controller responsible for handling movie-related pages,
// including adding, editing, deleting movies and displaying the movie collection.

namespace Mission06_Jeon.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieContext _context;

        public MoviesController(MovieContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult AddMovie()
        {
            ViewBag.Categories = _context.Categories
                .OrderBy(c => c.CategoryName)
                .ToList();

            return View();
        }

        [HttpPost]
        public IActionResult AddMovie(Movie response)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Add(response);
                _context.SaveChanges();
                return View("Confirmation", response);
            }

            // If validation fails, redisplay the form with errors
            return View(response);
        }
        
        public IActionResult MovieList()
        {
            var movies = _context.Movies
                .OrderBy(m => m.MovieId)
                .ToList();

            return View(movies);
        }
        
        public IActionResult Edit(int id)
        {
            var movie = _context.Movies.Find(id);
            return View(movie);
        }
        
        [HttpPost]
        public IActionResult Edit(Movie updatedMovie)
        {
            _context.Update(updatedMovie);
            _context.SaveChanges();

            return RedirectToAction("MovieList");
        }
        
        public IActionResult Delete(int id)
        {
            var movie = _context.Movies.Find(id);
            return View(movie);
        }
        
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int MovieId)
        {
            var movie = _context.Movies.Find(MovieId);
            _context.Movies.Remove(movie);
            _context.SaveChanges();

            return RedirectToAction("MovieList");
        }
    }
}