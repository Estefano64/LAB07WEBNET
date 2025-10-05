using Microsoft.AspNetCore.Mvc.Controllers;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace LAB07WEB.Middleware;

public class ParameterValidationMiddleware
{
    private readonly RequestDelegate _next;
    
    public ParameterValidationMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Method == HttpMethods.Post || 
            context.Request.Method == HttpMethods.Put)
        {
            // Habilitar buffering para poder leer el body múltiples veces
            context.Request.EnableBuffering();
            
            var model = await DeserializeRequestBody(context);
            
            // Reset del stream para que pueda ser leído nuevamente
            context.Request.Body.Position = 0;
            
            if (model == null)
            {
                context.Response.StatusCode = 400;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(
                    JsonConvert.SerializeObject(new { error = "Cuerpo de la solicitud inválido o vacío." })
                );
                return;
            }
            
            var validationErrors = ValidateModel(model);
            if (validationErrors.Any())
            {
                context.Response.StatusCode = 400;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(
                    JsonConvert.SerializeObject(new { errors = validationErrors })
                );
                return;
            }
        }
        
        await _next(context);
    }
    
    private async Task<object?> DeserializeRequestBody(HttpContext context)
    {
        var contentType = context.Request.ContentType;

        if (contentType != null && contentType.Contains("application/json"))
        {
            var reader = new StreamReader(context.Request.Body, leaveOpen: true);
            var body = await reader.ReadToEndAsync();

            // Buscar el parámetro que viene del Body (marcado con [FromBody])
            var dtoType = context.GetEndpoint()?.Metadata
                ?.OfType<ControllerActionDescriptor>()
                .FirstOrDefault()?.MethodInfo?.GetParameters()
                .FirstOrDefault(p => p.GetCustomAttributes(typeof(Microsoft.AspNetCore.Mvc.FromBodyAttribute), false).Any())
                ?.ParameterType;

            if (dtoType != null && !string.IsNullOrWhiteSpace(body))
            {
                var model = JsonConvert.DeserializeObject(body, dtoType);
                return model;
            }
        }

        return null;
    }
    
    private List<string> ValidateModel(object model)
    {
        var errors = new List<string>();
        var properties = model.GetType().GetProperties();
        
        foreach (var property in properties)
        {
            var value = property.GetValue(model);
            var requiredAttribute = property.GetCustomAttributes(typeof(RequiredAttribute), false)
                .FirstOrDefault() as RequiredAttribute;
            
            if (requiredAttribute != null && value == null)
            {
                errors.Add($"El parámetro '{property.Name}' es obligatorio.");
            }
        }
        
        return errors;
    }
}