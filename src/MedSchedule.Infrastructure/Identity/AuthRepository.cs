using MedSchedule.Application.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MedSchedule.Infrastructure.Identity
{
    public sealed class AuthRepository(IdentityDbContext identityDbContext, UserManager<ApplicationUser> userManager) : IAuthRepository
    {
        public async Task<RefreshTokenDto?> FindRefreshTokenAsync(string token, CancellationToken ct = default)
        {
            var rt = await identityDbContext.RefreshTokens
                .FirstOrDefaultAsync(x => x.Token == token, ct);

            if (rt is null) return null;

            return new RefreshTokenDto(rt.Id, rt.Token, rt.UserId, rt.Expiration, rt.Revoked);
        }

        public async Task RevokeRefreshTokenAsync(string token, CancellationToken ct = default)
        {
            var rt = await identityDbContext.RefreshTokens
                .FirstOrDefaultAsync(x => x.Token == token, ct);

            if (rt is null) return;

            rt.Revoked = true;
            await identityDbContext.SaveChangesAsync(ct);
        }

        public async Task AddRefreshTokenAsync(string userId, string token, DateTime expiration, CancellationToken ct = default)
        {
            identityDbContext.RefreshTokens.Add(new RefreshToken
            {
                Token = token,
                UserId = userId,
                Expiration = expiration
            });

            await identityDbContext.SaveChangesAsync(ct);
        }

        public async Task<UserTokenInfo?> FindUserByIdAsync(string userId, CancellationToken ct = default)
        {
            var user = await userManager.FindByIdAsync(userId);

            if (user is null) return null;

            var roles = await userManager.GetRolesAsync(user);

            return new UserTokenInfo(user.Id, user.UserName!, roles);
        }
    }
}
