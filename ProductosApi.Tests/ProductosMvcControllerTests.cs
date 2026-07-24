using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductosApi.Controllers;
using ProductosApi.Data;
using ProductosApi.Models;
using ProductosApi.Services;

namespace ProductosApi.Tests;

public sealed class ProductosMvcControllerTests
{
    [Fact]
    public async Task Index_RetornaProductos()
    {
        await using var scenario = await Scenario.CrearAsync(conProducto: true);

        var result = Assert.IsType<ViewResult>(
            await scenario.Controller.Index());
        var productos =
            Assert.IsAssignableFrom<IEnumerable<Producto>>(result.Model);

        Assert.Single(productos);
    }

    [Fact]
    public void CreateGet_RetornaVista()
    {
        using var context = CrearContexto();
        var controller = CrearController(context);

        Assert.IsType<ViewResult>(controller.Create());
    }

    [Fact]
    public async Task CreatePost_ModeloValido_CreaYRedirige()
    {
        await using var scenario = await Scenario.CrearAsync();
        var producto = NuevoProducto();

        var result = await scenario.Controller.Create(producto);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(1, await scenario.Context.Productos.CountAsync());
    }

    [Fact]
    public async Task CreatePost_ModeloInvalido_RetornaVista()
    {
        await using var scenario = await Scenario.CrearAsync();
        scenario.Controller.ModelState.AddModelError("Nombre", "Requerido");
        var producto = NuevoProducto();

        var result = Assert.IsType<ViewResult>(
            await scenario.Controller.Create(producto));

        Assert.Same(producto, result.Model);
        Assert.Empty(scenario.Context.Productos);
    }

    [Fact]
    public async Task Details_Existente_RetornaVista()
    {
        await using var scenario = await Scenario.CrearAsync(conProducto: true);

        var result = Assert.IsType<ViewResult>(
            await scenario.Controller.Details(scenario.Producto!.Id));

        Assert.Equal(
            scenario.Producto.Id,
            Assert.IsType<Producto>(result.Model).Id);
    }

    [Fact]
    public async Task Details_Inexistente_Retorna404()
    {
        await using var scenario = await Scenario.CrearAsync();

        Assert.IsType<NotFoundResult>(
            await scenario.Controller.Details(9999));
    }

    [Fact]
    public async Task EditGet_Existente_RetornaVista()
    {
        await using var scenario = await Scenario.CrearAsync(conProducto: true);

        var result = Assert.IsType<ViewResult>(
            await scenario.Controller.Edit(scenario.Producto!.Id));

        Assert.Equal(
            scenario.Producto.Id,
            Assert.IsType<Producto>(result.Model).Id);
    }

    [Fact]
    public async Task EditGet_Inexistente_Retorna404()
    {
        await using var scenario = await Scenario.CrearAsync();

        Assert.IsType<NotFoundResult>(
            await scenario.Controller.Edit(9999));
    }

    [Fact]
    public async Task EditPost_IdsDiferentes_Retorna400()
    {
        await using var scenario = await Scenario.CrearAsync(conProducto: true);

        var result = await scenario.Controller.Edit(
            scenario.Producto!.Id + 1,
            scenario.Producto);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task EditPost_ModeloInvalido_RetornaVista()
    {
        await using var scenario = await Scenario.CrearAsync(conProducto: true);
        scenario.Controller.ModelState.AddModelError("Nombre", "Requerido");

        var result = Assert.IsType<ViewResult>(
            await scenario.Controller.Edit(
                scenario.Producto!.Id,
                scenario.Producto));

        Assert.Same(scenario.Producto, result.Model);
    }

    [Fact]
    public async Task EditPost_Existente_ActualizaYRedirige()
    {
        await using var scenario = await Scenario.CrearAsync(conProducto: true);
        var actualizado = new Producto
        {
            Id = scenario.Producto!.Id,
            Nombre = "  Monitor 4K  ",
            Precio = 249990,
            Stock = 2
        };

        var result = await scenario.Controller.Edit(
            actualizado.Id,
            actualizado);
        var persistido = await scenario.Context.Productos.FindAsync(
            actualizado.Id);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Monitor 4K", persistido!.Nombre);
    }

    [Fact]
    public async Task EditPost_Inexistente_Retorna404()
    {
        await using var scenario = await Scenario.CrearAsync();
        var producto = NuevoProducto();
        producto.Id = 9999;

        Assert.IsType<NotFoundResult>(
            await scenario.Controller.Edit(producto.Id, producto));
    }

    [Fact]
    public async Task DeleteGet_Existente_RetornaVista()
    {
        await using var scenario = await Scenario.CrearAsync(conProducto: true);

        var result = Assert.IsType<ViewResult>(
            await scenario.Controller.Delete(scenario.Producto!.Id));

        Assert.Equal(
            scenario.Producto.Id,
            Assert.IsType<Producto>(result.Model).Id);
    }

    [Fact]
    public async Task DeleteGet_Inexistente_Retorna404()
    {
        await using var scenario = await Scenario.CrearAsync();

        Assert.IsType<NotFoundResult>(
            await scenario.Controller.Delete(9999));
    }

    [Fact]
    public async Task DeletePost_Existente_EliminaYRedirige()
    {
        await using var scenario = await Scenario.CrearAsync(conProducto: true);

        var result = await scenario.Controller.DeleteConfirmed(
            scenario.Producto!.Id);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Empty(scenario.Context.Productos);
    }

    [Fact]
    public async Task DeletePost_Inexistente_Retorna404()
    {
        await using var scenario = await Scenario.CrearAsync();

        Assert.IsType<NotFoundResult>(
            await scenario.Controller.DeleteConfirmed(9999));
    }

    private static AppDbContext CrearContexto()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"MvcTests-{Guid.NewGuid()}")
            .Options;
        return new AppDbContext(options);
    }

    private static ProductosMvcController CrearController(
        AppDbContext context)
    {
        return new ProductosMvcController(new ProductoService(context));
    }

    private static Producto NuevoProducto()
    {
        return new Producto
        {
            Nombre = "Monitor",
            Precio = 199990,
            Stock = 4
        };
    }

    private sealed class Scenario : IAsyncDisposable
    {
        private Scenario(
            AppDbContext context,
            ProductosMvcController controller,
            Producto? producto)
        {
            Context = context;
            Controller = controller;
            Producto = producto;
        }

        public AppDbContext Context { get; }

        public ProductosMvcController Controller { get; }

        public Producto? Producto { get; }

        public static async Task<Scenario> CrearAsync(
            bool conProducto = false)
        {
            var context = CrearContexto();
            Producto? producto = null;

            if (conProducto)
            {
                producto = NuevoProducto();
                context.Productos.Add(producto);
                await context.SaveChangesAsync();
            }

            return new Scenario(
                context,
                CrearController(context),
                producto);
        }

        public ValueTask DisposeAsync()
        {
            return Context.DisposeAsync();
        }
    }
}
