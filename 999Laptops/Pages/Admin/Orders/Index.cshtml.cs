using LaptopEcommerceAndMore.Data;
using LaptopEcommerceAndMore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace LaptopEcommerceAndMore.Pages.Admin.Orders
{
    [Authorize(Policy = "OrderOnly")]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<LaptopEcommerceAndMore.Models.Orders> OrdersList { get; set; } = new List<LaptopEcommerceAndMore.Models.Orders>();

        public async Task OnGetAsync()
        {
            OrdersList = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }
    }
}
