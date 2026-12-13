using Eshop.Web.Models.Basket;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Eshop.Web.Pages
{
    public class IndexModel(ICatalogService _catalogService, IBasketService _basketService, ILogger<IndexModel> _logger) : PageModel
    {
        public IEnumerable<ProductModel> ProductList { get; set; } = new List<ProductModel>();
        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                _logger.LogInformation("Index page is called");
                var result = await _catalogService.GetProductsAsync();
                ProductList = result.Products;
                return Page();
            }
            catch (Exception ex)
            {
                string message = ex.InnerException?.Message.ToString();
                throw;
            }

        }
        
        public async Task<IActionResult> OnPostAddToCartAsync(Guid productId)
        {
            _logger.LogInformation("Add to cart is called for productId: {productId}", productId);
            var product = await _catalogService.GetProductByIdAsync(productId);
            var userName = "swn";

            var basket = await _basketService.LoadUserBasket("swn");
            basket.Items.Add(new ShoppingCartItemModel
            {
                ProductId = product.Product.Id,
                ProductName = product.Product.Name,
                Price = product.Product.Price,
                Quantity = 1,
                Color = "Black"
            });
            await _basketService.StoreBasket(new StoreBasketRequest(basket));
            return RedirectToPage("Cart");
        }
    }
}
