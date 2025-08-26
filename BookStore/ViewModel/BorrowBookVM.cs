using BookStore.Attributes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.ViewModel;

public class BorrowBookVM
{
    [NotMapped]
    public Guid Id { get; set; }

    [Required(ErrorMessage = "This Field is Required you should add name")]
    [Length(3, 25, ErrorMessage = "The name of the user should be between 3 and 25")]
    public string UserName { get; set; } = null!;

    [Required(ErrorMessage = "This Field is Required you should add user Id")]
    public string UserId { get; set; } = null!;


    [Required(ErrorMessage = "This Field is Required you should add number of days you wanna to borrow book")]
    public DateOnly DateToReturn { get; set; }

    [Required(ErrorMessage = "This Field is Required book code")]
    [CanBorrowBook]
    public string BookCode { get; set; } = null!;
}
