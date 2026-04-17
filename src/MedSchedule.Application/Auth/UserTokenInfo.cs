namespace MedSchedule.Application.Auth
{
    public record UserTokenInfo(string Id, string UserName, IList<string> Roles, Guid? UserId = null);
}
