
using CongoCart.Services.OrderAPI.Models.Dto;

namespace CongoCart.Services.ShoppingCartAPI.Service.IService
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetProducts();
    }
}
