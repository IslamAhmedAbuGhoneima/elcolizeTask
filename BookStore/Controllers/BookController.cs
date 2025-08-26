using BookStore.Data;
using BookStore.Models;
using BookStore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;

namespace BookStore.Controllers
{
    public class BookController
        (BookContext context,IWebHostEnvironment webHost): Controller
    {
        public ActionResult Index(string? bookName)
        {
            var books = context.Books.AsQueryable();
            if (bookName != null)
                books = books.Where(book => book.Name.Contains(bookName));
            
            return View(books);
        }

        // GET: BookController/Details/5
        public ActionResult Details(string bookCode)
        {
            var book = context.Books.FirstOrDefault(book => book.Code == bookCode);

            if (book == null)
                return View("Error");

            return View(book);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookVM bookVM)
        {
            if (!ModelState.IsValid)
                return View(bookVM);

            Book book = new();
            book.Code = bookVM.Code;
            book.Name = bookVM.Name;
            book.Copies = bookVM.Copies;
            book.ImagePath = UploadBookImage(bookVM.BookImage);

            await context.Books.AddAsync(book);
            await context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public ActionResult Edit(string bookCode)
        {
            var book = context.Books.FirstOrDefault(book => book.Code == bookCode);

            if (book == null)
                return View("Error");

            var bookVM = new BookVM()
            {
                Code = book.Code,
                Name = book.Name,
                Copies = book.Copies,
            };

            ViewData["ImageUrl"] = book.ImagePath;

            return View(bookVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveEdit(BookVM bookVM)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ImageUrl = (context.Books.Find(bookVM.Code))?.ImagePath;
                return View("Edit", bookVM);
            }

            var book = context.Books.FirstOrDefault(book => book.Code == bookVM.Code);

            if (book == null)
                return View("Error");

            book.Code = bookVM.Code;
            book.Name = bookVM.Name;
            book.Copies = bookVM.Copies;

            if (bookVM.BookImage != null)
            {
                var oldImage = Path.Combine(webHost.WebRootPath, book.ImagePath.TrimStart('\\'));
                if (System.IO.File.Exists(oldImage))
                {
                    System.IO.File.Delete(oldImage);
                }
                string imageUrl = UploadBookImage(bookVM.BookImage);
                book.ImagePath = imageUrl;
            }
            
            context.Books.Update(book);
            context.SaveChanges();

            return RedirectToAction("Index");
        }

        public ActionResult ConfirmDelte(string bookCode)
        {
            var book = context.Books.FirstOrDefault(book => book.Code == bookCode);
            return View("ConfirmDelte", book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string bookCode)
        {
            var book = context.Books.FirstOrDefault(book => book.Code == bookCode);

            if (book == null)
                return View("Error");

            context.Books.Remove(book);
            var photoPath = Path.Combine(webHost.WebRootPath, book.ImagePath);
            
            System.IO.File.Delete(photoPath);

            await context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        private string UploadBookImage(IFormFile photo)
        {
            if (photo.Length > 5_242_880)
                ModelState.AddModelError("", "you can not upload file size more than 5MB");


            string path = Path.Combine(webHost.WebRootPath, "images");

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            string fileName = Guid.NewGuid().ToString();
            string fileExtenstion = Path.GetExtension(photo.FileName);

            string photoPath = Path.Combine(path, $"{fileName}{fileExtenstion}");

            using (var stream = new FileStream(photoPath, FileMode.Create))
            {
                photo.CopyTo(stream);
            }
            var bloadPath =
            Path.Combine("images", $"{fileName}{fileExtenstion}");

            return bloadPath;
        }
    }
}
