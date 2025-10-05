namespace LAB07WEB.Middleware;

public class RoleBasedAccessMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RoleBasedAccessMiddleware> _logger;
    
    public RoleBasedAccessMiddleware(RequestDelegate next, ILogger<RoleBasedAccessMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        // Verificar si la ruta requiere autorización
        var endpoint = context.GetEndpoint();
        var requiresAuth = endpoint?.Metadata?.GetMetadata<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>() != null;
        
        if (!requiresAuth)
        {
            await _next(context);
            return;
        }
        
        var userRole = context.User?.Claims?.FirstOrDefault(c => c.Type == "role")?.Value;
        
        _logger.LogInformation($"Usuario con rol: {userRole ?? "Sin rol"}");
        
        if (string.IsNullOrEmpty(userRole) || userRole != "Admin")
        {
            context.Response.StatusCode = 403;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(
                System.Text.Json.JsonSerializer.Serialize(new
                {
                    error = "Acceso denegado. El rol del usuario no tiene permisos.",
                    requiredRole = "Admin",
                    currentRole = userRole ?? "Sin rol"
                })
            );
            return;
        }
        
        await _next(context);
    }
}