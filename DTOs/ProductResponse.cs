namespace ProductApi.DTOs;

public sealed record ProductResponse(int Id, string Name, decimal Price, int Stock);
