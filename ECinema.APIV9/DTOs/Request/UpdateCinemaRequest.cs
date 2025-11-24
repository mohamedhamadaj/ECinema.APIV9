using System.ComponentModel.DataAnnotations;

namespace ECinema.APIV9.DTOs.Request
{
    public class UpdateCinemaRequest
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        [MinLength(3)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(100)]
        public string? Description { get; set; }
        public bool Status { get; set; }
        public IFormFile? NewImg { get; set; }

    }
}
