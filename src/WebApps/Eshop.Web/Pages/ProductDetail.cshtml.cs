using Eshop.Web.Models.Basket;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Eshop.Web.Pages
{
    public class ProductDetailModel(ICatalogService _catalogService, IBasketService _basketService, ILogger<ProductDetailModel> _logger) : PageModel
    {
        public ProductModel Product { get; set; } = new();
        [BindProperty]
        public string Color { get; set; } = default!;
        [BindProperty]
        public int Quantity { get; set; } = default!;
        public async Task<IActionResult> OnGetAsync(Guid productId)
        {
            var result = await _catalogService.GetProductByIdAsync(productId);
            Product = result.Product;
            return Page();
        }
        public async Task<IActionResult> OnPostAddToCartAsync(Guid productId)
        {
            _logger.LogInformation("Add to Cart clicked");
            var product = await _catalogService.GetProductByIdAsync(productId);
            var cart = await _basketService.LoadUserBasket("swn");
            cart.Items.Add(new ShoppingCartItemModel
            {
                ProductId = product.Product.Id,
                ProductName = product.Product.Name,
                Price = product.Product.Price,
                Quantity = 1,
                Color = "Black"
            });
            await _basketService.StoreBasket(new StoreBasketRequest(cart));
            return RedirectToPage("/Cart");
        }

    }
}
