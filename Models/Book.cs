using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models;

public class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Назва книги обов'язкова")]
    [StringLength(200, ErrorMessage = "Назва не може перевищувати 200 символів")]
    [Display(Name = "Назва")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "ISBN обов'язковий")]
    [StringLength(20, ErrorMessage = "ISBN не може перевищувати 20 символів")]
    [RegularExpression(@"^(?:ISBN(?:-1[03])?:? )?(?=[0-9X]{10}$|(?=(?:[0-9]+[- ]){3})[- 0-9X]{13}$|97[89][0-9]{10}$|(?=(?:[0-9]+[- ]){4})[- 0-9]{17}$)(?:97[89][- ]?)?[0-9]{1,5}[- ]?[0-9]+[- ]?[0-9]+[- ]?[0-9X]$",
        ErrorMessage = "Невірний формат ISBN")]
    [Display(Name = "ISBN")]
    public string ISBN { get; set; } = string.Empty;

    [Display(Name = "Рік видання")]
    [Range(1000, 2100, ErrorMessage = "Рік видання має бути між 1000 та 2100")]
    public int? PublicationYear { get; set; }

    [Required(ErrorMessage = "Кількість примірників обов'язкова")]
    [Range(0, 10000, ErrorMessage = "Кількість має бути від 0 до 10000")]
    [Display(Name = "Примірників")]
    public int Copies { get; set; }

    [Required(ErrorMessage = "Оберіть автора")]
    [Display(Name = "Автор")]
    public int AuthorId { get; set; }
    public Author? Author { get; set; }

    [Required(ErrorMessage = "Оберіть жанр")]
    [Display(Name = "Жанр")]
    public int GenreId { get; set; }
    public Genre? Genre { get; set; }

    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
