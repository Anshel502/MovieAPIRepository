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
    public class SalesController : ControllerBase
    {
        private readonly ICrudService<SaleDto, SaleInsertDto, SaleUpdateDto> _saleService;
        private readonly IValidator<SaleInsertDto> _insertValidator;
        private readonly IValidator<SaleUpdateDto> _updateValidator;
        private readonly IPricingService _vipPricingService;
        private readonly IStoreAuditService _storeAuditService;

        public SalesController(
            ICrudService<SaleDto, SaleInsertDto, SaleUpdateDto> saleService,
            IValidator<SaleInsertDto> insertValidator,
            IValidator<SaleUpdateDto> updateValidator,
            [FromKeyedServices("vip")] IPricingService vipPricingService,
            IStoreAuditService storeAuditService)
        {
            _saleService = saleService;
            _insertValidator = insertValidator;
            _updateValidator = updateValidator;
            _vipPricingService = vipPricingService;
            _storeAuditService = storeAuditService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SaleDto>>> Get()
        {
            var sales = await _saleService.Get();
            return Ok(sales);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<SaleDto>> GetById(int id)
        {
            var sale = await _saleService.GetById(id);
            if (sale == null)
            {
                return NotFound(new { message = $"No se encontró la venta con ID {id}." });
            }

            return Ok(sale);
        }

        [HttpGet("vip-quote")]
        public ActionResult<object> GetVipQuote([FromQuery] decimal unitPrice = 300m, [FromQuery] int quantity = 1)
        {
            var total = _vipPricingService.CalculateTotal(unitPrice, quantity);
            return Ok(new
            {
                tier = _vipPricingService.TierName,
                unitPrice,
                quantity,
                totalWithVipDiscount = total,
                sessionSalesProcessed = _storeAuditService.GetTotalProcessedSales()
            });
        }

        [HttpPost]
        public async Task<ActionResult<SaleDto>> Add([FromBody] SaleInsertDto insertDto)
        {
            var validationResult = await _insertValidator.ValidateAsync(insertDto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var created = await _saleService.Add(insertDto);
            return CreatedAtAction(nameof(GetById), new { id = created.SaleId }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<SaleDto>> Update(int id, [FromBody] SaleUpdateDto updateDto)
        {
            var validationResult = await _updateValidator.ValidateAsync(updateDto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var updated = await _saleService.Update(id, updateDto);
            if (updated == null)
            {
                return NotFound(new { message = $"No se encontró la venta con ID {id}." });
            }

            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<SaleDto>> Delete(int id)
        {
            var deleted = await _saleService.Delete(id);
            if (deleted == null)
            {
                return NotFound(new { message = $"No se encontró la venta con ID {id}." });
            }

            return Ok(deleted);
        }
    }
}
