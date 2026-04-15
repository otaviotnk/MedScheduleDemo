namespace MedSchedule.Application.Auth
{
    public interface ITokenService
    {
        string GenerateToken(UserTokenInfo user);
        //string GenerateToken(ApplicationUser user, IList<string> roles);
        string GenerateRefreshToken();
    }
}
