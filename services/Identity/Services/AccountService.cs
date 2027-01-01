using Identity.DTOs;
using Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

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
    
    public async Task<UpdateUsernameResult> UpdateUsernameAsync(
        string userId,
        string newUsername)
    {
        if (string.IsNullOrWhiteSpace(userId) ||
            string.IsNullOrWhiteSpace(newUsername) ||
            newUsername.Length > 100)
        {
            return new UpdateUsernameResult(
                UpdateUsernameStatus.Invalid,
                Errors: new[] { "Invalid user ID or username." });
        }

        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            return new UpdateUsernameResult(
                UpdateUsernameStatus.NotFound,
                Errors: new[] { "User not found." });
        }

        IdentityResult result;

        try
        {
            result = await _userManager.SetUserNameAsync(
                user, newUsername.Trim());
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is PostgresException pg &&
            pg.SqlState == PostgresErrorCodes.UniqueViolation &&
            pg.ConstraintName == "UserNameIndex")
        {
            return new UpdateUsernameResult(
                UpdateUsernameStatus.Conflict,
                Errors: new[] { "Username already exists." });
        }

        if (!result.Succeeded)
        {
            var errors = result.Errors
                .Select(e => e.Description)
                .ToList();

            var status = UpdateUsernameStatus.Invalid;

            if (result.Errors.Any(
                    e => e.Code == "DuplicateUserName"))
            {
                status = UpdateUsernameStatus.Conflict;
            }
            else if (result.Errors.Any(
                         e => e.Code == "ConcurrencyFailure"))
            {
                status = UpdateUsernameStatus.ConcurrentUpdate;
            }

            return new UpdateUsernameResult(
                status, Errors: errors);
        }

        var account = new AccountInfoDTO(
            user.Id,
            user.UserName!,
            user.Email!);

        return new UpdateUsernameResult(
            UpdateUsernameStatus.Updated,
            account);
    }
}