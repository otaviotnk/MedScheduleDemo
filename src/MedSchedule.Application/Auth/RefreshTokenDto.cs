namespace MedSchedule.Application.Auth
{
    public record RefreshTokenDto(
        Guid Id,
        string Token,
        string UserId,
        DateTime Expiration,
        bool Revoked);
}
