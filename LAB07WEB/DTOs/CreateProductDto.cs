using System.ComponentModel.DataAnnotations;

namespace LAB07WEB.DTOs;

public class CreateProductDto
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    public string? Name { get; set; }
    
    [Required(ErrorMessage = "El precio es obligatorio")]
    [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
    public decimal? Price { get; set; }
    
    public string? Description { get; set; }
}