using FluentValidation;
using MovieStoreApi.DTOs;

namespace MovieStoreApi.Validators
{
    public class GenreUpdateValidator : AbstractValidator<GenreUpdateDto>
    {
        public GenreUpdateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre del género es obligatorio.")
                .MaximumLength(80).WithMessage("El nombre del género no puede exceder los 80 caracteres.");

            RuleFor(x => x.Description)
                .MaximumLength(250).WithMessage("La descripción no puede exceder los 250 caracteres.");
        }
    }
}
