using ProductApi.Common;
using ProductApi.DTOs;

namespace ProductApi.Services;

public interface IProductService
{
    Task<Result<IEnumerable<ProductResponse>>> GetAllAsync(CancellationToken cancellationToken);

    Task<Result<ProductResponse>> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<Result<ProductResponse>> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken);

    Task<Result<ProductResponse>> UpdateAsync(int id, UpdateProductRequest request, CancellationToken cancellationToken);

    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken);
}
