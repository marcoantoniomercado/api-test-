using Microsoft.AspNetCore.Mvc;
using ProductosApi.Contracts;
using ProductosApi.Models;
using ProductosApi.Services;

namespace ProductosApi.Controllers;

/// <summary>Expone las operaciones REST de productos.</summary>
[ApiController]
[Route("api/productos")]
public sealed class ProductosController(IProductoService service) : ControllerBase
{
    /// <summary>Obtiene todos los productos ordenados por identificador.</summary>
    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<ProductoResponse>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProductoResponse>>>
        GetProductos(CancellationToken cancellationToken)
    {
        var productos = await service.ObtenerTodosAsync(cancellationToken);
        return Ok(productos.Select(Mapear).ToList());
    }

    /// <summary>Obtiene un producto por su identificador.</summary>
    [HttpGet("{id:int:min(1)}", Name = nameof(GetProducto))]
    [ProducesResponseType(typeof(ProductoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoResponse>> GetProducto(
        int id,
        CancellationToken cancellationToken)
    {
        var producto = await service.ObtenerPorIdAsync(id, cancellationToken);
        return producto is null
            ? ProductoNoEncontrado(id)
            : Ok(Mapear(producto));
    }

    /// <summary>Crea un producto y devuelve su ubicación.</summary>
    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(ProductoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductoResponse>> CrearProducto(
        [FromBody] CrearProductoRequest request,
        CancellationToken cancellationToken)
    {
        var producto = await service.CrearAsync(
            request.Nombre,
            request.Precio,
            request.Stock,
            cancellationToken);
        var response = Mapear(producto);

        return CreatedAtRoute(
            nameof(GetProducto),
            new { id = producto.Id },
            response);
    }

    /// <summary>Reemplaza los datos editables de un producto.</summary>
    [HttpPut("{id:int:min(1)}")]
    [Consumes("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ActualizarProducto(
        int id,
        [FromBody] ActualizarProductoRequest request,
        CancellationToken cancellationToken)
    {
        var actualizado = await service.ActualizarAsync(
            id,
            request.Nombre,
            request.Precio,
            request.Stock,
            cancellationToken);

        return actualizado ? NoContent() : ProductoNoEncontrado(id);
    }

    /// <summary>Elimina definitivamente un producto.</summary>
    [HttpDelete("{id:int:min(1)}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EliminarProducto(
        int id,
        CancellationToken cancellationToken)
    {
        var eliminado = await service.EliminarAsync(id, cancellationToken);
        return eliminado ? NoContent() : ProductoNoEncontrado(id);
    }

    private ObjectResult ProductoNoEncontrado(int id)
    {
        return Problem(
            type: "https://www.rfc-editor.org/rfc/rfc9110#section-15.5.5",
            title: "Producto no encontrado",
            statusCode: StatusCodes.Status404NotFound,
            detail: $"No existe un producto con el identificador {id}.",
            instance: HttpContext.Request.Path);
    }

    private static ProductoResponse Mapear(Producto producto)
    {
        return new ProductoResponse(
            producto.Id,
            producto.Nombre,
            producto.Precio,
            producto.Stock);
    }
}
