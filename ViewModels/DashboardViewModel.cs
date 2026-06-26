namespace LibraryManagementSystem.ViewModels;

public class DashboardViewModel
{
    public int TotalBooks { get; set; }
    public int TotalAuthors { get; set; }
    public int TotalReaders { get; set; }
    public int ActiveLoans { get; set; }
    public int OverdueLoans { get; set; }
    public int TotalGenres { get; set; }

    // Chart data
    public List<string> GenreLabels { get; set; } = new();
    public List<int> GenreBookCounts { get; set; } = new();

    public List<string> TopBooksLabels { get; set; } = new();
    public List<int> TopBooksLoanCounts { get; set; } = new();

    public List<string> MonthlyLabels { get; set; } = new();
    public List<int> MonthlyLoanCounts { get; set; } = new();

    public List<string> TopReadersLabels { get; set; } = new();
    public List<int> TopReadersLoanCounts { get; set; } = new();
}
