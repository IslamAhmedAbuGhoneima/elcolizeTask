using Microsoft.EntityFrameworkCore;

namespace BookStore.Models;

[PrimaryKey(nameof(Code))]
public class Book
{
    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public uint Copies { get; set; }

    public uint BorrowedCopies { get; set; }

    public string ImagePath { get; set; } = null!;

    public ICollection<BorrowTransactions> BorrowTransactions { get; set; } = [];
}
