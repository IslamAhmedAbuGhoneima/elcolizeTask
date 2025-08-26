using BookStore.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Data;

public class BookContext : DbContext
{
    public BookContext(DbContextOptions<BookContext> options)
        : base(options) { }

    public DbSet<Book> Books { get; set; }

    public DbSet<BorrowTransactions> BorrowTransactions { get; set; }
    
}
