using MedSchedule.Application.Auth;
using MedSchedule.Application.Auth.Commands;
using MedSchedule.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Wolverine;
using Wolverine.Http;

namespace MedSchedule.Api.Auth
{
    public class AuthEndpoints
    {
        private const string Base = "/auth";
        private readonly static string[] _allowedRoles = [AppRoles.User, AppRoles.Doctor, AppRoles.Patient, AppRoles.Admin];

        //[Authorize(Roles = AdminRole)]
        [WolverinePost($"{Base}/register")]
        public static async Task<IResult> Register(RegisterRequest request, UserManager<ApplicationUser> userManager)
        {
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FullName = request.FullName
            };

            if (!_allowedRoles.Contains(request.Role))
                return Results.BadRequest("Role inválida");

            var result = await userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
                return Results.BadRequest(result.Errors);

            await userManager.AddToRoleAsync(user, AppRoles.User);

            return Results.Ok();
        }

        [WolverinePost($"{Base}/login")]
        public static async Task<IResult> Login(
            LoginRequest request,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ITokenService tokenService,
            IAuthRepository authRepository,
            IEnumerable<IProfileResolver> profileResolvers)
        {
            var user = await userManager.FindByEmailAsync(request.Email);

            if (user == null)
                return Results.Unauthorized();

            var result = await signInManager.CheckPasswordSignInAsync(user, request.Password, false);

            if (!result.Succeeded)
                return Results.Unauthorized();

            var roles = await userManager.GetRolesAsync(user);

            var resolver = profileResolvers.FirstOrDefault(r => roles.Contains(r.Role));
            var userId = resolver is not null ? await resolver.ResolveAsync(user.Id) : null;

            var jwt = tokenService.GenerateToken(new UserTokenInfo(user.Id, user.UserName!, [.. roles], userId));
            var refreshToken = tokenService.GenerateRefreshToken();

            await authRepository.AddRefreshTokenAsync(user.Id, refreshToken, DateTime.UtcNow.AddDays(7));

            return Results.Ok(new
            {
                token = jwt,
                refreshToken
            });
        }

        [WolverinePost($"{Base}/refresh")]
        public static async Task<IResult> Refresh(RefreshRequest request, IMessageBus bus)
        {
            var result = await bus.InvokeAsync<AuthResult>(
                new RefreshTokenCommand(request.RefreshToken));

            if (!result.Success)
                return Results.Unauthorized();

            return Results.Ok(result);
        }

        [WolverinePost($"{Base}/logout")]
        public static async Task<IResult> Logout(RefreshRequest request, IMessageBus bus)
        {
            await bus.InvokeAsync(new LogoutCommand(request.RefreshToken));

            return Results.Ok();
        }
    }
}
