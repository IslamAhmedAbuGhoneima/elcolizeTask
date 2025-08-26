using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Models;

public class BorrowTransactions
{
    public Guid Id { get; set; }

    public string UserName { get; set; } = null!;

    public string UserId { get; set; } = null!;

    public DateTime BorrowedAt { get; set; } = DateTime.Now;

    public DateTime? ReturnedAt { get; set; }

    public DateOnly DateToReturn { get; set; }


    [ForeignKey("Book")]
    public string BoodCode { get; set; } = null!;
    public Book Book { get; set; } = null!;

}
