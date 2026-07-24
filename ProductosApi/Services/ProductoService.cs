using Microsoft.EntityFrameworkCore;
using ProductosApi.Data;
using ProductosApi.Models;

namespace ProductosApi.Services;

public sealed class ProductoService(AppDbContext context) : IProductoService
{
    public async Task<IReadOnlyList<Producto>> ObtenerTodosAsync(
        CancellationToken cancellationToken = default)
    {
        return await context.Productos
            .AsNoTracking()
            .OrderBy(producto => producto.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Producto?> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await context.Productos
            .AsNoTracking()
            .FirstOrDefaultAsync(
                producto => producto.Id == id,
                cancellationToken);
    }

    public async Task<Producto> CrearAsync(
        string nombre,
        decimal precio,
        int stock,
        CancellationToken cancellationToken = default)
    {
        var producto = new Producto
        {
            Nombre = nombre.Trim(),
            Precio = precio,
            Stock = stock
        };

        context.Productos.Add(producto);
        await context.SaveChangesAsync(cancellationToken);
        return producto;
    }

    public async Task<bool> ActualizarAsync(
        int id,
        string nombre,
        decimal precio,
        int stock,
        CancellationToken cancellationToken = default)
    {
        var producto = await context.Productos.FindAsync(
            [id],
            cancellationToken);

        if (producto is null)
        {
            return false;
        }

        producto.Nombre = nombre.Trim();
        producto.Precio = precio;
        producto.Stock = stock;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> EliminarAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var producto = await context.Productos.FindAsync(
            [id],
            cancellationToken);

        if (producto is null)
        {
            return false;
        }

        context.Productos.Remove(producto);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
