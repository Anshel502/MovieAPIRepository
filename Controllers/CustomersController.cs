using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieStoreApi.DTOs;
using MovieStoreApi.Services;

namespace MovieStoreApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CustomersController : ControllerBase
    {
        private readonly ICrudService<CustomerDto, CustomerInsertDto, CustomerUpdateDto> _customerService;
        private readonly IValidator<CustomerInsertDto> _insertValidator;
        private readonly IValidator<CustomerUpdateDto> _updateValidator;

        public CustomersController(
            ICrudService<CustomerDto, CustomerInsertDto, CustomerUpdateDto> customerService,
            IValidator<CustomerInsertDto> insertValidator,
            IValidator<CustomerUpdateDto> updateValidator)
        {
            _customerService = customerService;
            _insertValidator = insertValidator;
            _updateValidator = updateValidator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerDto>>> Get()
        {
            var customers = await _customerService.Get();
            return Ok(customers);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CustomerDto>> GetById(int id)
        {
            var customer = await _customerService.GetById(id);
            if (customer == null)
            {
                return NotFound(new { message = $"No se encontró el cliente con ID {id}." });
            }

            return Ok(customer);
        }

        [HttpPost]
        public async Task<ActionResult<CustomerDto>> Add([FromBody] CustomerInsertDto insertDto)
        {
            var validationResult = await _insertValidator.ValidateAsync(insertDto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var created = await _customerService.Add(insertDto);
            return CreatedAtAction(nameof(GetById), new { id = created.CustomerId }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<CustomerDto>> Update(int id, [FromBody] CustomerUpdateDto updateDto)
        {
            var validationResult = await _updateValidator.ValidateAsync(updateDto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var updated = await _customerService.Update(id, updateDto);
            if (updated == null)
            {
                return NotFound(new { message = $"No se encontró el cliente con ID {id}." });
            }

            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<CustomerDto>> Delete(int id)
        {
            var deleted = await _customerService.Delete(id);
            if (deleted == null)
            {
                return NotFound(new { message = $"No se encontró el cliente con ID {id}." });
            }

            return Ok(deleted);
        }
    }
}
