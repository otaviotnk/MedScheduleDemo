using MedSchedule.Application.Auth.Commands;

namespace MedSchedule.Application.Auth.Handlers
{
    public class RefreshTokenHandler
    {
        public async Task<AuthResult> Handle(
            RefreshTokenCommand command,
            IAuthRepository authRepository,
            ITokenService tokenService)
        {
            var storedToken = await authRepository.FindRefreshTokenAsync(command.RefreshToken);

            if (storedToken is null || storedToken.Revoked || storedToken.Expiration < DateTime.UtcNow)
                return new AuthResult(false, Errors: ["Token inválido"]);

            var user = await authRepository.FindUserByIdAsync(storedToken.UserId);

            if (user is null)
                return new AuthResult(false, Errors: ["Usuário não encontrado"]);

            // Rotação: revoga o token antigo e emite um novo
            await authRepository.RevokeRefreshTokenAsync(command.RefreshToken);

            var newRefreshToken = tokenService.GenerateRefreshToken();
            await authRepository.AddRefreshTokenAsync(user.Id, newRefreshToken, DateTime.UtcNow.AddDays(7));

            var jwt = tokenService.GenerateToken(user);

            return new AuthResult(true, jwt, newRefreshToken);
        }
    }
}
