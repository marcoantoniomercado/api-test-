using ProductosApi.Models;

namespace ProductosApi.Services;

public interface IProductoService
{
    Task<IReadOnlyList<Producto>> ObtenerTodosAsync(
        CancellationToken cancellationToken = default);

    Task<Producto?> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Producto> CrearAsync(
        string nombre,
        decimal precio,
        int stock,
        CancellationToken cancellationToken = default);

    Task<bool> ActualizarAsync(
        int id,
        string nombre,
        decimal precio,
        int stock,
        CancellationToken cancellationToken = default);

    Task<bool> EliminarAsync(
        int id,
        CancellationToken cancellationToken = default);
}
