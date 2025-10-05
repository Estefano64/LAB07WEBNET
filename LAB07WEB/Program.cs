using LAB07WEB.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configurar autenticación (requerido para el middleware de roles)
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.RequireHttpsMetadata = false;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Configurar Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// **IMPORTANTE: Orden de los middlewares**
// 1. Primero: Manejo de errores (debe estar al inicio para capturar todos los errores)
app.UseMiddleware<ErrorHandlingMiddleware>();

// 2. Segundo: Validación de parámetros
app.UseMiddleware<ParameterValidationMiddleware>();

// 3. Middlewares nativos
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

// 4. Último: Gestión de roles (después de autenticación)
app.UseMiddleware<RoleBasedAccessMiddleware>();

// Mapear controladores
app.MapControllers();

app.Run();