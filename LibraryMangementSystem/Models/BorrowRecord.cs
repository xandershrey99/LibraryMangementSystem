using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace LibraryMangementSystem.Models
{
    public class BorrowRecord
    {
        [Key]
        public int BorrowRecordId { get; set; } // Primary key

        [Required]
        public int BookId { get; set; } // Foreign key to Book

        [Required(ErrorMessage = "Please enter the Borrower's name.")]
        public string BorrowerName { get; set; }

        [Required(ErrorMessage = "Please enter the Borrower's email address.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string BorrowerEmail { get; set; }

        [Required(ErrorMessage = "Please enter the Borrower's contact number.")]
        [Phone(ErrorMessage = "Please enter a valid contact number.")]
        public string ContactNumber { get; set; }

        [BindNever]
        [DataType(DataType.Date)]
        public DateOnly BorrowDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

        [BindNever]
        [DataType(DataType.Date)]
        public DateOnly ReturnDate { get; set; }

        [BindNever]
        public Book Book { get; set; }
    }
}
