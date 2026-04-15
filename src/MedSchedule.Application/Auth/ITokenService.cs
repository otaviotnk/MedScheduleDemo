namespace MedSchedule.Application.Auth
{
    public interface ITokenService
    {
        string GenerateToken(UserTokenInfo user);
        string GenerateRefreshToken();
    }
}
