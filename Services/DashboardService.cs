using LibraryManagementSystem.Data;
using LibraryManagementSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services;

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _context;

    public DashboardService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardViewModel> GetDashboardDataAsync()
    {
        var now = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
        var vm = new DashboardViewModel
        {
            TotalBooks = await _context.Books.CountAsync(),
            TotalAuthors = await _context.Authors.CountAsync(),
            TotalReaders = await _context.Readers.CountAsync(),
            TotalGenres = await _context.Genres.CountAsync(),
            ActiveLoans = await _context.Loans.CountAsync(l => l.ReturnDate == null),
            OverdueLoans = await _context.Loans.CountAsync(l => l.ReturnDate == null && l.DueDate < now)
        };

        // Books per genre
        var genreStats = await _context.Genres
            .Select(g => new { g.Name, Count = g.Books.Count })
            .OrderByDescending(x => x.Count)
            .ToListAsync();

        vm.GenreLabels = genreStats.Select(g => g.Name).ToList();
        vm.GenreBookCounts = genreStats.Select(g => g.Count).ToList();

        // Top 10 books by loans
        var topBooks = await _context.Books
            .Select(b => new { b.Title, LoanCount = b.Loans.Count })
            .OrderByDescending(b => b.LoanCount)
            .Take(10)
            .ToListAsync();

        vm.TopBooksLabels = topBooks.Select(b => b.Title.Length > 30 ? b.Title[..30] + "..." : b.Title).ToList();
        vm.TopBooksLoanCounts = topBooks.Select(b => b.LoanCount).ToList();

        // Loans per month (last 12 months)
        var startDate = DateTime.SpecifyKind(DateTime.Now.Date.AddMonths(-11), DateTimeKind.Unspecified);
        var loans = await _context.Loans
            .Where(l => l.LoanDate >= startDate)
            .ToListAsync();

        var monthlyData = loans
            .GroupBy(l => new { l.LoanDate.Year, l.LoanDate.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new { Label = $"{g.Key.Month:D2}/{g.Key.Year}", Count = g.Count() })
            .ToList();

        vm.MonthlyLabels = monthlyData.Select(m => m.Label).ToList();
        vm.MonthlyLoanCounts = monthlyData.Select(m => m.Count).ToList();

        // Top readers
        var topReaders = await _context.Readers
            .Select(r => new { Name = r.FirstName + " " + r.LastName, LoanCount = r.Loans.Count })
            .OrderByDescending(r => r.LoanCount)
            .Take(10)
            .ToListAsync();

        vm.TopReadersLabels = topReaders.Select(r => r.Name).ToList();
        vm.TopReadersLoanCounts = topReaders.Select(r => r.LoanCount).ToList();

        return vm;
    }
}
