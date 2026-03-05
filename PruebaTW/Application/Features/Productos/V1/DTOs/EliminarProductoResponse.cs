namespace PruebaTW.Application.Features.Productos.V1.DTOs;

public enum EliminarProductoStatus
{
    Deleted,
    NotFound,
    Referenced
}

public class EliminarProductoResponse
{
    public EliminarProductoStatus Status { get; init; }
}