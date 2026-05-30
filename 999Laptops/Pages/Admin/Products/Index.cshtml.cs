using LaptopEcommerceAndMore.Data;
using LaptopEcommerceAndMore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace LaptopEcommerceAndMore.Pages.Admin.Products
{
    [Authorize(Policy = "WarehouseOnly")]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<LaptopEcommerceAndMore.Models.Products> ProductsList { get; set; } = new List<LaptopEcommerceAndMore.Models.Products>();

        public async Task OnGetAsync()
        {
            ProductsList = await _context.Products
                .Include(p => p.Brand)
                .OrderBy(p => p.ProductName)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            // Find product by id
            var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductID == id);

            // Return not found if product doesn't exist
            if (product == null)
            {
                return NotFound();
            }

            // Remove product from database
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            // Redirect back to index
            return RedirectToPage();
        }
    }
}

