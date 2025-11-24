using System.ComponentModel.DataAnnotations;

namespace ECinema.APIV9.DTOs.Request
{
    public class CreateCinemaRequest
    {
        [Required]
        [MaxLength(100)]
        [MinLength(3)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(100)]
        public string Description { get; set; } = string.Empty;
        public bool Status { get; set; }
        public IFormFile Img { get; set; } = default!;

    }
}
