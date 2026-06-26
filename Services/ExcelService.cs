using ClosedXML.Excel;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services;

public class ExcelService : IExcelService
{
    public byte[] ExportBooks(IEnumerable<Book> books)
    {
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Книги");

        // Header
        ws.Cell(1, 1).Value = "ID";
        ws.Cell(1, 2).Value = "Назва";
        ws.Cell(1, 3).Value = "ISBN";
        ws.Cell(1, 4).Value = "Рік видання";
        ws.Cell(1, 5).Value = "Примірників";
        ws.Cell(1, 6).Value = "Автор";
        ws.Cell(1, 7).Value = "Жанр";

        var headerRow = ws.Row(1);
        headerRow.Style.Font.Bold = true;
        headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#2c3e50");
        headerRow.Style.Font.FontColor = XLColor.White;

        int row = 2;
        foreach (var book in books)
        {
            ws.Cell(row, 1).Value = book.Id;
            ws.Cell(row, 2).Value = book.Title;
            ws.Cell(row, 3).Value = book.ISBN;
            ws.Cell(row, 4).Value = book.PublicationYear?.ToString() ?? "";
            ws.Cell(row, 5).Value = book.Copies;
            ws.Cell(row, 6).Value = book.Author?.FullName ?? "";
            ws.Cell(row, 7).Value = book.Genre?.Name ?? "";
            row++;
        }

        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public byte[] ExportReaders(IEnumerable<Reader> readers)
    {
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Читачі");

        ws.Cell(1, 1).Value = "ID";
        ws.Cell(1, 2).Value = "Ім'я";
        ws.Cell(1, 3).Value = "Прізвище";
        ws.Cell(1, 4).Value = "Email";
        ws.Cell(1, 5).Value = "Телефон";

        var headerRow = ws.Row(1);
        headerRow.Style.Font.Bold = true;
        headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#2c3e50");
        headerRow.Style.Font.FontColor = XLColor.White;

        int row = 2;
        foreach (var reader in readers)
        {
            ws.Cell(row, 1).Value = reader.Id;
            ws.Cell(row, 2).Value = reader.FirstName;
            ws.Cell(row, 3).Value = reader.LastName;
            ws.Cell(row, 4).Value = reader.Email;
            ws.Cell(row, 5).Value = reader.Phone ?? "";
            row++;
        }

        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public byte[] ExportLoans(IEnumerable<Loan> loans)
    {
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Видачі");

        ws.Cell(1, 1).Value = "ID";
        ws.Cell(1, 2).Value = "Книга";
        ws.Cell(1, 3).Value = "Читач";
        ws.Cell(1, 4).Value = "Дата видачі";
        ws.Cell(1, 5).Value = "Кінцева дата";
        ws.Cell(1, 6).Value = "Дата повернення";
        ws.Cell(1, 7).Value = "Статус";

        var headerRow = ws.Row(1);
        headerRow.Style.Font.Bold = true;
        headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#2c3e50");
        headerRow.Style.Font.FontColor = XLColor.White;

        int row = 2;
        foreach (var loan in loans)
        {
            ws.Cell(row, 1).Value = loan.Id;
            ws.Cell(row, 2).Value = loan.Book?.Title ?? "";
            ws.Cell(row, 3).Value = loan.Reader?.FullName ?? "";
            ws.Cell(row, 4).Value = loan.LoanDate.ToString("dd.MM.yyyy");
            ws.Cell(row, 5).Value = loan.DueDate.ToString("dd.MM.yyyy");
            ws.Cell(row, 6).Value = loan.ReturnDate?.ToString("dd.MM.yyyy") ?? "Не повернуто";
            ws.Cell(row, 7).Value = loan.IsReturned ? "Повернуто" : (loan.IsOverdue ? "Прострочено" : "Активна");
            row++;
        }

        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public (List<Book> Books, List<string> Errors) ImportBooks(Stream stream, IEnumerable<Author> authors, IEnumerable<Genre> genres)
    {
        var books = new List<Book>();
        var errors = new List<string>();
        var authorList = authors.ToList();
        var genreList = genres.ToList();

        try
        {
            using var workbook = new XLWorkbook(stream);
            var ws = workbook.Worksheets.First();
            var rows = ws.RowsUsed().Skip(1);

            int rowNum = 2;
            foreach (var row in rows)
            {
                try
                {
                    var title = row.Cell(1).GetString().Trim();
                    var isbn = row.Cell(2).GetString().Trim();
                    var yearStr = row.Cell(3).GetString().Trim();
                    var copiesStr = row.Cell(4).GetString().Trim();
                    var authorName = row.Cell(5).GetString().Trim();
                    var genreName = row.Cell(6).GetString().Trim();

                    if (string.IsNullOrWhiteSpace(title))
                    {
                        errors.Add($"Рядок {rowNum}: Назва книги є обов'язковою.");
                        rowNum++;
                        continue;
                    }

                    var author = authorList.FirstOrDefault(a => a.FullName.Equals(authorName, StringComparison.OrdinalIgnoreCase));
                    if (author == null)
                    {
                        errors.Add($"Рядок {rowNum}: Автор '{authorName}' не знайдений.");
                        rowNum++;
                        continue;
                    }

                    var genre = genreList.FirstOrDefault(g => g.Name.Equals(genreName, StringComparison.OrdinalIgnoreCase));
                    if (genre == null)
                    {
                        errors.Add($"Рядок {rowNum}: Жанр '{genreName}' не знайдений.");
                        rowNum++;
                        continue;
                    }

                    int.TryParse(copiesStr, out int copies);
                    int.TryParse(yearStr, out int year);

                    books.Add(new Book
                    {
                        Title = title,
                        ISBN = string.IsNullOrWhiteSpace(isbn) ? "000-0000000000" : isbn,
                        PublicationYear = year > 0 ? year : null,
                        Copies = copies,
                        AuthorId = author.Id,
                        GenreId = genre.Id
                    });
                }
                catch (Exception ex)
                {
                    errors.Add($"Рядок {rowNum}: {ex.Message}");
                }
                rowNum++;
            }
        }
        catch (Exception ex)
        {
            errors.Add($"Помилка читання файлу: {ex.Message}");
        }

        return (books, errors);
    }

    public (List<Reader> Readers, List<string> Errors) ImportReaders(Stream stream)
    {
        var readers = new List<Reader>();
        var errors = new List<string>();

        try
        {
            using var workbook = new XLWorkbook(stream);
            var ws = workbook.Worksheets.First();
            var rows = ws.RowsUsed().Skip(1);

            int rowNum = 2;
            foreach (var row in rows)
            {
                try
                {
                    var firstName = row.Cell(1).GetString().Trim();
                    var lastName = row.Cell(2).GetString().Trim();
                    var email = row.Cell(3).GetString().Trim();
                    var phone = row.Cell(4).GetString().Trim();

                    if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
                    {
                        errors.Add($"Рядок {rowNum}: Ім'я та прізвище є обов'язковими.");
                        rowNum++;
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(email))
                    {
                        errors.Add($"Рядок {rowNum}: Email є обов'язковим.");
                        rowNum++;
                        continue;
                    }

                    readers.Add(new Reader
                    {
                        FirstName = firstName,
                        LastName = lastName,
                        Email = email,
                        Phone = string.IsNullOrWhiteSpace(phone) ? null : phone
                    });
                }
                catch (Exception ex)
                {
                    errors.Add($"Рядок {rowNum}: {ex.Message}");
                }
                rowNum++;
            }
        }
        catch (Exception ex)
        {
            errors.Add($"Помилка читання файлу: {ex.Message}");
        }

        return (readers, errors);
    }
}
