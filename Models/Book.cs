using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace codefirstapproachday2.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }
        public string? Title { get; set; }   
        public decimal price { get; set; }
        public DateOnly publicationyear { get; set; }

        public int AuthorId { get; set; }

        //Navigation Property
        [ForeignKey("AuthorId")]
        public Author author { get; set; }
    }
}
