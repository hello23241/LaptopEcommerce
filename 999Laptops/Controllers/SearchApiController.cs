using LaptopEcommerceAndMore.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LaptopEcommerceAndMore.Controllers
{
    [Route("api/search")]
    [ApiController]
    public class SearchApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SearchApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("products")]
        public async Task<IActionResult> GetProductsForSearch()
        {
            var products = await _context.Products
                .Select(p => new
                {
                    id = p.ProductID,
                    name = p.ProductName,
                    image = p.ProductImage,
                    price = p.BasePrice,
                    categoryName = p.Category != null ? p.Category.CategoryName : "Laptops"
                })
                .ToListAsync();

            return Ok(products);
        }
    }
}