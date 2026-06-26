using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers;

[Authorize]
public class LoansController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IExcelService _excelService;

    public LoansController(ApplicationDbContext context, IExcelService excelService)
    {
        _context = context;
        _excelService = excelService;
    }

    // GET: Loans
    public async Task<IActionResult> Index(string? search, bool? activeOnly, string? sortBy, string? sortOrder, int page = 1)
    {
        int pageSize = 10;
        var query = _context.Loans
            .Include(l => l.Book)
            .Include(l => l.Reader)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(l => l.Book!.Title.Contains(search) ||
                                     l.Reader!.FirstName.Contains(search) ||
                                     l.Reader!.LastName.Contains(search));
            ViewBag.Search = search;
        }

        if (activeOnly == true)
        {
            query = query.Where(l => l.ReturnDate == null);
            ViewBag.ActiveOnly = true;
        }

        sortBy ??= "LoanDate";
        sortOrder ??= "desc";
        ViewBag.SortBy = sortBy;
        ViewBag.SortOrder = sortOrder;
        ViewBag.NextOrder = sortOrder == "asc" ? "desc" : "asc";

        query = sortBy switch
        {
            "Book" => sortOrder == "asc" ? query.OrderBy(l => l.Book!.Title) : query.OrderByDescending(l => l.Book!.Title),
            "Reader" => sortOrder == "asc" ? query.OrderBy(l => l.Reader!.LastName) : query.OrderByDescending(l => l.Reader!.LastName),
            "DueDate" => sortOrder == "asc" ? query.OrderBy(l => l.DueDate) : query.OrderByDescending(l => l.DueDate),
            _ => sortOrder == "asc" ? query.OrderBy(l => l.LoanDate) : query.OrderByDescending(l => l.LoanDate)
        };

        int total = await query.CountAsync();
        var loans = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        ViewBag.TotalCount = total;
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);

        return View(loans);
    }

    // GET: Loans/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var loan = await _context.Loans
            .Include(l => l.Book).ThenInclude(b => b!.Author)
            .Include(l => l.Book).ThenInclude(b => b!.Genre)
            .Include(l => l.Reader)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (loan == null) return NotFound();
        return View(loan);
    }

    // GET: Loans/Create
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Create()
    {
        ViewData["BookId"] = new SelectList(await _context.Books.OrderBy(b => b.Title).ToListAsync(), "Id", "Title");
        ViewData["ReaderId"] = new SelectList(await _context.Readers.OrderBy(r => r.LastName).ToListAsync(), "Id", "FullName");
        var today = DateTime.SpecifyKind(DateTime.Now.Date, DateTimeKind.Unspecified);
        var loan = new Loan
        {
            LoanDate = today,
            DueDate = today.AddDays(14)
        };
        return View(loan);
    }

    // POST: Loans/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Create([Bind("BookId,ReaderId,LoanDate,DueDate")] Loan loan)
    {
        if (ModelState.IsValid)
        {
            _context.Add(loan);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Видачу успішно зареєстровано!";
            return RedirectToAction(nameof(Index));
        }
        ViewData["BookId"] = new SelectList(await _context.Books.OrderBy(b => b.Title).ToListAsync(), "Id", "Title", loan.BookId);
        ViewData["ReaderId"] = new SelectList(await _context.Readers.OrderBy(r => r.LastName).ToListAsync(), "Id", "FullName", loan.ReaderId);
        return View(loan);
    }

    // GET: Loans/Edit/5
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var loan = await _context.Loans.FindAsync(id);
        if (loan == null) return NotFound();

        ViewData["BookId"] = new SelectList(await _context.Books.OrderBy(b => b.Title).ToListAsync(), "Id", "Title", loan.BookId);
        ViewData["ReaderId"] = new SelectList(await _context.Readers.OrderBy(r => r.LastName).ToListAsync(), "Id", "FullName", loan.ReaderId);
        return View(loan);
    }

    // POST: Loans/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Edit(int id, [Bind("Id,BookId,ReaderId,LoanDate,DueDate,ReturnDate")] Loan loan)
    {
        if (id != loan.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(loan);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Видачу успішно оновлено!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Loans.AnyAsync(l => l.Id == loan.Id))
                    return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["BookId"] = new SelectList(await _context.Books.OrderBy(b => b.Title).ToListAsync(), "Id", "Title", loan.BookId);
        ViewData["ReaderId"] = new SelectList(await _context.Readers.OrderBy(r => r.LastName).ToListAsync(), "Id", "FullName", loan.ReaderId);
        return View(loan);
    }

    // GET: Loans/Delete/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var loan = await _context.Loans
            .Include(l => l.Book).Include(l => l.Reader)
            .FirstOrDefaultAsync(l => l.Id == id);
        if (loan == null) return NotFound();
        return View(loan);
    }

    // POST: Loans/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var loan = await _context.Loans.FindAsync(id);
        if (loan != null)
        {
            _context.Loans.Remove(loan);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Видачу успішно видалено!";
        }
        return RedirectToAction(nameof(Index));
    }

    // POST: Loans/Return/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> Return(int id)
    {
        var loan = await _context.Loans.FindAsync(id);
        if (loan == null) return NotFound();

        loan.ReturnDate = DateTime.SpecifyKind(DateTime.Now.Date, DateTimeKind.Unspecified);
        _context.Update(loan);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Книгу позначено як повернуту!";
        return RedirectToAction(nameof(Index));
    }

    // GET: Loans/ExportExcel
    [Authorize(Roles = "Admin,Librarian")]
    public async Task<IActionResult> ExportExcel()
    {
        var loans = await _context.Loans
            .Include(l => l.Book)
            .Include(l => l.Reader)
            .OrderByDescending(l => l.LoanDate)
            .ToListAsync();

        var bytes = _excelService.ExportLoans(loans);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Loans.xlsx");
    }
}
