using Microsoft.AspNetCore.Mvc;
using ProductApi.DTOs;
using ProductApi.Models;

namespace ProductApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static readonly List<Product> Products = new()
    {
        new Product
        {
            Id = 1,
            Name = "Laptop",
            Price = 15000000,
            Quantity = 10,
            CreatedAt = DateTime.UtcNow
        },
        new Product
        {
            Id = 2,
            Name = "Chuột",
            Price = 300000,
            Quantity = 50,
            CreatedAt = DateTime.UtcNow
        }
    };

    [HttpGet]
    public IActionResult GetAll(string? search, int page = 1)
    {
        const int pageSize = 2;

        var query = Products.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p =>
                p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var result = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(ToResponseDto)
            .ToList();

        return Ok(result);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);

        if (product == null)
        {
            return NotFound("Không tìm thấy sản phẩm.");
        }

        return Ok(ToResponseDto(product));
    }

    [HttpPost]
    public IActionResult Create(ProductCreateDto productDto)
    {
        var product = new Product
        {
            Id = Products.Count == 0 ? 1 : Products.Max(p => p.Id) + 1,
            Name = productDto.Name,
            Price = productDto.Price,
            Quantity = productDto.Quantity,
            CreatedAt = DateTime.UtcNow
        };

        Products.Add(product);

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            ToResponseDto(product));
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, ProductUpdateDto productDto)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);

        if (product == null)
        {
            return NotFound("Không tìm thấy sản phẩm.");
        }

        product.Name = productDto.Name;
        product.Price = productDto.Price;
        product.Quantity = productDto.Quantity;
        product.UpdatedAt = DateTime.UtcNow;

        return Ok(ToResponseDto(product));
    }

    private static ProductResponseDto ToResponseDto(Product product)
    {
        return new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Quantity = product.Quantity,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}
