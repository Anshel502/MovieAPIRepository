using FluentValidation;
using MovieStoreApi.DTOs;
using MovieStoreApi.Models;
using MovieStoreApi.Repositories;

namespace MovieStoreApi.Validators
{
    public class MovieUpdateValidator : AbstractValidator<MovieUpdateDto>
    {
        public MovieUpdateValidator(
            IRepository<Genre> genreRepository,
            IRepository<Director> directorRepository)
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("El título de la película es obligatorio.")
                .MaximumLength(150).WithMessage("El título no puede exceder los 150 caracteres.");

            RuleFor(x => x.ReleaseYear)
                .InclusiveBetween(1888, 2100).WithMessage("El año de estreno debe estar entre 1888 y 2100.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("El precio debe ser mayor a 0.");

            RuleFor(x => x.Stock)
                .GreaterThanOrEqualTo(0).WithMessage("El inventario (stock) no puede ser negativo.");

            RuleFor(x => x.Format)
                .NotEmpty().WithMessage("El formato de la película es obligatorio.")
                .MaximumLength(30).WithMessage("El formato no puede exceder los 30 caracteres.");

            RuleFor(x => x.GenreId)
                .GreaterThan(0).WithMessage("Debe especificar un ID de género válido.")
                .MustAsync(async (genreId, cancellation) => await genreRepository.GetById(genreId) != null)
                .WithMessage("El género especificado (GenreId) no existe en la base de datos.");

            RuleFor(x => x.DirectorId)
                .GreaterThan(0).WithMessage("Debe especificar un ID de director válido.")
                .MustAsync(async (directorId, cancellation) => await directorRepository.GetById(directorId) != null)
                .WithMessage("El director especificado (DirectorId) no existe en la base de datos.");
        }
    }
}
