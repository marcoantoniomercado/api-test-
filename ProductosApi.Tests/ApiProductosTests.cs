using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using ProductosApi.Contracts;

namespace ProductosApi.Tests;

public sealed class ApiProductosTests : ApiTestBase
{
    [Fact]
    public async Task GetTodos_SinProductos_Retorna200YArregloVacio()
    {
        await using var factory = new ProductosApiFactory();
        using var client = CrearCliente(factory);

        var response = await client.GetAsync("/api/productos");
        var productos =
            await response.Content.ReadFromJsonAsync<List<ProductoResponse>>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(productos!);
    }

    [Fact]
    public async Task GetTodos_ConProductos_LosRetornaOrdenadosPorId()
    {
        await using var factory = new ProductosApiFactory();
        using var client = CrearCliente(factory);
        var primero = await CrearProductoAsync(client, "Producto uno");
        var segundo = await CrearProductoAsync(client, "Producto dos");

        var productos = await client.GetFromJsonAsync<List<ProductoResponse>>(
            "/api/productos");

        Assert.Equal([primero.Id, segundo.Id], productos!.Select(p => p.Id));
    }

    [Fact]
    public async Task Post_DatosValidos_Retorna201LocationYProductoCreado()
    {
        await using var factory = new ProductosApiFactory();
        using var client = CrearCliente(factory);

        var response = await client.PostAsJsonAsync(
            "/api/productos",
            new CrearProductoRequest
            {
                Nombre = "  Monitor 4K  ",
                Precio = 249990.90m,
                Stock = 3
            });
        var producto =
            await response.Content.ReadFromJsonAsync<ProductoResponse>();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(producto);
        Assert.True(producto.Id > 0);
        Assert.Equal("Monitor 4K", producto.Nombre);
        Assert.Equal(
            $"/api/productos/{producto.Id}",
            response.Headers.Location!.AbsolutePath);

        var persistido = await client.GetFromJsonAsync<ProductoResponse>(
            response.Headers.Location);
        Assert.Equal(producto, persistido);
    }

    [Theory]
    [InlineData("", 10, 1)]
    [InlineData("A", 10, 1)]
    [InlineData("Producto", 0, 1)]
    [InlineData("Producto", 10, -1)]
    public async Task Post_DatosInvalidos_Retorna400(
        string nombre,
        double precio,
        int stock)
    {
        await using var factory = new ProductosApiFactory();
        using var client = CrearCliente(factory);

        var response = await client.PostAsJsonAsync(
            "/api/productos",
            new CrearProductoRequest
            {
                Nombre = nombre,
                Precio = (decimal)precio,
                Stock = stock
            });
        var problem =
            await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        Assert.NotEmpty(problem!.Errors);
    }

    [Fact]
    public async Task Post_JsonMalformado_Retorna400()
    {
        await using var factory = new ProductosApiFactory();
        using var client = CrearCliente(factory);
        using var content = new StringContent(
            "{\"nombre\":",
            System.Text.Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync("/api/productos", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetPorId_ProductoExistente_Retorna200()
    {
        await using var factory = new ProductosApiFactory();
        using var client = CrearCliente(factory);
        var creado = await CrearProductoAsync(client);

        var response = await client.GetAsync($"/api/productos/{creado.Id}");
        var producto =
            await response.Content.ReadFromJsonAsync<ProductoResponse>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(creado, producto);
    }

    [Fact]
    public async Task GetPorId_ProductoInexistente_Retorna404ProblemDetails()
    {
        await using var factory = new ProductosApiFactory();
        using var client = CrearCliente(factory);

        var response = await client.GetAsync("/api/productos/9999");
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("Producto no encontrado", problem!.Title);
        Assert.Equal("/api/productos/9999", problem.Instance);
    }

    [Fact]
    public async Task Put_ProductoExistente_Retorna204YActualiza()
    {
        await using var factory = new ProductosApiFactory();
        using var client = CrearCliente(factory);
        var creado = await CrearProductoAsync(client);

        var response = await client.PutAsJsonAsync(
            $"/api/productos/{creado.Id}",
            new ActualizarProductoRequest
            {
                Nombre = "  Teclado RGB  ",
                Precio = 54990.90m,
                Stock = 8
            });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync());

        var actualizado = await client.GetFromJsonAsync<ProductoResponse>(
            $"/api/productos/{creado.Id}");
        Assert.Equal("Teclado RGB", actualizado!.Nombre);
        Assert.Equal(54990.90m, actualizado.Precio);
        Assert.Equal(8, actualizado.Stock);
    }

    [Fact]
    public async Task Put_ProductoInexistente_Retorna404ProblemDetails()
    {
        await using var factory = new ProductosApiFactory();
        using var client = CrearCliente(factory);

        var response = await client.PutAsJsonAsync(
            "/api/productos/9999",
            new ActualizarProductoRequest
            {
                Nombre = "Producto inexistente",
                Precio = 10,
                Stock = 1
            });
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("Producto no encontrado", problem!.Title);
    }

    [Fact]
    public async Task Put_DatosInvalidos_Retorna400YNoModifica()
    {
        await using var factory = new ProductosApiFactory();
        using var client = CrearCliente(factory);
        var creado = await CrearProductoAsync(client);

        var response = await client.PutAsJsonAsync(
            $"/api/productos/{creado.Id}",
            new ActualizarProductoRequest
            {
                Nombre = "",
                Precio = 0,
                Stock = -1
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var sinCambios = await client.GetFromJsonAsync<ProductoResponse>(
            $"/api/productos/{creado.Id}");
        Assert.Equal(creado, sinCambios);
    }

    [Fact]
    public async Task Delete_ProductoExistente_Retorna204YLoElimina()
    {
        await using var factory = new ProductosApiFactory();
        using var client = CrearCliente(factory);
        var creado = await CrearProductoAsync(client);

        var response = await client.DeleteAsync(
            $"/api/productos/{creado.Id}");
        var consulta = await client.GetAsync(
            $"/api/productos/{creado.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, consulta.StatusCode);
    }

    [Fact]
    public async Task Delete_ProductoInexistente_Retorna404ProblemDetails()
    {
        await using var factory = new ProductosApiFactory();
        using var client = CrearCliente(factory);

        var response = await client.DeleteAsync("/api/productos/9999");
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("Producto no encontrado", problem!.Title);
    }

    [Theory]
    [InlineData("/api/productos/0")]
    [InlineData("/api/productos/-1")]
    public async Task IdNoPositivo_NoCoincideConLaRuta(string ruta)
    {
        await using var factory = new ProductosApiFactory();
        using var client = CrearCliente(factory);

        var response = await client.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
