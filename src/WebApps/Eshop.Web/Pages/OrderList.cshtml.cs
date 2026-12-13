using Eshop.Web.Models.Ordering;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Eshop.Web.Pages
{
    public class OrderListModel(IOrderingService _orderingService, ILogger<OrderListModel> _logger) : PageModel
    {
        public IEnumerable<OrderModel> Orders { get; set; } = [];
        public async Task<IActionResult> OnGetAsync()
        {
            Guid customerId = Guid.Parse("58c49479-ec65-4de2-86e7-033c546291aa"); // Replace with the actual customer ID
            var response = await _orderingService.GetOrdersByCustomer(customerId);
            Orders=response.Orders;
            return Page();
        }
    }
}
