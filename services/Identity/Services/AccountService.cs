using Identity.DTOs;
using Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace Identity.Services;

public class AccountService : IAccountService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AccountService(
        UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<AccountInfoDTO?> GetAccountInfoAsync(
        string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            return null;
        }

        return new AccountInfoDTO(
            user.Id,
            user.UserName!,
            user.Email!
        );
    }
}