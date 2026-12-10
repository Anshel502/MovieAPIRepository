using Microsoft.Extensions.DependencyInjection;
using MovieStoreApi.DTOs;
using MovieStoreApi.Models;
using MovieStoreApi.Repositories;

namespace MovieStoreApi.Services
{
    public class SaleService : ICrudService<SaleDto, SaleInsertDto, SaleUpdateDto>
    {
        private readonly IRepository<Sale> _saleRepository;
        private readonly IRepository<Movie> _movieRepository;
        private readonly IRepository<Customer> _customerRepository;
        private readonly IPricingService _regularPricing;
        private readonly IPricingService _vipPricing;
        private readonly IReceiptCodeGenerator _receiptCodeGenerator;
        private readonly IStoreAuditService _storeAuditService;

        public SaleService(
            IRepository<Sale> saleRepository,
            IRepository<Movie> movieRepository,
            IRepository<Customer> customerRepository,
            [FromKeyedServices("regular")] IPricingService regularPricing,
            [FromKeyedServices("vip")] IPricingService vipPricing,
            IReceiptCodeGenerator receiptCodeGenerator,
            IStoreAuditService storeAuditService)
        {
            _saleRepository = saleRepository;
            _movieRepository = movieRepository;
            _customerRepository = customerRepository;
            _regularPricing = regularPricing;
            _vipPricing = vipPricing;
            _receiptCodeGenerator = receiptCodeGenerator;
            _storeAuditService = storeAuditService;
        }

        public async Task<IEnumerable<SaleDto>> Get()
        {
            var sales = await _saleRepository.Get();
            return sales.Select(MapToDto);
        }

        public async Task<SaleDto?> GetById(int id)
        {
            var sale = await _saleRepository.GetById(id);
            return sale == null ? null : MapToDto(sale);
        }

        public async Task<SaleDto> Add(SaleInsertDto insertDto)
        {
            var movie = await _movieRepository.GetById(insertDto.MovieId)
                ?? throw new InvalidOperationException("La película especificada no existe.");
            var customer = await _customerRepository.GetById(insertDto.CustomerId)
                ?? throw new InvalidOperationException("El cliente especificado no existe.");

            var normalizedTier = insertDto.CustomerTier.Trim().ToLowerInvariant();
            var pricingService = normalizedTier == "vip" ? _vipPricing : _regularPricing;
            var totalAmount = pricingService.CalculateTotal(movie.Price, insertDto.Quantity);

            var sale = new Sale
            {
                SaleDate = DateTime.UtcNow,
                Quantity = insertDto.Quantity,
                UnitPrice = movie.Price,
                TotalAmount = totalAmount,
                CustomerTier = pricingService.TierName,
                ReceiptCode = _receiptCodeGenerator.GenerateCode(),
                MovieId = movie.MovieId,
                CustomerId = customer.CustomerId
            };

            movie.Stock -= insertDto.Quantity;
            _movieRepository.Update(movie);

            await _saleRepository.Add(sale);
            await _saleRepository.Save();

            _storeAuditService.RegisterSale();

            sale.Movie = movie;
            sale.Customer = customer;

            return MapToDto(sale);
        }

        public async Task<SaleDto?> Update(int id, SaleUpdateDto updateDto)
        {
            var sale = await _saleRepository.GetById(id);
            if (sale == null) return null;

            var movie = await _movieRepository.GetById(updateDto.MovieId)
                ?? throw new InvalidOperationException("La película especificada no existe.");
            var customer = await _customerRepository.GetById(updateDto.CustomerId)
                ?? throw new InvalidOperationException("El cliente especificado no existe.");

            var normalizedTier = updateDto.CustomerTier.Trim().ToLowerInvariant();
            var pricingService = normalizedTier == "vip" ? _vipPricing : _regularPricing;

            sale.Quantity = updateDto.Quantity;
            sale.UnitPrice = movie.Price;
            sale.TotalAmount = pricingService.CalculateTotal(movie.Price, updateDto.Quantity);
            sale.CustomerTier = pricingService.TierName;
            sale.MovieId = movie.MovieId;
            sale.CustomerId = customer.CustomerId;

            _saleRepository.Update(sale);
            await _saleRepository.Save();

            sale.Movie = movie;
            sale.Customer = customer;

            return MapToDto(sale);
        }

        public async Task<SaleDto?> Delete(int id)
        {
            var sale = await _saleRepository.GetById(id);
            if (sale == null) return null;

            var dto = MapToDto(sale);
            _saleRepository.Delete(sale);
            await _saleRepository.Save();

            return dto;
        }

        private static SaleDto MapToDto(Sale sale) => new SaleDto
        {
            SaleId = sale.SaleId,
            SaleDate = sale.SaleDate,
            Quantity = sale.Quantity,
            UnitPrice = sale.UnitPrice,
            TotalAmount = sale.TotalAmount,
            CustomerTier = sale.CustomerTier,
            ReceiptCode = sale.ReceiptCode,
            MovieId = sale.MovieId,
            MovieTitle = sale.Movie?.Title ?? string.Empty,
            CustomerId = sale.CustomerId,
            CustomerName = sale.Customer?.FullName ?? string.Empty
        };
    }
}
