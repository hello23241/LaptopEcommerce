using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LaptopEcommerceAndMore.Data;
using LaptopEcommerceAndMore.Models;
using LaptopEcommerceAndMore.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LaptopEcommerceAndMore.Pages.Admin.Orders
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IEncryptionService _encryptionService;

        public DetailsModel(ApplicationDbContext context, IEncryptionService encryptionService)
        {
            _context = context;
            _encryptionService = encryptionService;
        }

        public LaptopEcommerceAndMore.Models.Orders Order { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.OrderID == id);

            if (Order == null)
            {
                return NotFound();
            }

            // Decrypt phone and address if they exist
            if (Order.User != null)
            {
                if (!string.IsNullOrEmpty(Order.User.PhoneNumber))
                {
                    try
                    {
                        Order.User.PhoneNumber = _encryptionService.Decrypt(Order.User.PhoneNumber);
                    }
                    catch
                    {
                        // If decryption fails, keep original value
                    }
                }

                if (!string.IsNullOrEmpty(Order.User.Address))
                {
                    try
                    {
                        Order.User.Address = _encryptionService.Decrypt(Order.User.Address);
                    }
                    catch
                    {
                        // If decryption fails, keep original value
                    }
                }
            }

            return Page();
        }

        public async Task<IActionResult> OnPostUpdateStatusAsync(int id, string status)
        {
            Order = await _context.Orders
                .FirstOrDefaultAsync(o => o.OrderID == id);

            if (Order == null)
            {
                return NotFound();
            }

            Order.Status = status;
            _context.Orders.Update(Order);
            await _context.SaveChangesAsync();

            return RedirectToPage(new { id = id });
        }
    }
}

