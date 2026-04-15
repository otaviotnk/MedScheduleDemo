namespace MedSchedule.Infrastructure.Identity
{
    public static class AppRoles
    {
        public const string Admin = "Admin";
        public const string User = "User";
        public const string Doctor = "Doctor";
        public const string Patient = "Patient";

        public static readonly IReadOnlyList<string> All = [Admin, User, Doctor, Patient];
    }
}
