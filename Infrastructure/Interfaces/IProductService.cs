using Core.Dtos.ProductDto;
using Core.Entity;
using Core.Filters;
using Core.Responses;

namespace Infrastructure.Interfaces;

public interface IProductService
{
    Task<Response<List<GetProductDto>>> GetProductsAsync(ProductFilter filter);
    Task<Response<GetProductDto?>> GetProductByIdAsync(int id);
    Task<Response<GetProductDto>> CreateProductAsync(CreateProductDto dto);
    Task<Response<GetProductDto>> UpdateProductAsync(UpdateProductDto dto, int productId);
    Task<Response<string>> DeleteProductAsync(int productId);
}