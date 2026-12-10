using FluentValidation;
using MovieStoreApi.DTOs;

namespace MovieStoreApi.Validators
{
    public class CustomerInsertValidator : AbstractValidator<CustomerInsertDto>
    {
        public CustomerInsertValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("El nombre completo del cliente es obligatorio.")
                .MaximumLength(120).WithMessage("El nombre completo no puede exceder los 120 caracteres.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El correo electrónico es obligatorio.")
                .EmailAddress().WithMessage("El formato del correo electrónico no es válido.")
                .MaximumLength(150).WithMessage("El correo electrónico no puede exceder los 150 caracteres.");

            RuleFor(x => x.Phone)
                .MaximumLength(20).WithMessage("El teléfono no puede exceder los 20 caracteres.");
        }
    }
}
