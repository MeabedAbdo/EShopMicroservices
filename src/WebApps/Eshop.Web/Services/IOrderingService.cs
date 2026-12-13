using Eshop.Web.Models.Ordering;

namespace Eshop.Web.Services
{
    public interface IOrderingService
    {
        [Get("/ordering-service/orders/{orderName}")]
        Task<GetOrderByNameResult> GetOrdersByName(string orderName);
        [Get("/ordering-service/orders/customer/{customerId}")]
        Task<GetOrdersByCustomerResult> GetOrdersByCustomer(Guid customerId);
        [Get("/ordering-service/orders")]
        Task<GetOrdersResult> GetOrders(string pageIndex, string pageSize);
        [Post("/ordering-service/orders")]
        Task<CreateOrderResponse> CreateOrder(CreateOrderRequest Order);
        [Put("/ordering-service/orders")]
        Task<UpdateOrderResponse> UpdateOrder(UpdateOrderRequest Order);
        [Delete("/ordering-service/orders/{id}")]
        Task<DeleteOrderResponse> DeleteOrder(Guid Id);
    }
}
