using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieStoreApi.DTOs;
using MovieStoreApi.Services;

namespace MovieStoreApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly ICrudService<MovieDto, MovieInsertDto, MovieUpdateDto> _movieService;
        private readonly IValidator<MovieInsertDto> _insertValidator;
        private readonly IValidator<MovieUpdateDto> _updateValidator;

        public MoviesController(
            ICrudService<MovieDto, MovieInsertDto, MovieUpdateDto> movieService,
            IValidator<MovieInsertDto> insertValidator,
            IValidator<MovieUpdateDto> updateValidator)
        {
            _movieService = movieService;
            _insertValidator = insertValidator;
            _updateValidator = updateValidator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovieDto>>> Get()
        {
            var movies = await _movieService.Get();
            return Ok(movies);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<MovieDto>> GetById(int id)
        {
            var movie = await _movieService.GetById(id);
            if (movie == null)
            {
                return NotFound(new { message = $"No se encontró la película con ID {id}." });
            }

            return Ok(movie);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<MovieDto>> Add([FromBody] MovieInsertDto insertDto)
        {
            var validationResult = await _insertValidator.ValidateAsync(insertDto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var created = await _movieService.Add(insertDto);
            return CreatedAtAction(nameof(GetById), new { id = created.MovieId }, created);
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<MovieDto>> Update(int id, [FromBody] MovieUpdateDto updateDto)
        {
            var validationResult = await _updateValidator.ValidateAsync(updateDto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var updated = await _movieService.Update(id, updateDto);
            if (updated == null)
            {
                return NotFound(new { message = $"No se encontró la película con ID {id}." });
            }

            return Ok(updated);
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<MovieDto>> Delete(int id)
        {
            var deleted = await _movieService.Delete(id);
            if (deleted == null)
            {
                return NotFound(new { message = $"No se encontró la película con ID {id}." });
            }

            return Ok(deleted);
        }
    }
}
