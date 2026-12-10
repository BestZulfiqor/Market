using System.Net;
using AutoMapper;
using Core.Dtos.ProductDto;
using Core.Entity;
using Core.Filters;
using Core.Responses;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class ProductService(DataContext context, IMapper mapper) : IProductService
{
    public async Task<Response<List<GetProductDto>>> GetProductsAsync(ProductFilter filter)
    {
        var data = await context.Products.ToListAsync();
        var products = mapper.Map<List<GetProductDto>>(data);
        return new PagedResponce<List<GetProductDto>>(products, filter.PageNumber, filter.PageSize, products.Count);
    }

    public async Task<Response<GetProductDto?>> GetProductByIdAsync(int id)
    {
        var product = await context.Products.Where(p => p.Id == id).FirstOrDefaultAsync();
        return new Response<GetProductDto?>(product != null ? mapper.Map<GetProductDto>(product) : null);
    }

    public async Task<Response<GetProductDto>> CreateProductAsync(CreateProductDto dto)
    {
        var product = mapper.Map<Product>(dto);
        context.Products.Add(product);
        var result = await context.SaveChangesAsync();
        return result == 0
            ? new Response<GetProductDto>(HttpStatusCode.BadRequest, "Failed to create product")
            : new Response<GetProductDto>(mapper.Map<GetProductDto>(product));
    }

    public async Task<Response<GetProductDto>> UpdateProductAsync(UpdateProductDto dto, int productId)
    {
        var product = await context.Products.FindAsync(productId);
        if (product == null) return new Response<GetProductDto>(HttpStatusCode.NotFound, "Product not found");

        mapper.Map(dto, product);
        var result = await context.SaveChangesAsync();
        return result == 0
            ? new Response<GetProductDto>(HttpStatusCode.BadRequest, "Failed to update product")
            : new Response<GetProductDto>(mapper.Map<GetProductDto>(product));
    }

    public async Task<Response<string>> DeleteProductAsync(int productId)
    {
        var product = await context.Products.FindAsync(productId);
        if (product == null) return new Response<string>(HttpStatusCode.NotFound, "Product not found");

        context.Products.Remove(product);
        var result = await context.SaveChangesAsync();
        return result == 0
            ? new Response<string>(HttpStatusCode.BadRequest, "Failed to delete product")
            : new Response<string>("Product deleted successfully");
    }
}