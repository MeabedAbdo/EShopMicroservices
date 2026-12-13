
using Refit;

namespace Eshop.Web.Services
{
    public interface ICatalogService
    {
        [Get("/catalog-service/products?pageNumber={pageNumber}&pageSize={pageSize}")]
        Task<GetProductsResponse> GetProductsAsync(int? pageNumber = 1, int? pageSize = 10);

        [Get("/catalog-service/products/{id}")]
        public Task<GetProductByIdResponse> GetProductByIdAsync(Guid id);

        [Get("/catalog-service/products/category/{category}")]
        public Task<GetProductByCategoryResponse> GetProductsByCategoryAsync(string category);
    }
}
