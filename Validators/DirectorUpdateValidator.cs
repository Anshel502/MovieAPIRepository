using FluentValidation;
using MovieStoreApi.DTOs;

namespace MovieStoreApi.Validators
{
    public class DirectorUpdateValidator : AbstractValidator<DirectorUpdateDto>
    {
        public DirectorUpdateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre del director es obligatorio.")
                .MaximumLength(120).WithMessage("El nombre del director no puede exceder los 120 caracteres.");

            RuleFor(x => x.Nationality)
                .NotEmpty().WithMessage("La nacionalidad del director es obligatoria.")
                .MaximumLength(80).WithMessage("La nacionalidad no puede exceder los 80 caracteres.");
        }
    }
}
