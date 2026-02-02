using CongoCart.Services.ShoppingCartAPI.Models.Dto;

namespace CongoCart.Services.ShoppingCartAPI.Service.IService
{
    public interface ICouponService
    {
        Task<CouponDto> GetCoupon(string couponCode);
    }
}
