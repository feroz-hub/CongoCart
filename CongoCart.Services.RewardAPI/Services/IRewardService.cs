using CongoCart.Services.RewardAPI.Message;

namespace CongoCart.Services.RewardAPI.Services
{
    public interface IRewardService
    {
        Task UpdateRewards(RewardsMessage rewardsMessage);
    }
}
