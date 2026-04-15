using MedSchedule.Application.Auth.Commands;

namespace MedSchedule.Application.Auth.Handlers
{
    public class LogoutHandler
    {
        public static async Task Handle(LogoutCommand command, IAuthRepository identityRepository)
        {
            var storedToken = await identityRepository.FindRefreshTokenAsync(command.RefreshToken);

            if (storedToken is null)
                return;

            await identityRepository.RevokeRefreshTokenAsync(command.RefreshToken);
        }
    }
}
