using System.ComponentModel.DataAnnotations;

namespace MiniLib.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public ICollection<Book>? Books { get; set; }
    }
}