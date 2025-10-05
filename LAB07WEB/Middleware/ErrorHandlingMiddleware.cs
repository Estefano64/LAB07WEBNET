using Newtonsoft.Json;

namespace LAB07WEB.Middleware;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;
    
    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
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
            _logger.LogError(ex, "Error no controlado en la aplicación");
            
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";
            
            var errorResponse = new
            {
                message = "Ocurrió un error interno en el servidor",
                details = ex.Message,
                timestamp = DateTime.UtcNow
            };
            
            await context.Response.WriteAsync(JsonConvert.SerializeObject(errorResponse));
        }
    }
}