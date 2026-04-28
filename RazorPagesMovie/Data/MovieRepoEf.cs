using Microsoft.EntityFrameworkCore;

namespace RazorPagesMovie.Data
{
    public class MovieRepoEf : IMovieRepo
    {
        private readonly RazorPagesMovieContext _context;

        public MovieRepoEf(RazorPagesMovieContext context)
        {
            _context = context;
        }


        public async  Task<IEnumerable<RazorPagesMovie.Models.Movie>> GetAllAsync()
        {
            return await _context.Movie.OrderBy(m => m.Rank).ThenBy(m => m.Title).ToListAsync();
        }

        public async Task<RazorPagesMovie.Models.Movie?> GetByIdAsync(int id)
        {
            return await _context.Movie.FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task AddMovieAsync(RazorPagesMovie.Models.Movie movie)
        {
            _context.Movie.Add(movie);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateMovieAsync(RazorPagesMovie.Models.Movie movie)
        {
            _context.Movie.Update(movie);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteMovieAsync(int id)
        {
            var movie = await _context.Movie.FindAsync(id);
            if (movie != null)
            {
                _context.Movie.Remove(movie);
                await _context.SaveChangesAsync();
            }
        }

    }
    
}
