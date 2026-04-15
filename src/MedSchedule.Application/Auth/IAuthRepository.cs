namespace MedSchedule.Application.Auth
{
    public interface IAuthRepository
    {
        Task<RefreshTokenDto?> FindRefreshTokenAsync(string token, CancellationToken ct = default);
        Task RevokeRefreshTokenAsync(string token, CancellationToken ct = default);
        Task AddRefreshTokenAsync(string userId, string token, DateTime expiration, CancellationToken ct = default);
        Task<UserTokenInfo?> FindUserByIdAsync(string userId, CancellationToken ct = default);
    }
}
