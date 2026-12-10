using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MovieStoreApi.Models
{
    [Table("Movies")]
    public class Movie
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MovieId { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        public int ReleaseYear { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public int Stock { get; set; }

        [Required]
        [MaxLength(30)]
        public string Format { get; set; } = "Blu-ray";

        public int GenreId { get; set; }

        [ForeignKey(nameof(GenreId))]
        public virtual Genre? Genre { get; set; }

        public int DirectorId { get; set; }

        [ForeignKey(nameof(DirectorId))]
        public virtual Director? Director { get; set; }

        public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}
