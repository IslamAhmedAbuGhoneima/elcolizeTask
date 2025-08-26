using BookStore.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Controllers;

public class TransactionController(BookContext context) : Controller
{
    public IActionResult Index()
    {
        var borrowedBooks = context.BorrowTransactions.AsQueryable();

        return View(borrowedBooks);
    }

    public IActionResult ReturnBook(Guid id)
    {
        var borrowedBook = 
            context.BorrowTransactions
            .Include(borrowedBook => borrowedBook.Book)
            .FirstOrDefault(trans => trans.Id == id);

        if (borrowedBook == null)
            return NotFound();

        if (borrowedBook.Book.BorrowedCopies == 0)
        {
            TempData["fail"] = $"All copies of book {borrowedBook.Book.Name} are in library";
            return RedirectToAction("Index"); 
        }
        borrowedBook.Book.BorrowedCopies -= 1;
        borrowedBook.ReturnedAt = DateTime.Now;
        context.SaveChanges();

        TempData["success"] = $"User {borrowedBook.UserName} returned book {borrowedBook.Book.Name}";

        return RedirectToAction("Index");
    }
}
