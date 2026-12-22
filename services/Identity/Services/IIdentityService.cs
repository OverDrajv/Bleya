namespace Identity.Services;
using Identity.DTOs;
public interface IIdentityService
{
    Task<AuthResponseDTO?> RegisterAsync(RegisterDTO dto);
    Task<AuthResponseDTO> LoginAsync(LoginDTO dto);
}