using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieBox.Data;
using MovieBox.Models;

namespace MovieBox.Controllers;

public class MoviesController : Controller
{
    private readonly MovieBoxContext _context;

    public MoviesController(MovieBoxContext context)
    {
        _context = context;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index(MovieSearchViewModel search)
    {
        var movies = await _context.Movies.OrderByDescending(movie => movie.Year).ToListAsync();
        search.Title = string.IsNullOrWhiteSpace(search.Title) ? null : search.Title.Trim();
        search.Genre = string.IsNullOrWhiteSpace(search.Genre) ? null : search.Genre.Trim();
        search.WatchedStatus = string.IsNullOrWhiteSpace(search.WatchedStatus)
            ? "all"
            : search.WatchedStatus;

        if (ModelState.IsValid)
        {
            if (!string.IsNullOrEmpty(search.Title))
            {
                movies = movies
                    .Where(movie => movie.Title.Contains(search.Title, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrEmpty(search.Genre))
            {
                movies = movies
                    .Where(movie => movie.Genre.Contains(search.Genre, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (search.WatchedStatus == "watched")
            {
                movies = movies.Where(movie => movie.IsWatched).ToList();
            }
            else if (search.WatchedStatus == "unwatched")
            {
                movies = movies.Where(movie => !movie.IsWatched).ToList();
            }
        }

        search.Movies = movies;
        return View(search);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("Title,Genre,Year,IsWatched,Notes")] Movie movie)
    {
        if (ModelState.IsValid)
        {
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(movie);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound("Filmi nuk u gjet.");
        }

        var movie = await _context.Movies.FirstOrDefaultAsync(item => item.Id == id);
        if (movie == null)
        {
            return NotFound("Filmi nuk u gjet.");
        }

        return View(movie);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Genre,Year,IsWatched,Notes")] Movie movie)
    {
        if (id != movie.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(movie);
        }

        var existingMovie = await _context.Movies.FindAsync(id);
        if (existingMovie == null)
        {
            return NotFound();
        }

        existingMovie.Title = movie.Title;
        existingMovie.Genre = movie.Genre;
        existingMovie.Year = movie.Year;
        existingMovie.IsWatched = movie.IsWatched;
        existingMovie.Notes = movie.Notes;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movies.FirstOrDefaultAsync(item => item.Id == id);
        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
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
}
