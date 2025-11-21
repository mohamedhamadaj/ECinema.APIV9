namespace ECinema.APIV9.Repository.IRepositories
{
    public interface IMovieRepository : IRepository<Movie>
    {
        Task AddRange(IEnumerable<Movie> movies, CancellationToken cancellationToken = default);
        
    }
}
