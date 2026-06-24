namespace ProductApi.DTOs;

public sealed record CreateProductRequest(string Name, decimal Price, int Stock);
