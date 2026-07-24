using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using ProductosApi.Contracts;

namespace ProductosApi.Tests;

public sealed partial class InfraestructuraTests : ApiTestBase
{
    [Fact]
    public async Task Swagger_EstaDisponibleEnAmbienteProduction()
    {
        await using var factory = new ProductosApiFactory();
        using var client = CrearCliente(factory);

        var response = await client.GetAsync("/swagger/index.html");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(
            "Swagger UI",
            await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task OpenApi_DescribeLosCincoEndpointsCrud()
    {
        await using var factory = new ProductosApiFactory();
        using var client = CrearCliente(factory);

        var document = await client.GetStringAsync("/swagger/v1/swagger.json");

        Assert.Contains("\"/api/productos\"", document);
        Assert.Contains("\"/api/productos/{id}\"", document);
        Assert.Contains("\"get\"", document);
        Assert.Contains("\"post\"", document);
        Assert.Contains("\"put\"", document);
        Assert.Contains("\"delete\"", document);
    }

    [Fact]
    public async Task VistasMvc_RenderizanFlujoCompleto()
    {
        await using var factory = new ProductosApiFactory();
        using var client = CrearCliente(factory);
        var creado = await CrearProductoAsync(client);

        foreach (var ruta in new[]
                 {
                     "/",
                     "/ProductosMvc",
                     "/ProductosMvc/Create",
                     $"/ProductosMvc/Details/{creado.Id}",
                     $"/ProductosMvc/Edit/{creado.Id}",
                     $"/ProductosMvc/Delete/{creado.Id}"
                 })
        {
            var response = await client.GetAsync(ruta);
            var html = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("<!DOCTYPE html>", html);
        }
    }

    [Fact]
    public async Task FormularioMvc_ConAntiforgery_CreaProducto()
    {
        await using var factory = new ProductosApiFactory();
        using var client = CrearCliente(factory);
        var formPage = await client.GetAsync("/ProductosMvc/Create");
        var html = await formPage.Content.ReadAsStringAsync();
        var token = AntiforgeryTokenRegex().Match(html).Groups["token"].Value;
        var cookie = formPage.Headers
            .GetValues("Set-Cookie")
            .Select(value => value.Split(';')[0])
            .Single(value => value.StartsWith(
                ".AspNetCore.Antiforgery.",
                StringComparison.Ordinal));

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "/ProductosMvc/Create");
        request.Headers.Add("Cookie", cookie);
        request.Content = new FormUrlEncodedContent(
        [
            new("__RequestVerificationToken", token),
            new("Nombre", "Mouse inalámbrico"),
            new("Precio", "29990.90"),
            new("Stock", "6")
        ]);

        var response = await client.SendAsync(request);
        var productos = await client.GetFromJsonAsync<List<ProductoResponse>>(
            "/api/productos");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/", response.Headers.Location!.OriginalString);
        Assert.Contains(productos!, p => p.Nombre == "Mouse inalámbrico");
    }

    [GeneratedRegex(
        @"name=""__RequestVerificationToken"".*?value=""(?<token>[^""]+)""",
        RegexOptions.Singleline)]
    private static partial Regex AntiforgeryTokenRegex();
}
