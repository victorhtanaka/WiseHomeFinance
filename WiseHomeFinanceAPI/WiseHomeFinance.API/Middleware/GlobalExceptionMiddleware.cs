using System.Net;
using System.Text.Json;
using WiseHomeFinance.Domain.Exceptions;

namespace WiseHomeFinance.API.Middleware
{
    // Middleware de tratamento global de exceções.
    // Intercepta erros não tratados e devolve uma resposta JSON padronizada.
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        private readonly IHostEnvironment _environment;

        public GlobalExceptionMiddleware(
            RequestDelegate next, 
            ILogger<GlobalExceptionMiddleware> logger,
            IHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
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

        // Traduz exceções conhecidas para códigos HTTP e mensagens amigáveis.
        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var response = context.Response;
            response.ContentType = "application/json";

            var errorResponse = new ErrorResponse();

            switch (exception)
            {
                case ValidationException validationEx:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    errorResponse.Message = validationEx.Message;
                    errorResponse.Errors = validationEx.Errors;
                    _logger.LogWarning(validationEx, "Erro de validação encontrado.");
                    break;

                case EntityNotFoundException notFoundEx:
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    errorResponse.Message = notFoundEx.Message;
                    _logger.LogWarning(notFoundEx, "Entidade não encontrada: {EntityName}", notFoundEx.EntityName);
                    break;

                case AuthenticationException authEx:
                    response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    errorResponse.Message = authEx.Message;
                    _logger.LogWarning(authEx, "Falha de autenticação.");
                    break;

                case BusinessRuleException businessEx:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    errorResponse.Message = businessEx.Message;
                    _logger.LogWarning(businessEx, "Violação de regra de negócio: {RuleName}", businessEx.RuleName);
                    break;

                case UnauthorizedAccessException:
                    response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    errorResponse.Message = "Acesso negado.";
                    _logger.LogWarning(exception, "Tentativa de acesso sem autorização.");
                    break;

                case ArgumentNullException argNullEx:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    errorResponse.Message = $"Parâmetro obrigatório não informado: {argNullEx.ParamName}";
                    _logger.LogWarning(argNullEx, "Parâmetro obrigatório ausente.");
                    break;

                default:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    errorResponse.Message = _environment.IsDevelopment() 
                        ? exception.Message 
                        : "Ocorreu um erro inesperado. Tente novamente em instantes.";
                    _logger.LogError(exception, "Exceção não tratada.");
                    break;
            }

            if (_environment.IsDevelopment())
            {
                errorResponse.StackTrace = exception.StackTrace;
            }

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            var result = JsonSerializer.Serialize(errorResponse, jsonOptions);
            await response.WriteAsync(result);
        }
    }

    
    // Estrutura padrão de resposta de erro da API.
    public class ErrorResponse
    {
        public string Message { get; set; } = string.Empty;
        public IDictionary<string, string[]>? Errors { get; set; }
        public string? StackTrace { get; set; }
    }

    
    // Extensão para registrar o middleware global de exceções no pipeline HTTP.
    public static class GlobalExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app)
        {
            return app.UseMiddleware<GlobalExceptionMiddleware>();
        }
    }
}
