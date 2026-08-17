using System.Net;
using System.Text.Json;
using Vales.Application.DTOs.Common;
using Vales.Domain.Exceptions;

namespace Vales.API.Middleware;

public class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    public GlobalExceptionHandlingMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlingMiddleware> logger)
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
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ocorreu uma exceção não tratada durante o processamento da requisição {Path}", context.Request.Path);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, title, detail) = exception switch
        {
            VoucherLimitExceededException limitEx => (
                (int)HttpStatusCode.BadRequest,
                "Limite do Vale Excedido",
                limitEx.Message
            ),
            EntityNotFoundException notFoundEx => (
                (int)HttpStatusCode.NotFound,
                "Recurso Não Encontrado",
                notFoundEx.Message
            ),
            BusinessValidationException validationEx => (
                (int)HttpStatusCode.BadRequest,
                "Erro de Validação de Negócio",
                validationEx.Message
            ),
            DomainException domainEx => (
                (int)HttpStatusCode.BadRequest,
                "Violação de Regra de Domínio",
                domainEx.Message
            ),
            UnauthorizedAccessException => (
                (int)HttpStatusCode.Unauthorized,
                "Acesso Não Autorizado",
                "Você não possui autorização para acessar este recurso."
            ),
            _ => (
                (int)HttpStatusCode.InternalServerError,
                "Erro Interno do Servidor",
                "Ocorreu um erro interno ao processar sua solicitação. Por favor, tente novamente mais tarde."
            )
        };

        context.Response.StatusCode = statusCode;

        var response = new ErrorResponse
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
