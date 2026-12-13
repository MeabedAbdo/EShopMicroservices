using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Eshop.Web.Pages
{
    public class CheckoutModel(ICatalogService _catalogService,
        IBasketService _basketService,
        ILogger<CheckoutModel> _logger) : PageModel
    {
        
        public ShoppingCartModel Cart { get; set; } = default!;
        [BindProperty]
        public BasketCheckoutModel Order { get; set; } = default!;
        public async Task<IActionResult> OnGetAsync(string userName)
        {
            Cart = await _basketService.LoadUserBasket("swn");

            if (Cart is null)
            {
                return NotFound();
            }
            ;
            return Page();
        }
        public async Task<IActionResult> OnPostCheckOutAsync()
        {
            _logger.LogInformation("Checkout request for user {UserName} with total price {TotalPrice}", Order.UserName, Order.TotalPrice);
            Cart = await _basketService.LoadUserBasket("swn");
            if (!ModelState.IsValid)
            {
                return Page();
            }
            Order.CustomerId = new Guid("58c49479-ec65-4de2-86e7-033c546291aa");
            Order.TotalPrice = Cart.TotalPrice;
            Order.UserName = Cart.UserName;
            await _basketService.CheckoutBasket(new CheckOutBasketRequest(Order));
            return RedirectToPage("Confirmation","OrderSubmitted");
        }
    }
}
