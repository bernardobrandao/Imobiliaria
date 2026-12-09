using System.Net;
using System.Text.Json;
using Imobiliaria.Domain.Common;
using ValidationException = Imobiliaria.Application.Common.Exceptions.ValidationException;

namespace Imobiliaria.API.Middlewares;

/// <summary>
/// Captura exceções de negócio (Domain/Application) e traduz para respostas HTTP
/// padronizadas, no formato do RFC 7807 (ProblemDetails), sem vazar stack trace pro cliente.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            await EscreverRespostaAsync(context, HttpStatusCode.UnprocessableEntity, "Erro de validação", ex.Erros);
        }
        catch (DomainException ex)
        {
            await EscreverRespostaAsync(context, HttpStatusCode.BadRequest, ex.Message, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro não tratado ao processar {Path}", context.Request.Path);
            await EscreverRespostaAsync(context, HttpStatusCode.InternalServerError,
                "Ocorreu um erro interno. Tente novamente mais tarde.", null);
        }
    }

    private static async Task EscreverRespostaAsync(
        HttpContext context, HttpStatusCode statusCode, string mensagem, object? detalhes)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var payload = JsonSerializer.Serialize(new { mensagem, detalhes });
        await context.Response.WriteAsync(payload);
    }
}
