using System.ComponentModel.DataAnnotations;

namespace lms_Project.Models
{
    public class BorrowRecord
    {
        
            [Key]
            public int BorrowRecordId { get; set; }

            [Required]
            public int BookId { get; set; }
            public Book Book { get; set; }

            [Required]
            public int UserId { get; set; }
            public User User { get; set; } 

            [Required]
            public DateTime BorrowDate { get; set; }

            public DateTime? ReturnDate { get; set; } 
        

    }
}
