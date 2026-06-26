using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibraryManagementSystem.ViewModels;

public class BookSearchViewModel
{
    public List<Book> Books { get; set; } = new();
    public string? SearchTerm { get; set; }
    public int? GenreId { get; set; }
    public int? AuthorId { get; set; }
    public string? SortBy { get; set; }
    public string? SortOrder { get; set; }

    // Pagination
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => CurrentPage < TotalPages;

    // Select lists
    public SelectList? Genres { get; set; }
    public SelectList? Authors { get; set; }
}
