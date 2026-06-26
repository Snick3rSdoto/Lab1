using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services;

public interface IExcelService
{
    byte[] ExportBooks(IEnumerable<Book> books);
    byte[] ExportReaders(IEnumerable<Reader> readers);
    byte[] ExportLoans(IEnumerable<Loan> loans);
    (List<Book> Books, List<string> Errors) ImportBooks(Stream stream, IEnumerable<Author> authors, IEnumerable<Genre> genres);
    (List<Reader> Readers, List<string> Errors) ImportReaders(Stream stream);
}
