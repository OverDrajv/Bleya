using Users.DTOs;

namespace Users.GrpcServices;

public interface IIdentityGrpcService
{
    Task<AccountInfoDTO?> GetAccountInfoAsync(
        string userId,
        CancellationToken cancellationToken);
}