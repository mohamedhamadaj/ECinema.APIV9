namespace ECinema.APIV9.DTOs.Request
{
    public class UpdateMovieRequest
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool Status { get; set; }
        public DateTime DateTime { get; set; }
        public decimal Price { get; set; }
        public string MainImg { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public int CinemaId { get; set; }

        public IFormFile? Img { get; set; } = default!;
        public List<IFormFile>? SubImgs { get; set; }
    }
}
