using System.Security.Claims;
using System.Text;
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

    public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Username) ||
            dto.Username.Length > 100)
        {
            return null;
        }
        
        ApplicationUser newUser = new ApplicationUser();
        newUser.UserName = dto.Username;
        newUser.Email = dto.Email;
        newUser.Id = Guid.NewGuid().ToString(); //ne moramo da hesiramo sami, createAsync radi to za nas
        
        var result = await _userManager.CreateAsync(newUser, dto.Password);
        if (!result.Succeeded) //znaci - password mora da ima >=8 karaktera, mala i velika slova, brojeve......
        {
            foreach (var e in result.Errors)
                Console.WriteLine($"{e.Code}: {e.Description}");

            return null;
        }
        
        await _usersGrpcService.CreateUserProfileAsync(
            newUser.Id,
            newUser.UserName!
        );
        
        return BuildAuthResponse(newUser);
    }

    public async Task<AuthResponseDTO> LoginAsync(LoginDTO dto)
    {
        //var user = _userRepository.GetByUsername(dto.Username);
        var user = await _userManager.FindByNameAsync(dto.Username);
        if (user == null)
        {
            Console.WriteLine("Ne mozemo da nadjemo usera.");
            return null;
        }
        
        var result = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!result)
        {
            Console.WriteLine("Neispravna lozinka.");
            return null;
        }
        
        return BuildAuthResponse(user);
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