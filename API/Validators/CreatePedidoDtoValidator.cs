using API.DTOs;
using FluentValidation;

namespace API.Validators;

public class CreatePedidoDtoValidator : AbstractValidator<CreatePedidoDto>
{
    public CreatePedidoDtoValidator()
    {
        RuleFor(x => x.ClienteNome)
            .NotEmpty().WithMessage("ClienteNome é obrigatório.")
            .MaximumLength(150).WithMessage("ClienteNome deve ter no máximo 150 caracteres.");

        RuleFor(x => x.Itens)
            .NotNull().WithMessage("Itens é obrigatório.")
            .Must(i => i != null && i.Count > 0).WithMessage("Não permitir pedido sem itens.");

        RuleForEach(x => x.Itens)
            .SetValidator(new CreateItemPedidoDtoValidator());
    }
}
