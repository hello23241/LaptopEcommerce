using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LaptopEcommerceAndMore.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Ganss.Xss; // Import the HTML Sanitizer library

namespace LaptopEcommerceAndMore.Pages.Admin.Products
{
    public class ManageDescriptionModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ManageDescriptionModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public int ProductId { get; set; }

        [BindProperty]
        public string ProductName { get; set; }

        [BindProperty]
        public string Description { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductID == id);
            if (product == null) return NotFound();

            ProductId = product.ProductID;
            ProductName = product.ProductName;
            Description = product.Description ?? string.Empty;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductID == ProductId);
            if (product == null) return NotFound();

            // --- DEEP XSS SECURITY SANITIZATION ---
            var sanitizer = new HtmlSanitizer();

            // Optional customization: explicitly allow safe CSS structural styling rules
            sanitizer.AllowedAttributes.Add("style");
            sanitizer.AllowedAttributes.Add("class");

            // Scrub the inputs clean of dangerous nodes (<script>, OnClick events, iframe hijacks)
            string sanitizedHtml = sanitizer.Sanitize(Description);

            // Update database entity model properties safely via EF Parameterization
            product.Description = sanitizedHtml;

            _context.Products.Update(product);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}