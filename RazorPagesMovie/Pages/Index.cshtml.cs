using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie.Data;
using RazorPagesMovie.Models;

public class IndexModel : PageModel
{
    private readonly MovieRepoList _repo;

    public IEnumerable<RazorPagesMovie.Models.Movie> Movies { get; set; } = default!;

    public IndexModel(RazorPagesMovieContext context)
    {
        _repo = new MovieRepoList();
    }

    public async void OnGetAsync()
    {
        Movies = await _repo.GetAllAsync();
    }
}
