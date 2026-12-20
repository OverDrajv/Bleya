using Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Identity.DTOs;

namespace Identity.Services;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    
    public IdentityService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO dto)
    {
        ApplicationUser newUser = new ApplicationUser();
        newUser.UserName = dto.Username;
        newUser.Email = dto.Email;
        newUser.Id = Guid.NewGuid().ToString(); //ne moramo da hesiramo sami, createAsync radi to za nas
        
        var result = await _userManager.CreateAsync(newUser, dto.Password);
        if (!result.Succeeded) //znaci - password mora da ima >=8 karaktera, mala i velika slova, brojeve......
        {
            foreach (var e in result.Errors)
                Console.WriteLine($"{e.Code}: {e.Description}");
        }
        
        
        AuthResponseDTO response = new AuthResponseDTO();
        response.UserId = newUser.Id;
        response.Username = newUser.UserName!;
        //TODO - token
        return response;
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

        return new AuthResponseDTO{UserId = user.Id,Username =  user.UserName!};
}
}