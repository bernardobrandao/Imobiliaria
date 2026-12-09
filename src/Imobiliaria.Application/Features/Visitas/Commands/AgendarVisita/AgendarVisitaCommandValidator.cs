using FluentValidation;
using Imobiliaria.Domain.Interfaces;

namespace Imobiliaria.Application.Features.Visitas.Commands.AgendarVisita;

public class AgendarVisitaCommandValidator : AbstractValidator<AgendarVisitaCommand>
{
    public AgendarVisitaCommandValidator(
        IImovelRepository imovelRepository, IClienteRepository clienteRepository, ICorretorRepository corretorRepository)
    {
        RuleFor(c => c.ImovelId)
            .MustAsync(async (id, ct) => await imovelRepository.ObterPorIdAsync(id, ct) is not null)
            .WithMessage("Imóvel não encontrado.");

        RuleFor(c => c.ClienteId)
            .MustAsync(async (id, ct) => await clienteRepository.ObterPorIdAsync(id, ct) is not null)
            .WithMessage("Cliente não encontrado.");

        RuleFor(c => c.CorretorId)
            .MustAsync(async (id, ct) => id is null || await corretorRepository.ExisteAsync(id.Value, ct))
            .WithMessage("Corretor não encontrado.");

        // Margem de 1h no passado, igual à regra que já existe em Visita.Agendar — checar aqui
        // também dá uma mensagem de erro amigável em vez de deixar a DomainException estourar.
        RuleFor(c => c.DataHora)
            .GreaterThan(DateTime.UtcNow.AddHours(-1))
            .WithMessage("Não é possível agendar uma visita no passado.");
    }
}
