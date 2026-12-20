using Identity.Entities;
using Identity.Repositories;
using Microsoft.AspNetCore.Identity;
using Identity.DTOs;

namespace Identity.Services;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly UserRepository _userRepository; //posle ce biti Interface tj IUserRepository
    
    public IdentityService(UserManager<ApplicationUser> userManager,  UserRepository userRepository)
    {
        _userManager = userManager;
        _userRepository =  userRepository;
    }

    public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO dto)
    {
        ApplicationUser newUser = new ApplicationUser();
        newUser.UserName = dto.Username;
        newUser.Email = dto.Email;
        newUser.Id = Guid.NewGuid().ToString();
        newUser.PasswordHash = _userManager.PasswordHasher.HashPassword(newUser, dto.Password);
        
        _userRepository.Add(newUser);
        AuthResponseDTO response = new AuthResponseDTO();
        response.UserId = newUser.Id;
        response.Username = newUser.UserName;
        //TODO - token
        return response;
    }

    public async Task<AuthResponseDTO> LoginAsync(LoginDTO dto)
    {
        var user = _userRepository.GetByUsername(dto.Username);
        if (user == null)
        {
            return null;
        }

        var result = _userManager.PasswordHasher.VerifyHashedPassword(user, user.PasswordHash!, dto.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            return null;
        }
        AuthResponseDTO response = new AuthResponseDTO();
        response.UserId = user.Id;
        response.Username = user.UserName!;
        return response;
    }
}