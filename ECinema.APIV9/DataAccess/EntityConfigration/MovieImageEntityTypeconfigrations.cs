using Microsoft.EntityFrameworkCore;

namespace ECinema.APIV9.DataAccess.EntityConfigration
{
    public class MovieImageEntityTypeconfigrations : IEntityTypeConfiguration<MovieSubimage>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<MovieSubimage> builder)
        {
            builder.HasKey(e => new { e.MovieId, e.Img });
           
        }
    }
}
