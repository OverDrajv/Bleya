namespace Identity.Services;
using Identity.DTOs;
public interface IIdentityService
{
    Task<RegisterResult> RegisterAsync(RegisterDTO dto);
    Task<LoginResult> LoginAsync(LoginDTO dto);
}