namespace MedSchedule.Infrastructure.Identity
{
    public sealed class RefreshToken
    {
        public Guid Id { get; set; }
        public string Token { get; set; } = default!;
        public string UserId { get; set; } = default!;
        public DateTime Expiration { get; set; }
        public bool Revoked { get; set; }
    }
}
