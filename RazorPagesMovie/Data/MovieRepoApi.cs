using Microsoft.EntityFrameworkCore;

namespace RazorPagesMovie.Data
{
    class MovieRepoApi : IMovieRepo
    {
        private readonly HttpClient _client;

        MovieRepoApi(HttpClient client)
        {
            _client = client;
        }

        public async Task<IEnumerable<RazorPagesMovie.Models.Movie>> GetAllAsync()
        {
            return await _client.GetFromJsonAsync<IEnumerable<RazorPagesMovie.Models.Movie>>("movies");
        }

        public async Task<RazorPagesMovie.Models.Movie?> GetByIdAsync(int id)
        {
            return await _client.GetFromJsonAsync<RazorPagesMovie.Models.Movie>($"movies/{id}");
        }

        public async Task AddMovieAsync(RazorPagesMovie.Models.Movie movie)
        {
            await _client.PostAsJsonAsync("movies", movie);
        }
        public async Task UpdateMovieAsync(RazorPagesMovie.Models.Movie movie)
        {
            await _client.PutAsJsonAsync($"movies/{movie.Id}", movie);
        }

        public async Task DeleteMovieAsync(int id)
        {
            await _client.DeleteAsync($"movies/{id}");
        }
        
    }
}
