using MovieStoreApi.DTOs;

namespace MovieStoreApi.Services
{
    public interface IExternalMovieService
    {
        Task<IEnumerable<ExternalMovieDto>> SearchMoviesAsync(string title);
    }
}
