

namespace ECinema.APIV9.ViewModels
{
    namespace ECinema.APIV9.ViewModels
    {
        public class FilterMovieResponse
        {
            // لازم يكون فيه constructor فاضي
            public FilterMovieResponse()
            {
            }

            // وبعد كده حط الخصائص اللي بتستخدمها
            public string? Name{ get; set; }
            public int? CategoryId { get; set; }
            public decimal? Price { get; set; }

            public int? CinemaId { get; set; }
            public int? ActorId { get; set; }

        }
    }

}
