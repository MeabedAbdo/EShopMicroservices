namespace Eshop.Web.Models.Ordering
{
    public record OrderModel(
        Guid Id,
        Guid CustomerId,
        string OrderName,
        AddressModel ShippingAddress,
        AddressModel BillingAddress,
        PaymentModel Payment,
        OrderStatus Status,
        List<OrderItemModel> OrderItems
    );
    public record OrderItemModel(
         Guid OrderId,
         Guid ProductId,
         int Quantity,
         decimal Price
     );
    public record AddressModel(
       string FirstName,
       string LastName,
       string? EmailAddress,
       string AddressLine,
       string Country,
       string State,
       string ZipCode
   );
    public record PaymentModel(
        string? CardName,
        string CardNumber,
        string Expiration,
        string Cvv,
        int PaymentMethod
    );
    public enum OrderStatus
    {
        Draft = 1,
        Pending = 2,
        Completed = 3,
        Cancelled = 4
    }
    public record CreateOrderRequest(OrderModel Order);
    public record CreateOrderResponse(Guid Id);
    public record DeleteOrderResponse(bool IsSuccess);
    public record GetOrdersResult(PaginatedResult<OrderModel> Orders);
    public record GetOrdersByCustomerResult(IEnumerable<OrderModel> Orders);
    public record GetOrderByNameResult(IEnumerable<OrderModel> Orders);
    public record UpdateOrderRequest(OrderModel Order);
    public record UpdateOrderResponse(bool IsSuccess);

}
