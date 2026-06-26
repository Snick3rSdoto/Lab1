using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers;

[Authorize]
public class AuthorsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AuthorsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Authors
    public async Task<IActionResult> Index(string? search, string? sortBy, string? sortOrder, int page = 1)
    {
        int pageSize = 10;
        var query = _context.Authors.Include(a => a.Books).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(a => a.FirstName.Contains(search) || a.LastName.Contains(search));
            ViewBag.Search = search;
        }

        sortBy ??= "LastName";
        sortOrder ??= "asc";
        ViewBag.SortBy = sortBy;
        ViewBag.SortOrder = sortOrder;
        string nextOrder = sortOrder == "asc" ? "desc" : "asc";
        ViewBag.NextOrder = nextOrder;

        query = sortBy switch
        {
            "FirstName" => sortOrder == "asc" ? query.OrderBy(a => a.FirstName) : query.OrderByDescending(a => a.FirstName),
            "BirthDate" => sortOrder == "asc" ? query.OrderBy(a => a.BirthDate) : query.OrderByDescending(a => a.BirthDate),
            _ => sortOrder == "asc" ? query.OrderBy(a => a.LastName) : query.OrderByDescending(a => a.LastName)
        };

        int total = await query.CountAsync();
        var authors = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        ViewBag.TotalCount = total;
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);
        ViewBag.PageSize = pageSize;

        return View(authors);
    }

    // GET: Authors/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var author = await _context.Authors
            .Include(a => a.Books).ThenInclude(b => b.Genre)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (author == null) return NotFound();
        return View(author);
    }

    // GET: Authors/Create
    [Authorize(Roles = "Admin,Librarian")]
    public IActionResult Create() => View();

    // POST: Authors/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Create([Bind("FirstName,LastName,BirthDate")] Author author)
    {
        if (ModelState.IsValid)
        {
            _context.Add(author);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Автора успішно додано!";
            return RedirectToAction(nameof(Index));
        }
        return View(author);
    }

    // GET: Authors/Edit/5
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var author = await _context.Authors.FindAsync(id);
        if (author == null) return NotFound();
        return View(author);
    }

    // POST: Authors/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Edit(int id, [Bind("Id,FirstName,LastName,BirthDate")] Author author)
    {
        if (id != author.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(author);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Автора успішно оновлено!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Authors.AnyAsync(a => a.Id == author.Id))
                    return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(author);
    }

    // GET: Authors/Delete/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var author = await _context.Authors.Include(a => a.Books).FirstOrDefaultAsync(a => a.Id == id);
        if (author == null) return NotFound();
        return View(author);
    }

    // POST: Authors/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author != null)
        {
            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Автора успішно видалено!";
        }
        return RedirectToAction(nameof(Index));
    }
}
