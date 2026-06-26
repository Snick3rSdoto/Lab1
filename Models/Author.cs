using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models;

public class Author
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ім'я обов'язкове")]
    [StringLength(100, ErrorMessage = "Ім'я не може перевищувати 100 символів")]
    [Display(Name = "Ім'я")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Прізвище обов'язкове")]
    [StringLength(100, ErrorMessage = "Прізвище не може перевищувати 100 символів")]
    [Display(Name = "Прізвище")]
    public string LastName { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Дата народження")]
    public DateTime? BirthDate { get; set; }

    [Display(Name = "Повне ім'я")]
    public string FullName => $"{FirstName} {LastName}";

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
