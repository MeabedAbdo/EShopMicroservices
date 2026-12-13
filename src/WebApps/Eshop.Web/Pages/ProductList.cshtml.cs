using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Eshop.Web.Models.Basket;
namespace Eshop.Web.Pages
{
    public class ProductListModel(IBasketService _basketService,
        ICatalogService _catalogService,
        ILogger<ProductListModel> _logger) : PageModel
    {
        public IEnumerable<ProductModel> ProductList { get; set; } = [];
        public List<string> CategoryList { get; set; } = [];
        [BindProperty(SupportsGet = true)]
        public string SelectedCategory { get; set; } = default!;
        public async Task<ActionResult> OnGetAsync(string categoryName)
        {
            var response = await _catalogService.GetProductsAsync();
            var products = response.Products;
            CategoryList = products.SelectMany(p => p.Category).Distinct().ToList();
            if (!string.IsNullOrEmpty(categoryName))
            {
                ProductList = products.Where(p => p.Category.Contains(categoryName));
                SelectedCategory = categoryName;
            }
            ProductList = products;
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
