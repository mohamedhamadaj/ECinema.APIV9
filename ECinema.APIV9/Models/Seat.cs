using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECinema.APIV9.Models
{
    public class Seat
    {
        public int Id { get; set; }

        [Required] // مهم جدًا، لا يمكن ترك SeatCode فارغ
        public string SeatCode { get; set; } = string.Empty;

        public bool IsReserved { get; set; }

        // Nullable: لأنه قبل الحجز يكون خالي
        public string? UserId { get; set; }

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        public int? MovieId { get; set; }   // FK إلى Movie
        [ForeignKey("MovieId")]
        public Movie? Movie { get; set; }  // Navigation property

        //ربط المقعد بالقاعة وليس مباشرة بالفيلم
        //public int HallId { get; set; }
        //[ForeignKey("HallId")]
        //public Hall Hall { get; set; } = null!;

    }
}


