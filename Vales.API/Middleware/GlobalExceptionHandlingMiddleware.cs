using System.Net;
using System.Text.Json;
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
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        int statusCode;
        string title;
        string detail;
        string? code = null;

        switch (exception)
        {
            case AuthenticationException authEx:
                statusCode = (int)HttpStatusCode.Unauthorized;
                title = "Falha de Autenticação";
                detail = authEx.Message;
                code = authEx.ErrorCode;
                // Nível Warning: falha de auth é esperada (não é erro do sistema)
                _logger.LogWarning(
                    "[AUTH] Falha de autenticação | Code: {ErrorCode} | Path: {Path} | IP: {IP}",
                    authEx.ErrorCode,
                    context.Request.Path,
                    context.Connection.RemoteIpAddress);
                break;

            case VoucherLimitExceededException limitEx:
                statusCode = (int)HttpStatusCode.BadRequest;
                title = "Limite do Vale Excedido";
                detail = limitEx.Message;
                code = "voucher_limit_exceeded";
                _logger.LogInformation(
                    "[BUSINESS] Limite de vale excedido | Path: {Path}", context.Request.Path);
                break;

            case EntityNotFoundException notFoundEx:
                statusCode = (int)HttpStatusCode.NotFound;
                title = "Recurso Não Encontrado";
                detail = notFoundEx.Message;
                code = "not_found";
                _logger.LogInformation(
                    "[BUSINESS] Entidade não encontrada | {Message} | Path: {Path}",
                    notFoundEx.Message, context.Request.Path);
                break;

            case BusinessValidationException validationEx:
                statusCode = (int)HttpStatusCode.BadRequest;
                title = "Erro de Validação";
                detail = validationEx.Message;
                code = "validation_error";
                _logger.LogInformation(
                    "[BUSINESS] Validação falhou | {Message} | Path: {Path}",
                    validationEx.Message, context.Request.Path);
                break;

            case DomainException domainEx:
                statusCode = (int)HttpStatusCode.BadRequest;
                title = "Violação de Regra de Domínio";
                detail = domainEx.Message;
                code = "domain_error";
                _logger.LogWarning(
                    "[DOMAIN] Regra de domínio violada | {Message} | Path: {Path}",
                    domainEx.Message, context.Request.Path);
                break;

            case UnauthorizedAccessException:
                statusCode = (int)HttpStatusCode.Forbidden;
                title = "Acesso Negado";
                detail = "Você não possui permissão para executar esta operação.";
                code = "forbidden";
                _logger.LogWarning(
                    "[AUTH] Acesso negado | Path: {Path} | User: {User}",
                    context.Request.Path,
                    context.User.Identity?.Name ?? "anonymous");
                break;

            default:
                statusCode = (int)HttpStatusCode.InternalServerError;
                title = "Erro Interno do Servidor";
                detail = "Ocorreu um erro interno ao processar sua solicitação. Por favor, tente novamente mais tarde.";
                code = "internal_error";
                // Nível Error: erro inesperado do sistema com stack trace completo
                _logger.LogError(
                    exception,
                    "[ERROR] Exceção não tratada | Path: {Path} | Method: {Method} | TraceId: {TraceId}",
                    context.Request.Path,
                    context.Request.Method,
                    context.TraceIdentifier);
                break;
        }

        context.Response.StatusCode = statusCode;

        var response = new
        {
            status = statusCode,
            title,
            detail,
            code,
            instance = context.Request.Path.Value,
            traceId = context.TraceIdentifier
        };

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        });

        await context.Response.WriteAsync(json);
    }
}
