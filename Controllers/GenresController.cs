using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieStoreApi.DTOs;
using MovieStoreApi.Services;

namespace MovieStoreApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenresController : ControllerBase
    {
        private readonly ICrudService<GenreDto, GenreInsertDto, GenreUpdateDto> _genreService;
        private readonly IValidator<GenreInsertDto> _insertValidator;
        private readonly IValidator<GenreUpdateDto> _updateValidator;

        public GenresController(
            ICrudService<GenreDto, GenreInsertDto, GenreUpdateDto> genreService,
            IValidator<GenreInsertDto> insertValidator,
            IValidator<GenreUpdateDto> updateValidator)
        {
            _genreService = genreService;
            _insertValidator = insertValidator;
            _updateValidator = updateValidator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GenreDto>>> Get()
        {
            var genres = await _genreService.Get();
            return Ok(genres);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<GenreDto>> GetById(int id)
        {
            var genre = await _genreService.GetById(id);
            if (genre == null)
            {
                return NotFound(new { message = $"No se encontró el género con ID {id}." });
            }

            return Ok(genre);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<GenreDto>> Add([FromBody] GenreInsertDto insertDto)
        {
            var validationResult = await _insertValidator.ValidateAsync(insertDto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var created = await _genreService.Add(insertDto);
            return CreatedAtAction(nameof(GetById), new { id = created.GenreId }, created);
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<GenreDto>> Update(int id, [FromBody] GenreUpdateDto updateDto)
        {
            var validationResult = await _updateValidator.ValidateAsync(updateDto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var updated = await _genreService.Update(id, updateDto);
            if (updated == null)
            {
                return NotFound(new { message = $"No se encontró el género con ID {id}." });
            }

            return Ok(updated);
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<GenreDto>> Delete(int id)
        {
            var deleted = await _genreService.Delete(id);
            if (deleted == null)
            {
                return NotFound(new { message = $"No se encontró el género con ID {id}." });
            }

            return Ok(deleted);
        }
    }
}
