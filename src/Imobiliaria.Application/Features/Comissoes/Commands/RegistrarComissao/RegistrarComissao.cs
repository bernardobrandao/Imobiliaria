using FluentValidation;
using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Comissoes.Commands.RegistrarComissao;

/// <summary>
/// "Existe divisão de comissão entre corretores? R: sim." — por isso o comando aceita
/// uma lista: uma linha de Comissao é criada por corretor informado.
/// </summary>
public class RegistrarComissaoCommand : IRequest<List<Guid>>
{
    public Guid ContratoId { get; set; }
    public List<ComissaoCorretorInput> Corretores { get; set; } = new();
}

public class ComissaoCorretorInput
{
    public Guid CorretorId { get; set; }
    public decimal? Percentual { get; set; }
    public decimal? ValorFixo { get; set; }
}

public class RegistrarComissaoCommandValidator : AbstractValidator<RegistrarComissaoCommand>
{
    public RegistrarComissaoCommandValidator(ICorretorRepository corretorRepository)
    {
        RuleFor(c => c.Corretores).NotEmpty().WithMessage("Informe ao menos um corretor.");

        RuleForEach(c => c.Corretores).ChildRules(corretor =>
        {
            corretor.RuleFor(x => x.CorretorId)
                .MustAsync(async (id, ct) => await corretorRepository.ExisteAsync(id, ct))
                .WithMessage("Corretor não encontrado.");

            corretor.RuleFor(x => x)
                .Must(x => x.Percentual.HasValue ^ x.ValorFixo.HasValue)
                .WithMessage("Informe percentual OU valor fixo (não ambos, não nenhum).");

            corretor.RuleFor(x => x.Percentual).InclusiveBetween(0, 100).When(x => x.Percentual.HasValue);
            corretor.RuleFor(x => x.ValorFixo).GreaterThan(0).When(x => x.ValorFixo.HasValue);
        });

        // Se todas as linhas forem por percentual, a soma não deveria passar de 100%.
        RuleFor(c => c.Corretores)
            .Must(corretores => corretores.All(x => x.Percentual is null) ||
                corretores.Where(x => x.Percentual.HasValue).Sum(x => x.Percentual!.Value) <= 100)
            .WithMessage("A soma dos percentuais de comissão não pode ultrapassar 100%.");
    }
}

public class RegistrarComissaoCommandHandler : IRequestHandler<RegistrarComissaoCommand, List<Guid>>
{
    private readonly IComissaoRepository _comissaoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegistrarComissaoCommandHandler(IComissaoRepository comissaoRepository, IUnitOfWork unitOfWork)
    {
        _comissaoRepository = comissaoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<Guid>> Handle(RegistrarComissaoCommand request, CancellationToken ct)
    {
        var ids = new List<Guid>();

        foreach (var item in request.Corretores)
        {
            var comissao = item.Percentual.HasValue
                ? Comissao.CriarPorPercentual(request.ContratoId, item.CorretorId, item.Percentual.Value)
                : Comissao.CriarPorValorFixo(request.ContratoId, item.CorretorId, item.ValorFixo!.Value);

            await _comissaoRepository.AdicionarAsync(comissao, ct);
            ids.Add(comissao.Id);
        }

        await _unitOfWork.SalvarAsync(ct);
        return ids;
    }
}
