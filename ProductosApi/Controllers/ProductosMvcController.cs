using Microsoft.AspNetCore.Mvc;
using ProductosApi.Models;
using ProductosApi.Services;

namespace ProductosApi.Controllers;

public sealed class ProductosMvcController(IProductoService service) : Controller
{
    public async Task<IActionResult> Index(
        CancellationToken cancellationToken = default)
    {
        return View(await service.ObtenerTodosAsync(cancellationToken));
    }

    public async Task<IActionResult> Details(
        int id,
        CancellationToken cancellationToken = default)
    {
        var producto = await service.ObtenerPorIdAsync(id, cancellationToken);
        return producto is null ? NotFound() : View(producto);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Nombre,Precio,Stock")] Producto producto,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return View(producto);
        }

        await service.CrearAsync(
            producto.Nombre,
            producto.Precio,
            producto.Stock,
            cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(
        int id,
        CancellationToken cancellationToken = default)
    {
        var producto = await service.ObtenerPorIdAsync(id, cancellationToken);
        return producto is null ? NotFound() : View(producto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Nombre,Precio,Stock")] Producto producto,
        CancellationToken cancellationToken = default)
    {
        if (id != producto.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(producto);
        }

        var actualizado = await service.ActualizarAsync(
            id,
            producto.Nombre,
            producto.Precio,
            producto.Stock,
            cancellationToken);

        return actualizado
            ? RedirectToAction(nameof(Index))
            : NotFound();
    }

    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken = default)
    {
        var producto = await service.ObtenerPorIdAsync(id, cancellationToken);
        return producto is null ? NotFound() : View(producto);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        int id,
        CancellationToken cancellationToken = default)
    {
        var eliminado = await service.EliminarAsync(id, cancellationToken);
        return eliminado
            ? RedirectToAction(nameof(Index))
            : NotFound();
    }
}
