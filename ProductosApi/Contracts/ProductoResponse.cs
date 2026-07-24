namespace ProductosApi.Contracts;

/// <summary>Representación pública de un producto.</summary>
/// <param name="Id">Identificador asignado por el servidor.</param>
/// <param name="Nombre">Nombre comercial.</param>
/// <param name="Precio">Precio unitario.</param>
/// <param name="Stock">Unidades disponibles.</param>
public sealed record ProductoResponse(
    int Id,
    string Nombre,
    decimal Precio,
    int Stock);
