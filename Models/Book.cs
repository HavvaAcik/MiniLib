using System.ComponentModel.DataAnnotations;

namespace MiniLib.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = null!;

        [Required]
        public int AuthorId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public int? PublicationYear { get; set; }

        public string? ISBN { get; set; }
        public string? Summary { get; set; }
        public string? CoverImagePath { get; set; }

        // Navigation Properties 
        public Author? Author { get; set; }
        public Category? Category { get; set; }
    }
}