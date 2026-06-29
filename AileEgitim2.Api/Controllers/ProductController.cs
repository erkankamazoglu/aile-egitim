using AileEgitim2.Data.Context;
using AileEgitim2.Domain.Dtos;
using AileEgitim2.Domain.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AileEgitim2.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : Controller
{
    private readonly ILogger<ProductController> _logger;
    private AppDbContext _context;

    public ProductController(ILogger<ProductController> logger, AppDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAllProductsAsync(CancellationToken ct)
    {
        List<ProductResponse> products =  await _context.Products
            .AsNoTracking()
            .Select(p => new ProductResponse
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name
            })
            .ToListAsync(ct);
        
        return Ok(products);
    }
}