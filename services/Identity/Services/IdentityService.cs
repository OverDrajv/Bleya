using System.Security.Claims;
using System.Text;
using Grpc.Core;
using Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Identity.DTOs;
using Identity.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Identity.GrpcServices;


namespace Identity.Services;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUsersGrpcService _usersGrpcService;
    private readonly JwtOptions _jwt;

    public IdentityService(UserManager<ApplicationUser> userManager, IOptions<JwtOptions> jwt,
        IUsersGrpcService usersGrpcService)
    {
        _userManager = userManager;
        _jwt = jwt.Value;
        _usersGrpcService = usersGrpcService;
    }

    public async Task<RegisterResult> RegisterAsync(RegisterDTO dto)
    {
        ApplicationUser newUser = new ApplicationUser();
        newUser.UserName = dto.Username;
        newUser.Email = dto.Email;
        newUser.Id = Guid.NewGuid().ToString(); //ne moramo da hesiramo sami, createAsync radi to za nas
        
        var result = await _userManager.CreateAsync(newUser, dto.Password);
        if (!result.Succeeded) //znaci - password mora da ima >=8 karaktera, mala i velika slova, brojeve......
        {
            var errors = result.Errors
                .Select(e => e.Description)
                .ToList();
            
            bool hasConflict = result.Errors.Any(e =>
                e.Code == "DuplicateUserName" ||
                e.Code == "DuplicateEmail");

            return new RegisterResult(
                hasConflict ? RegisterStatus.Conflict : RegisterStatus.Invalid, 
                Errors: errors);
        }

        try
        {
            await _usersGrpcService.CreateUserProfileAsync(
                newUser.Id,
                newUser.UserName!,
                dto.FirstName.Trim(),
                dto.LastName.Trim()
            );

            AuthResponseDTO responseDto = BuildAuthResponse(newUser);
            return new RegisterResult(RegisterStatus.Created, responseDto);
        }
        catch (RpcException ex)
        {
            Console.WriteLine($"gRPC error:  {ex.StatusCode}");
            if (ex.StatusCode == Grpc.Core.StatusCode.Unavailable ||
                ex.StatusCode == Grpc.Core.StatusCode.DeadlineExceeded)
            {
                //return StatusCode(503, "Users service unavailable.");
                return new RegisterResult(RegisterStatus.Unavailable, Errors: new[] { "user_service_unavailable"});
            }

            //return StatusCode(502, "User profile creation failed.");
            return new RegisterResult(RegisterStatus.Unavailable, Errors: new[] { "profile_creation_failed" });
        }
    }

    public async Task<LoginResult> LoginAsync(LoginDTO dto)
    {
        var user = await _userManager.FindByNameAsync(dto.Username);
        var email = await _userManager.FindByEmailAsync(dto.Username);
        if (user == null && email == null)
        {
            return new LoginResult(
                LoginStatus.InvalidCredentials,
                Errors: new[] { "Invalid username or password." }
            );
        }

        if (user == null)
        {
            user = email;
        }

        var result = await _userManager.CheckPasswordAsync(user!, dto.Password);
        if (!result)
        {
            return new LoginResult(
                LoginStatus.InvalidCredentials,
                Errors: new[] { "Invalid username or password." }
            );
        }
        AuthResponseDTO responseDto = BuildAuthResponse(user);
        return new LoginResult(LoginStatus.Success, responseDto);
    }
    private (string Token, DateTime ExpiresAt) CreateAccessToken(ApplicationUser user)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwt.ExpiresMinutes);

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _jwt.Issuer,
            Audience = _jwt.Audience,
            Expires = expiresAt,
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName!)
            ]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key)),
                SecurityAlgorithms.HmacSha256)
        };

        return (new JsonWebTokenHandler().CreateToken(descriptor), expiresAt);
    }
    private AuthResponseDTO BuildAuthResponse(ApplicationUser user)
    {
        var (token, expiresAt) = CreateAccessToken(user);
        return new AuthResponseDTO
        {
            UserId = user.Id,
            Username = user.UserName!,
            AccessToken = token,
            ExpiresAt = expiresAt
        };
    }
}