using System.ComponentModel.DataAnnotations;

namespace MiniLib.Models
{
    public class Author
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        public int? BirthYear { get; set; }

        public string? Biography { get; set; }

        public ICollection<Book>? Books { get; set; }
    }
}