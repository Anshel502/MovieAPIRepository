using Microsoft.AspNetCore.Mvc;
using MovieStoreApi.DTOs;
using MovieStoreApi.Services;

namespace MovieStoreApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExternalMoviesController : ControllerBase
    {
        private readonly IExternalMovieService _externalMovieService;

        public ExternalMoviesController(IExternalMovieService externalMovieService)
        {
            _externalMovieService = externalMovieService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExternalMovieDto>>> Search([FromQuery] string title = "Inception")
        {
            var results = await _externalMovieService.SearchMoviesAsync(title);
            return Ok(results);
        }
    }
}
