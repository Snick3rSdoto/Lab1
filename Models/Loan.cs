using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models;

public class Loan
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Оберіть книгу")]
    [Display(Name = "Книга")]
    public int BookId { get; set; }
    public Book? Book { get; set; }

    [Required(ErrorMessage = "Оберіть читача")]
    [Display(Name = "Читач")]
    public int ReaderId { get; set; }
    public Reader? Reader { get; set; }

    [Required(ErrorMessage = "Дата видачі обов'язкова")]
    [DataType(DataType.Date)]
    [Display(Name = "Дата видачі")]
    public DateTime LoanDate { get; set; }

    [Required(ErrorMessage = "Кінцева дата обов'язкова")]
    [DataType(DataType.Date)]
    [Display(Name = "Кінцева дата")]
    public DateTime DueDate { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Дата повернення")]
    public DateTime? ReturnDate { get; set; }

    [Display(Name = "Статус")]
    public bool IsReturned => ReturnDate.HasValue;

    [Display(Name = "Прострочено")]
    public bool IsOverdue => !IsReturned && DueDate < DateTime.Now;
}
