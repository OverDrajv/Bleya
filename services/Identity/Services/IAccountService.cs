using Identity.DTOs;

namespace Identity.Services;

public interface IAccountService
{
    Task<AccountInfoDTO?> GetAccountInfoAsync(string userId);
    Task<UpdateUsernameResult> UpdateUsernameAsync(
        string userId,
        string newUsername);
}