using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LAB07WEB.DTOs;

namespace LAB07WEB.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly ILogger<ProductController> _logger;
    
    public ProductController(ILogger<ProductController> logger)
    {
        _logger = logger;
    }
    
    [HttpPost]
    public IActionResult CreateProduct([FromBody] CreateProductDto product)
    {
        _logger.LogInformation($"Producto recibido: {product.Name}");
        
        return Ok(new
        {
            message = "Producto creado exitosamente",
            product = new
            {
                product.Name,
                product.Price,
                product.Description
            }
        });
    }
    
    [HttpPut("{id}")]
    public IActionResult UpdateProduct(int id, [FromBody] CreateProductDto product)
    {
        return Ok(new
        {
            message = $"Producto {id} actualizado exitosamente",
            product
        });
    }
    
    [HttpGet]
    public IActionResult GetProducts()
    {
        return Ok(new
        {
            message = "Lista de productos",
            products = new[]
            {
                new { Id = 1, Name = "Producto 1", Price = 100.00m },
                new { Id = 2, Name = "Producto 2", Price = 200.00m }
            }
        });
    }
    
    // Endpoint que requiere autenticación (para probar el middleware de roles)
    [HttpDelete("{id}")]
    [Authorize] // Este endpoint requiere autenticación
    public IActionResult DeleteProduct(int id)
    {
        return Ok(new { message = $"Producto {id} eliminado exitosamente" });
    }
    
    // Endpoint para forzar un error (para probar el middleware de errores)
    [HttpGet("error")]
    public IActionResult ThrowError()
    {
        throw new Exception("Este es un error intencional para probar el middleware de manejo de errores");
    }
}