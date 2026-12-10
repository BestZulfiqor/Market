using Core.Dtos.ProductDto;
using Core.Filters;
using Core.Responses;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<Response<List<GetProductDto>>> GetProducts([FromQuery] ProductFilter filter)
    {
        return await productService.GetProductsAsync(filter);
    }

    [HttpPost]
    public async Task<Response<GetProductDto>> CreateProduct([FromBody] CreateProductDto productDto)
    {
        var product = await productService.CreateProductAsync(productDto);
        return product;
    }

    [HttpGet("{id}")]
    public async Task<Response<GetProductDto?>> GetProductById(int id)
    {
        var product = await productService.GetProductByIdAsync(id);
        return product;
    }
    
    [HttpPut("{id}")]
    public async Task<Response<GetProductDto>> UpdateProduct(int id, [FromBody] UpdateProductDto productDto, int productId)
    {
        return await productService.UpdateProductAsync(productDto, productId);
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> DeleteProduct(int id)
    {
        return await productService.DeleteProductAsync(id);
    }
}