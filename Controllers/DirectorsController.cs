using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieStoreApi.DTOs;
using MovieStoreApi.Services;

namespace MovieStoreApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DirectorsController : ControllerBase
    {
        private readonly ICrudService<DirectorDto, DirectorInsertDto, DirectorUpdateDto> _directorService;
        private readonly IValidator<DirectorInsertDto> _insertValidator;
        private readonly IValidator<DirectorUpdateDto> _updateValidator;

        public DirectorsController(
            ICrudService<DirectorDto, DirectorInsertDto, DirectorUpdateDto> directorService,
            IValidator<DirectorInsertDto> insertValidator,
            IValidator<DirectorUpdateDto> updateValidator)
        {
            _directorService = directorService;
            _insertValidator = insertValidator;
            _updateValidator = updateValidator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DirectorDto>>> Get()
        {
            var directors = await _directorService.Get();
            return Ok(directors);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<DirectorDto>> GetById(int id)
        {
            var director = await _directorService.GetById(id);
            if (director == null)
            {
                return NotFound(new { message = $"No se encontró el director con ID {id}." });
            }

            return Ok(director);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<DirectorDto>> Add([FromBody] DirectorInsertDto insertDto)
        {
            var validationResult = await _insertValidator.ValidateAsync(insertDto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var created = await _directorService.Add(insertDto);
            return CreatedAtAction(nameof(GetById), new { id = created.DirectorId }, created);
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<DirectorDto>> Update(int id, [FromBody] DirectorUpdateDto updateDto)
        {
            var validationResult = await _updateValidator.ValidateAsync(updateDto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var updated = await _directorService.Update(id, updateDto);
            if (updated == null)
            {
                return NotFound(new { message = $"No se encontró el director con ID {id}." });
            }

            return Ok(updated);
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<DirectorDto>> Delete(int id)
        {
            var deleted = await _directorService.Delete(id);
            if (deleted == null)
            {
                return NotFound(new { message = $"No se encontró el director con ID {id}." });
            }

            return Ok(deleted);
        }
    }
}
