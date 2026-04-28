using RazorPagesMovie.Models;

namespace RazorPagesMovie.Data
{
    public interface IMovieRepo
    {
        Task<IEnumerable<Movie>> GetAllAsync();
        Task<Movie?> GetByIdAsync(int id);
        Task UpdateMovieAsync(Movie movie);
        Task AddMovieAsync(Movie movie);
        Task DeleteMovieAsync(int id);
    }
}
