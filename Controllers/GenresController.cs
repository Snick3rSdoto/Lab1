using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers;

[Authorize]
public class GenresController : Controller
{
    private readonly ApplicationDbContext _context;

    public GenresController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Genres
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        int pageSize = 10;
        var query = _context.Genres.Include(g => g.Books).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(g => g.Name.Contains(search));
            ViewBag.Search = search;
        }

        int total = await query.CountAsync();
        var genres = await query.OrderBy(g => g.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        ViewBag.TotalCount = total;
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);

        return View(genres);
    }

    // GET: Genres/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var genre = await _context.Genres.Include(g => g.Books).ThenInclude(b => b.Author)
            .FirstOrDefaultAsync(g => g.Id == id);
        if (genre == null) return NotFound();
        return View(genre);
    }

    // GET: Genres/Create
    [Authorize(Roles = "Admin,Librarian")]
    public IActionResult Create() => View();

    // POST: Genres/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Create([Bind("Name")] Genre genre)
    {
        if (ModelState.IsValid)
        {
            if (await _context.Genres.AnyAsync(g => g.Name == genre.Name))
            {
                ModelState.AddModelError("Name", "Жанр з такою назвою вже існує.");
                return View(genre);
            }
            _context.Add(genre);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Жанр успішно додано!";
            return RedirectToAction(nameof(Index));
        }
        return View(genre);
    }

    // GET: Genres/Edit/5
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var genre = await _context.Genres.FindAsync(id);
        if (genre == null) return NotFound();
        return View(genre);
    }

    // POST: Genres/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Genre genre)
    {
        if (id != genre.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(genre);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Жанр успішно оновлено!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Genres.AnyAsync(g => g.Id == genre.Id))
                    return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(genre);
    }

    // GET: Genres/Delete/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var genre = await _context.Genres.Include(g => g.Books).FirstOrDefaultAsync(g => g.Id == id);
        if (genre == null) return NotFound();
        return View(genre);
    }

    // POST: Genres/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var genre = await _context.Genres.FindAsync(id);
        if (genre != null)
        {
            _context.Genres.Remove(genre);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Жанр успішно видалено!";
        }
        return RedirectToAction(nameof(Index));
    }
}
