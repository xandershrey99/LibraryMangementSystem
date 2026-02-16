using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using System.Configuration;

namespace LibraryMangementSystem.Models
{
    public class Book
    {
        [BindNever]
        public int BookId { get; set; } // Primary key

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200, ErrorMessage = "Title cannot be longer than 200 characters.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Author is required.")]
        [StringLength(100, ErrorMessage = "Author name cannot be longer than 100 characters.")]
        public string Author { get; set; }

        [Required(ErrorMessage = "ISBN is required.")]
        [RegularExpression(@"^\d{3}-\d{10}$", ErrorMessage = "ISBN must be in the format 'XXX-XXXXXXXXXX'.")]
        public string ISBN { get; set; }

        [Required(ErrorMessage = "Publication year is required.")]
        public int PublishedYear { get; set; }
        public bool isAvailable { get; set; } = true;
        public ICollection<BorrowRecord>? BorrowRecords { get; set; }
    }
}
