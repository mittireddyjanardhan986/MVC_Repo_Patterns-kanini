using System.ComponentModel.DataAnnotations;

namespace codefirstapproachday2.Models
{
    public class Author
    {
        [Key]
        public int AuthorId { get; set; }
        public string? AuthorName { get; set; }

        //Navigation Property
        public ICollection<Book>? Books { get; set; }
    }
}
