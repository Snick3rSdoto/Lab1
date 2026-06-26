using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers;

[Authorize]
public class ReadersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IExcelService _excelService;

    public ReadersController(ApplicationDbContext context, IExcelService excelService)
    {
        _context = context;
        _excelService = excelService;
    }

    // GET: Readers
    public async Task<IActionResult> Index(string? search, string? sortBy, string? sortOrder, int page = 1)
    {
        int pageSize = 10;
        var query = _context.Readers.Include(r => r.Loans).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(r => r.FirstName.Contains(search) ||
                                     r.LastName.Contains(search) ||
                                     r.Email.Contains(search));
            ViewBag.Search = search;
        }

        sortBy ??= "LastName";
        sortOrder ??= "asc";
        ViewBag.SortBy = sortBy;
        ViewBag.SortOrder = sortOrder;
        ViewBag.NextOrder = sortOrder == "asc" ? "desc" : "asc";

        query = sortBy switch
        {
            "FirstName" => sortOrder == "asc" ? query.OrderBy(r => r.FirstName) : query.OrderByDescending(r => r.FirstName),
            "Email" => sortOrder == "asc" ? query.OrderBy(r => r.Email) : query.OrderByDescending(r => r.Email),
            _ => sortOrder == "asc" ? query.OrderBy(r => r.LastName) : query.OrderByDescending(r => r.LastName)
        };

        int total = await query.CountAsync();
        var readers = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        ViewBag.TotalCount = total;
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);

        return View(readers);
    }

    // GET: Readers/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var reader = await _context.Readers
            .Include(r => r.Loans).ThenInclude(l => l.Book)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reader == null) return NotFound();
        return View(reader);
    }

    // GET: Readers/Create
    [Authorize(Roles = "Admin,Librarian")]
    public IActionResult Create() => View();

    // POST: Readers/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Create([Bind("FirstName,LastName,Email,Phone")] Reader reader)
    {
        if (ModelState.IsValid)
        {
            if (await _context.Readers.AnyAsync(r => r.Email == reader.Email))
            {
                ModelState.AddModelError("Email", "Читач з таким Email вже існує.");
                return View(reader);
            }
            _context.Add(reader);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Читача успішно додано!";
            return RedirectToAction(nameof(Index));
        }
        return View(reader);
    }

    // GET: Readers/Edit/5
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var reader = await _context.Readers.FindAsync(id);
        if (reader == null) return NotFound();
        return View(reader);
    }

    // POST: Readers/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Edit(int id, [Bind("Id,FirstName,LastName,Email,Phone")] Reader reader)
    {
        if (id != reader.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(reader);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Читача успішно оновлено!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Readers.AnyAsync(r => r.Id == reader.Id))
                    return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(reader);
    }

    // GET: Readers/Delete/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var reader = await _context.Readers.Include(r => r.Loans).FirstOrDefaultAsync(r => r.Id == id);
        if (reader == null) return NotFound();
        return View(reader);
    }

    // POST: Readers/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var reader = await _context.Readers.FindAsync(id);
        if (reader != null)
        {
            _context.Readers.Remove(reader);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Читача успішно видалено!";
        }
        return RedirectToAction(nameof(Index));
    }

    // GET: Readers/ExportExcel
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> ExportExcel()
    {
        var readers = await _context.Readers.OrderBy(r => r.LastName).ToListAsync();
        var bytes = _excelService.ExportReaders(readers);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Readers.xlsx");
    }

    // GET: Readers/ImportExcel
    [Authorize(Roles = "Admin,Librarian")]
    public IActionResult ImportExcel() => View();

    // POST: Readers/ImportExcel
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

        using var stream = file.OpenReadStream();
        var (readers, errors) = _excelService.ImportReaders(stream);

        if (readers.Any())
        {
            // Filter out duplicates by email
            var existingEmails = await _context.Readers.Select(r => r.Email).ToListAsync();
            var newReaders = readers.Where(r => !existingEmails.Contains(r.Email)).ToList();
            if (newReaders.Any())
            {
                await _context.Readers.AddRangeAsync(newReaders);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Успішно імпортовано {newReaders.Count} читач(ів).";
            }
            else
            {
                TempData["Warning"] = "Усі читачі з файлу вже існують в системі.";
            }
        }

        if (errors.Any())
            TempData["Errors"] = string.Join("<br/>", errors);

        return RedirectToAction(nameof(Index));
    }
}
