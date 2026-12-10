using FluentValidation;
using MovieStoreApi.DTOs;
using MovieStoreApi.Models;
using MovieStoreApi.Repositories;

namespace MovieStoreApi.Validators
{
    public class SaleInsertValidator : AbstractValidator<SaleInsertDto>
    {
        public SaleInsertValidator(
            IRepository<Movie> movieRepository,
            IRepository<Customer> customerRepository)
        {
            RuleFor(x => x.Quantity)
                .InclusiveBetween(1, 100).WithMessage("La cantidad de películas debe estar entre 1 y 100.");

            RuleFor(x => x.CustomerTier)
                .NotEmpty().WithMessage("El nivel de cliente es obligatorio.")
                .Must(t => t.Equals("regular", StringComparison.OrdinalIgnoreCase) || t.Equals("vip", StringComparison.OrdinalIgnoreCase))
                .WithMessage("El nivel de cliente debe ser 'regular' o 'vip'.");

            RuleFor(x => x.MovieId)
                .GreaterThan(0).WithMessage("Debe especificar un ID de película válido.")
                .MustAsync(async (movieId, cancellation) => await movieRepository.GetById(movieId) != null)
                .WithMessage("La película especificada (MovieId) no existe en la base de datos.");

            RuleFor(x => x)
                .MustAsync(async (dto, cancellation) =>
                {
                    var movie = await movieRepository.GetById(dto.MovieId);
                    return movie == null || movie.Stock >= dto.Quantity;
                })
                .WithMessage("No hay suficiente stock disponible para la cantidad solicitada.");

            RuleFor(x => x.CustomerId)
                .GreaterThan(0).WithMessage("Debe especificar un ID de cliente válido.")
                .MustAsync(async (customerId, cancellation) => await customerRepository.GetById(customerId) != null)
                .WithMessage("El cliente especificado (CustomerId) no existe en la base de datos.");
        }
    }
}
