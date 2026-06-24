using ProductApi.Common;
using ProductApi.DTOs;
using ProductApi.Mappers;
using ProductApi.Repositories;

namespace ProductApi.Services;

public sealed class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository) => _repository = repository;

    public async Task<Result<IEnumerable<ProductResponse>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var products = await _repository.GetAllAsync(cancellationToken);
        var response = products.Select(ProductMapper.ToResponse).ToList();
        return Result<IEnumerable<ProductResponse>>.Success(response);
    }

    public async Task<Result<ProductResponse>> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return Result<ProductResponse>.NotFound($"Product {id} was not found.");
        }

        return Result<ProductResponse>.Success(ProductMapper.ToResponse(product));
    }

    public async Task<Result<ProductResponse>> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken)
    {
        var entity = ProductMapper.ToEntity(request);
        var created = await _repository.AddAsync(entity, cancellationToken);
        return Result<ProductResponse>.Success(ProductMapper.ToResponse(created));
    }

    public async Task<Result<ProductResponse>> UpdateAsync(int id, UpdateProductRequest request, CancellationToken cancellationToken)
    {
        // Fetch-then-mutate: load the tracked entity, apply changes, persist.
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return Result<ProductResponse>.NotFound($"Product {id} was not found.");
        }

        ProductMapper.ApplyUpdate(entity, request);
        await _repository.UpdateAsync(entity, cancellationToken);
        return Result<ProductResponse>.Success(ProductMapper.ToResponse(entity));
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var deleted = await _repository.DeleteAsync(id, cancellationToken);
        return deleted
            ? Result.Success()
            : Result.NotFound($"Product {id} was not found.");
    }
}
