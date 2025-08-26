namespace BookStore.ViewModel;

public class BorrowedBookDetailsVM
{
    public Guid Id { get; set; }

    public string UserName { get; set; } = null!;

    public string UserId { get; set; } = null!;

    public DateTime BorrowedAt { get; set; } = DateTime.UtcNow;

    public DateOnly DateToReturn { get; set; }

    public string BookName { get; set; } = null!;

    public string BookCode { get; set; } = null!;

}
