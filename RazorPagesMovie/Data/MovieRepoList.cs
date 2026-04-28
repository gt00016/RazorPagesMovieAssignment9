namespace RazorPagesMovie.Data
{
    public class MovieRepoList : IMovieRepo
    {
        private readonly List<RazorPagesMovie.Models.Movie> _movies;

        public MovieRepoList()
        {
            _movies = new List<Models.Movie>
        {
            new Models.Movie { Id = 1, Title = "When Harry Met Sally", ReleaseDate = DateTime.Parse("1989-2-12"), Genre = "Romantic Comedy", Price = 7.99M },
            new Models.Movie { Id = 2, Title = "Ghostbusters ", ReleaseDate = DateTime.Parse("1984-3-13"), Genre = "Comedy", Price = 8.99M },
            new Models.Movie { Id = 3, Title = "Ghostbusters 2", ReleaseDate = DateTime.Parse("1986-2-23"), Genre = "Comedy", Price = 9.99M },
            new Models.Movie { Id = 4, Title = "Rio Bravo", ReleaseDate = DateTime.Parse("1959-4-15"), Genre = "Western", Price = 3.99M }
        };
        }

        public async Task<IEnumerable<RazorPagesMovie.Models.Movie>> GetAllAsync()
        {
            return await Task.FromResult(_movies.OrderBy(m => m.Rank)
                .ThenBy(m => m.Title).ToList());
        }


        public async Task<RazorPagesMovie.Models.Movie?> GetByIdAsync(int id)
        {
            return await Task.FromResult(_movies.FirstOrDefault(m => m.Id == id));
        }
        public async Task AddMovieAsync(RazorPagesMovie.Models.Movie movie)
        {
            movie.Id = _movies.Max(m => m.Id) + 1;
            _movies.Add(movie);
            await Task.CompletedTask;
        }

        public async Task UpdateMovieAsync(RazorPagesMovie.Models.Movie movie)
        {
            var existingMovie = _movies.FirstOrDefault(m => m.Id == movie.Id);
            if (existingMovie != null)
            {
                existingMovie.Title = movie.Title;
                existingMovie.ReleaseDate = movie.ReleaseDate;
                existingMovie.Genre = movie.Genre;
                existingMovie.Price = movie.Price;
            }
            await Task.CompletedTask;
        }

        public async Task DeleteMovieAsync(int id)
        {
            var movie = _movies.FirstOrDefault(m => m.Id == id);
            if (movie != null)
            {
                _movies.Remove(movie);
            }
            await Task.CompletedTask;
        }
    }
}
