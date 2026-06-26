using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers;

[Authorize]
public class BooksController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IExcelService _excelService;

    public BooksController(ApplicationDbContext context, IExcelService excelService)
    {
        _context = context;
        _excelService = excelService;
    }

    // GET: Books
    public async Task<IActionResult> Index(string? search, int? genreId, int? authorId, string? sortBy, string? sortOrder, int page = 1)
    {
        int pageSize = 10;
        var query = _context.Books
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(b => b.Title.Contains(search) || b.ISBN.Contains(search));

        if (genreId.HasValue)
            query = query.Where(b => b.GenreId == genreId);

        if (authorId.HasValue)
            query = query.Where(b => b.AuthorId == authorId);

        sortBy ??= "Title";
        sortOrder ??= "asc";
        ViewBag.SortBy = sortBy;
        ViewBag.SortOrder = sortOrder;
        ViewBag.NextOrder = sortOrder == "asc" ? "desc" : "asc";

        query = sortBy switch
        {
            "ISBN" => sortOrder == "asc" ? query.OrderBy(b => b.ISBN) : query.OrderByDescending(b => b.ISBN),
            "Author" => sortOrder == "asc" ? query.OrderBy(b => b.Author!.LastName) : query.OrderByDescending(b => b.Author!.LastName),
            "Genre" => sortOrder == "asc" ? query.OrderBy(b => b.Genre!.Name) : query.OrderByDescending(b => b.Genre!.Name),
            "Year" => sortOrder == "asc" ? query.OrderBy(b => b.PublicationYear) : query.OrderByDescending(b => b.PublicationYear),
            _ => sortOrder == "asc" ? query.OrderBy(b => b.Title) : query.OrderByDescending(b => b.Title)
        };

        int total = await query.CountAsync();

        var vm = new BookSearchViewModel
        {
            Books = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(),
            SearchTerm = search,
            GenreId = genreId,
            AuthorId = authorId,
            SortBy = sortBy,
            SortOrder = sortOrder,
            CurrentPage = page,
            PageSize = pageSize,
            TotalCount = total,
            Genres = new SelectList(await _context.Genres.OrderBy(g => g.Name).ToListAsync(), "Id", "Name", genreId),
            Authors = new SelectList(await _context.Authors.OrderBy(a => a.LastName).ToListAsync(), "Id", "FullName", authorId)
        };

        return View(vm);
    }

    // GET: Books/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var book = await _context.Books
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .Include(b => b.Loans).ThenInclude(l => l.Reader)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null) return NotFound();
        return View(book);
    }

    // GET: Books/Create
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Create()
    {
        ViewData["AuthorId"] = new SelectList(await _context.Authors.OrderBy(a => a.LastName).ToListAsync(), "Id", "FullName");
        ViewData["GenreId"] = new SelectList(await _context.Genres.OrderBy(g => g.Name).ToListAsync(), "Id", "Name");
        return View();
    }

    // POST: Books/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Create([Bind("Title,ISBN,PublicationYear,Copies,AuthorId,GenreId")] Book book)
    {
        if (ModelState.IsValid)
        {
            _context.Add(book);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Книгу успішно додано!";
            return RedirectToAction(nameof(Index));
        }
        ViewData["AuthorId"] = new SelectList(await _context.Authors.OrderBy(a => a.LastName).ToListAsync(), "Id", "FullName", book.AuthorId);
        ViewData["GenreId"] = new SelectList(await _context.Genres.OrderBy(g => g.Name).ToListAsync(), "Id", "Name", book.GenreId);
        return View(book);
    }

    // GET: Books/Edit/5
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();

        ViewData["AuthorId"] = new SelectList(await _context.Authors.OrderBy(a => a.LastName).ToListAsync(), "Id", "FullName", book.AuthorId);
        ViewData["GenreId"] = new SelectList(await _context.Genres.OrderBy(g => g.Name).ToListAsync(), "Id", "Name", book.GenreId);
        return View(book);
    }

    // POST: Books/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,ISBN,PublicationYear,Copies,AuthorId,GenreId")] Book book)
    {
        if (id != book.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(book);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Книгу успішно оновлено!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Books.AnyAsync(b => b.Id == book.Id))
                    return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["AuthorId"] = new SelectList(await _context.Authors.OrderBy(a => a.LastName).ToListAsync(), "Id", "FullName", book.AuthorId);
        ViewData["GenreId"] = new SelectList(await _context.Genres.OrderBy(g => g.Name).ToListAsync(), "Id", "Name", book.GenreId);
        return View(book);
    }

    // GET: Books/Delete/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var book = await _context.Books
            .Include(b => b.Author).Include(b => b.Genre)
            .FirstOrDefaultAsync(b => b.Id == id);
        if (book == null) return NotFound();
        return View(book);
    }

    // POST: Books/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book != null)
        {
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Книгу успішно видалено!";
        }
        return RedirectToAction(nameof(Index));
    }

    // GET: Books/ExportExcel
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> ExportExcel()
    {
        var books = await _context.Books
            .Include(b => b.Author).Include(b => b.Genre)
            .OrderBy(b => b.Title)
            .ToListAsync();

        var bytes = _excelService.ExportBooks(books);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Books.xlsx");
    }

    // GET: Books/ImportExcel
    [Authorize(Roles = "Admin,Librarian")]
    public IActionResult ImportExcel() => View();

    // POST: Books/ImportExcel
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> ImportExcel(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            ModelState.AddModelError("", "Оберіть файл для імпорту.");
            return View();
        }

        var authors = await _context.Authors.ToListAsync();
        var genres = await _context.Genres.ToListAsync();

        using var stream = file.OpenReadStream();
        var (books, errors) = _excelService.ImportBooks(stream, authors, genres);

        if (books.Any())
        {
            await _context.Books.AddRangeAsync(books);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Успішно імпортовано {books.Count} книг(и).";
        }

        if (errors.Any())
            TempData["Errors"] = string.Join("<br/>", errors);

        return RedirectToAction(nameof(Index));
    }
}
