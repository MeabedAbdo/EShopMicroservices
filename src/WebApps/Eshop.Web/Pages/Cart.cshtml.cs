using Eshop.Web.Models.Basket;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Eshop.Web.Pages
{
    public class CartModel(IBasketService _basketService, ILogger<CartModel> _logger) : PageModel
    {
        public ShoppingCartModel Cart { get; set; } = new();
        public async Task<IActionResult> OnGetAsync()
        {
            Cart = await _basketService.LoadUserBasket("swn");
            return Page();
        }
        public async Task OnPostRemoveToCartAsync(Guid productId)
        {
            _logger.LogInformation("Remove item from Cart clicked");
            Cart = await _basketService.LoadUserBasket("swn");
            Cart.Items.RemoveAll(i => i.ProductId == productId);
            await _basketService.StoreBasket(new StoreBasketRequest(Cart));
        }

    }
}
