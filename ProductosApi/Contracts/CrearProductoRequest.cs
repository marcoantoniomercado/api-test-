using System.ComponentModel.DataAnnotations;

namespace ProductosApi.Contracts;

/// <summary>Datos necesarios para crear un producto.</summary>
public sealed class CrearProductoRequest
{
    /// <example>Teclado mecánico</example>
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(
        100,
        MinimumLength = 2,
        ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string Nombre { get; init; } = string.Empty;

    /// <example>49990.90</example>
    [Range(
        typeof(decimal),
        "0.01",
        "999999999.99",
        ParseLimitsInInvariantCulture = true,
        ErrorMessage = "El precio debe estar entre 0,01 y 999.999.999,99.")]
    public decimal Precio { get; init; }

    /// <example>12</example>
    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
    public int Stock { get; init; }
}
