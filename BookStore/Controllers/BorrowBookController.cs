using BookStore.Data;
using BookStore.Models;
using BookStore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Controllers
{
    public class BorrowBookController(BookContext context) : Controller
    {

        public IActionResult Index()
        {
            var borrowedBooks = context.BorrowTransactions
                .Include(borrowed => borrowed.Book)
                .Where(borrowed => borrowed.ReturnedAt == null)
                .Select(borrowed =>
                new BorrowedBookDetailsVM
                { 
                    Id = borrowed.Id,
                    UserId = borrowed.UserId, 
                    UserName = borrowed.UserName, 
                    BookCode = borrowed.BoodCode,
                    BookName = borrowed.Book.Name,
                    BorrowedAt = borrowed.BorrowedAt,
                    DateToReturn = borrowed.DateToReturn,
                })
                .ToList();

            return View(borrowedBooks);
        }

        public IActionResult BorrowBook()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BorrowBook(BorrowBookVM model)
        {
            if(!ModelState.IsValid) 
                return View(model);

            var book = context.Books.FirstOrDefault(book => book.Code == model.BookCode);

            if (book == null)
            {
                ModelState.AddModelError("", "This code is wrong there is no book with this code");
                return View(model);
            }
            else if (book.Copies == book.BorrowedCopies)
            {
                ModelState.AddModelError("", "There is no avaliable books with this code all books borrowed");
                return View(model);
            }

            if (model.DateToReturn <= DateOnly.FromDateTime(DateTime.UtcNow))
            {
                ModelState.AddModelError("", "You can not add old date");
                return View(model);
            }

            book.BorrowedCopies += 1;

            BorrowTransactions borrowBook = new();
            borrowBook.BoodCode = model.BookCode;
            borrowBook.DateToReturn = model.DateToReturn;
            borrowBook.UserName = model.UserName;
            borrowBook.UserId = model.UserId;

            context.BorrowTransactions.Add(borrowBook);
            context.SaveChanges();

            return RedirectToAction("Index");
        }

        
        public IActionResult Details(Guid id)
        {
            var borrowTransactions = context.BorrowTransactions
                .Include(trans => trans.Book)
                .FirstOrDefault(trans => trans.Id == id);

            if (borrowTransactions == null)
                return NotFound();

            var borrowTransactionsVM = new BorrowedBookDetailsVM()
            {
                UserName = borrowTransactions.UserName,
                UserId = borrowTransactions.UserId,
                BookCode = borrowTransactions.BoodCode,
                BookName = borrowTransactions.Book.Name,
                BorrowedAt = borrowTransactions.BorrowedAt,
                DateToReturn = borrowTransactions.DateToReturn
            };

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var borrowedDate = DateOnly.FromDateTime(borrowTransactions.BorrowedAt);
            var returnDate = borrowTransactions.DateToReturn;

            string statusMessage;

            if (returnDate < today)
            {
                int daysLate = today.DayNumber - returnDate.DayNumber;
                statusMessage = $"This user is late for {daysLate} day(s).";
            }
            else
            {
                int daysRemaining = returnDate.DayNumber - today.DayNumber;
                statusMessage = $"User {borrowTransactions.UserName} still has {daysRemaining} day(s) remaining.";
            }

            ViewBag.StatusMessage = statusMessage;

            return View(borrowTransactionsVM);
        }

        public IActionResult Edit(Guid id)
        {
            var borrowedBook = context.BorrowTransactions
                .FirstOrDefault(borrowed => borrowed.Id == id);

            if (borrowedBook == null)
                return NotFound();

            BorrowBookVM borrowBookVM = new()
            {
                Id = borrowedBook.Id,
                UserId = borrowedBook.UserId,
                UserName = borrowedBook.UserName,
                DateToReturn = borrowedBook.DateToReturn,
                BookCode = borrowedBook.BoodCode
            };

            return View(borrowBookVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(BorrowBookVM model)
        {
            if (!ModelState.IsValid)
                return View(model);
            

            var borrowedBook = context.BorrowTransactions.FirstOrDefault(trans => trans.Id == model.Id);

            borrowedBook.UserName = model.UserName;
            borrowedBook.UserId = model.UserId;
            if(borrowedBook.BoodCode != model.BookCode)
            {
                var book = context.Books.FirstOrDefault(book => book.Code == model.BookCode);
                if (book != null)
                {
                    ModelState.AddModelError("", "This code dos not belong to any book");
                    return View(model);
                }
                borrowedBook.BoodCode = model.BookCode;
            }

            if(borrowedBook.DateToReturn != model.DateToReturn)
            {
                if (model.DateToReturn <= DateOnly.FromDateTime(DateTime.UtcNow))
                {
                    ModelState.AddModelError("", "You can not choose old date");
                    return View(model);
                }
                borrowedBook.DateToReturn = model.DateToReturn;
            }
            context.SaveChanges();
            return RedirectToAction("Index");
        }


        public IActionResult ConfirmDelte(Guid id)
        {
            var borrowedBook = 
                context.BorrowTransactions.FirstOrDefault(borrowed => borrowed.Id == id);

            if (borrowedBook == null)
                return NotFound();

            return View(borrowedBook);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var borrowedBook =
                context.BorrowTransactions.FirstOrDefault(borrowed => borrowed.Id == id);

            if (borrowedBook == null)
                return NotFound();

            var book = context.Books.FirstOrDefault(book => book.Code == borrowedBook.BoodCode);

            if (book == null)
                return NotFound();

            book.BorrowedCopies -= 1;

            context.BorrowTransactions.Remove(borrowedBook);
            context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
