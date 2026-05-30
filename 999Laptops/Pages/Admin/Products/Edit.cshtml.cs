using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using LaptopEcommerceAndMore.Data;
using LaptopEcommerceAndMore.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace LaptopEcommerceAndMore.Pages.Admin.Products
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public LaptopEcommerceAndMore.Models.Products Product { get; set; }

        public SelectList BrandSelectList { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Product = await _context.Products.FirstOrDefaultAsync(p => p.ProductID == id);

            if (Product == null)
            {
                return NotFound();
            }

            var brands = await _context.Brands
                .OrderBy(b => b.BrandName)
                .ToListAsync();

            BrandSelectList = new SelectList(brands, "BrandId", "BrandName", Product.BrandID);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            // FORCE BYPASS: Remove the exact navigation properties failing validation
            ModelState.Remove("Product.Brand");
            ModelState.Remove("Product.Category");
            ModelState.Remove("Product.ProductDetails");

            // Also safe to include common background fields just in case
            ModelState.Remove("Product.Status");
            ModelState.Remove("Product.CreatedAt");
            ModelState.Remove("Product.Reviews");

            // Re-evaluate validation safety matrix without the navigation blockers
            if (!ModelState.IsValid)
            {
                var brands = await _context.Brands
                    .OrderBy(b => b.BrandName)
                    .ToListAsync();
                BrandSelectList = new SelectList(brands, "BrandId", "BrandName", Product.BrandID);

                return Page();
            }

            var existingProduct = await _context.Products.FirstOrDefaultAsync(p => p.ProductID == id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            // Map modified values over to target database tracked object references
            existingProduct.ProductName = Product.ProductName;
            existingProduct.Description = Product.Description ?? string.Empty;
            existingProduct.BrandID = Product.BrandID;
            existingProduct.CategoryID = Product.CategoryID;
            existingProduct.BasePrice = Product.BasePrice;
            existingProduct.StockQuantity = Product.StockQuantity;
            existingProduct.ProductImage = Product.ProductImage ?? string.Empty;
            existingProduct.Status = Product.Status ?? "Active";

            _context.Products.Update(existingProduct);
            await _context.SaveChangesAsync();

            // Route cleanly out to your new custom layout page step
            return RedirectToPage("./ManageDescription", new { id = existingProduct.ProductID });
        }
    }
}