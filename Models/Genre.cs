using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models;

public class Genre
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Назва жанру обов'язкова")]
    [StringLength(100, ErrorMessage = "Назва не може перевищувати 100 символів")]
    [Display(Name = "Назва жанру")]
    public string Name { get; set; } = string.Empty;

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
