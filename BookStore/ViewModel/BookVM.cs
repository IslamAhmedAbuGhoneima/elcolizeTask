using BookStore.Attributes;
using System.ComponentModel.DataAnnotations;

namespace BookStore.ViewModel;

public class BookVM
{
    [Required(ErrorMessage = "you should Add the book code")]
    public string Code { get; set; } = null!;

    [Required(ErrorMessage = "Please add the book name")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage ="Please put the Copies number")]
    [Range(1,10_000,ErrorMessage ="you should put number more than 1 and less than 10,000")]
    public uint Copies { get; set; }

    [AllowedExtensions([".jpg", ".png", ".jpeg"])]
    public IFormFile? BookImage { get; set; } = null!;
}
