using Eshop.Web.Models.Basket;
using System.Net;

namespace Eshop.Web.Services
{
    public interface IBasketService
    {
        [Get("/basket-service/basket/{userName}")]
        Task<GetBasketResponse> GetBasket(string userName);
        [Post("/basket-service/basket")]
        Task<StoreBasketResponse> StoreBasket(StoreBasketRequest cart);
        [Delete("/basket-service/basket/{userName}")]
        Task<DeleteBasketResponse> DeleteBasket(string userName);
        [Post("/basket-service/basket/checkout")]
        Task<CheckOutBasketResponse> CheckoutBasket(CheckOutBasketRequest request);

        public async Task<ShoppingCartModel> LoadUserBasket(string userName)
        {
            ShoppingCartModel basket;
            try
            {
                var result = await GetBasket(userName);
                basket = result.Cart;
            }
            catch (ApiException apiException) when (apiException.StatusCode == HttpStatusCode.NotFound)
            {
                basket = new ShoppingCartModel
                {
                    UserName = userName,
                    Items = []
                };
            }
            return basket;
        }
    }
}
