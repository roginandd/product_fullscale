using Microsoft.AspNetCore.Mvc;
using ProductApi.Common;
using ProductApi.DTOs;
using ProductApi.Services;

namespace ProductApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _service.GetAllAsync(cancellationToken);
        return ToActionResult(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdAsync(id, cancellationToken);
        return ToActionResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductRequest request, CancellationToken cancellationToken)
    {
        var result = await _service.CreateAsync(request, cancellationToken);
        if (!result.IsSuccess)
        {
            return ErrorResult(result);
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Value!.Id },
            ApiResponse<ProductResponse>.Ok(result.Value));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateProductRequest request, CancellationToken cancellationToken)
    {
        var result = await _service.UpdateAsync(id, request, cancellationToken);
        return ToActionResult(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _service.DeleteAsync(id, cancellationToken);
        return result.IsSuccess ? NoContent() : ErrorResult(result);
    }

    private IActionResult ToActionResult<T>(Result<T> result)
        => result.IsSuccess
            ? Ok(ApiResponse<T>.Ok(result.Value!))
            : ErrorResult(result);

    private IActionResult ErrorResult(Result result)
    {
        var payload = ApiResponse<object>.Fail(result.Error ?? "The request could not be completed.");
        return result.ErrorType switch
        {
            ResultError.NotFound => NotFound(payload),
            ResultError.Validation => BadRequest(payload),
            ResultError.Conflict => Conflict(payload),
            _ => BadRequest(payload)
        };
    }
}
