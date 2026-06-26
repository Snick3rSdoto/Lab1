using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models;

public class Reader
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

    [Required(ErrorMessage = "Email обов'язковий")]
    [EmailAddress(ErrorMessage = "Невірний формат Email")]
    [StringLength(200, ErrorMessage = "Email не може перевищувати 200 символів")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Невірний формат телефону")]
    [StringLength(20, ErrorMessage = "Телефон не може перевищувати 20 символів")]
    [Display(Name = "Телефон")]
    public string? Phone { get; set; }

    [Display(Name = "Повне ім'я")]
    public string FullName => $"{FirstName} {LastName}";

    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
