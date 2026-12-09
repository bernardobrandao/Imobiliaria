using FluentValidation;
using MediatR;
using ValidationException = Imobiliaria.Application.Common.Exceptions.ValidationException;

namespace Imobiliaria.Application.Common.Behaviors;

/// <summary>
/// Roda antes de QUALQUER handler: se existir um IValidator&lt;TRequest&gt; registrado
/// para o comando/query, valida e lança ValidationException se algo estiver errado.
/// Assim os handlers nunca precisam validar entrada manualmente — só regra de negócio.
/// </summary>
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        if (!_validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);

        var falhas = (await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, ct))))
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToList();

        if (falhas.Count != 0)
            throw new ValidationException(falhas);

        return await next();
    }
}
