using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECinema.APIV9.Models
{
    public class Hall
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty; // اسم القاعة، زي "قاعة 1"

        // كل قاعة مرتبطة بفيلم واحد
        public int MovieId { get; set; }
        [ForeignKey("MovieId")]
        public Movie Movie { get; set; } = null!;

        // كل القاعات لها مقاعد
        //public ICollection<Movie> Movies { get; set; } = new List<Movie>();
        //public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    }
}

