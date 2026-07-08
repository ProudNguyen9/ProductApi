using Microsoft.AspNetCore.Mvc;
using ProductApi.Models;
namespace ProductApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static List<Product> products = new()
    {
        new Product
        {
            Id = 1,
            Name = "Laptop",
            Price = 15000000
        },
        new Product
        {
            Id = 2,
            Name = "Chuột",
            Price = 300000
        }
    };
    [HttpGet]
    [HttpGet]
public IActionResult GetAll(string? search, int page = 1)
{
    int pageSize = 2;

    var query = products.AsEnumerable();

    if (!string.IsNullOrWhiteSpace(search))
    {
        query = query.Where(p =>
            p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
    }

    var result = query
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToList();

    return Ok(result);
}
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var product = products.FirstOrDefault(p => p.Id == id);

        if (product == null)
        {
            return NotFound("Không tìm thấy sản phẩm.");
        }

        return Ok(product);
    }
    [HttpPost]
    public IActionResult Create(Product product)
    {
        if (products.Any(p => p.Id == product.Id))
    {
        return BadRequest("Id đã tồn tại.");
    }
        products.Add(product);

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            product);
    }
}