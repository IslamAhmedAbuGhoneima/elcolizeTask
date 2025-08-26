using BookStore.Data;
using System.ComponentModel.DataAnnotations;

namespace BookStore.Attributes;

public class CanBorrowBookAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {

        var bookCode = value as string;

        var context = validationContext.GetRequiredService<BookContext>();

        var book = context.Books.FirstOrDefault(book => book.Code == bookCode);

        if (book == null)
            return new ValidationResult("This code is wrong there is no book with this code");

        if(book.Copies == book.BorrowedCopies)
            return new ValidationResult("there is no avaliable books with this code all books borrowed");


        return ValidationResult.Success;
    }
}
