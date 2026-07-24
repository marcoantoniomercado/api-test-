using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using ProductosApi.Contracts;

namespace ProductosApi.Tests;

public abstract class ApiTestBase
{
    protected static HttpClient CrearCliente(ProductosApiFactory factory)
    {
        return factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });
    }

    protected static async Task<ProductoResponse> CrearProductoAsync(
        HttpClient client,
        string nombre = "Teclado mecánico",
        decimal precio = 49990.90m,
        int stock = 12)
    {
        var response = await client.PostAsJsonAsync(
            "/api/productos",
            new CrearProductoRequest
            {
                Nombre = nombre,
                Precio = precio,
                Stock = stock
            });
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<ProductoResponse>())!;
    }
}
