using API.DTOs;
using FluentValidation;

namespace API.Validators;

public class CreateItemPedidoDtoValidator : AbstractValidator<CreateItemPedidoDto>
{
    public CreateItemPedidoDtoValidator()
    {
        RuleFor(x => x.ProdutoNome)
            .NotEmpty().WithMessage("ProdutoNome é obrigatório.")
            .MaximumLength(120).WithMessage("ProdutoNome deve ter no máximo 120 caracteres.");

        RuleFor(x => x.Quantidade)
            .GreaterThan(0).WithMessage("Quantidade deve ser maior que zero.");

        RuleFor(x => x.PrecoUnitario)
            .GreaterThan(0).WithMessage("PrecoUnitario deve ser maior que zero.");
    }
}
