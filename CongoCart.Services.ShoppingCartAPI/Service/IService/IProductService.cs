using CongoCart.Services.ShoppingCartAPI.Models.Dto;

namespace CongoCart.Services.ShoppingCartAPI.Service.IService
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetProducts();
    }
}
