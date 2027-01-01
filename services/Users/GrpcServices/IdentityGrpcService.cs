using Bleya.Contracts.Identity;
using Grpc.Core;
using Users.DTOs;

namespace Users.GrpcServices;

public class IdentityGrpcService : IIdentityGrpcService
{
    private readonly IdentityGrpc.IdentityGrpcClient _client;

    public IdentityGrpcService(
        IdentityGrpc.IdentityGrpcClient client)
    {
        _client = client;
    }

    public async Task<AccountInfoDTO?> GetAccountInfoAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        var request = new GetAccountInfoRequest
        {
            UserId = userId
        };

        try
        {
            var response = await _client.GetAccountInfoAsync(
                request,
                deadline: DateTime.UtcNow.AddSeconds(30),
                cancellationToken: cancellationToken);

            return new AccountInfoDTO(
                response.UserId,
                response.Username,
                response.Email);
        }
        catch (RpcException ex) when (
            ex.StatusCode == StatusCode.NotFound)
        {
            return null;
        }
        catch (RpcException ex) when (
            ex.StatusCode == StatusCode.Unavailable ||
            ex.StatusCode == StatusCode.DeadlineExceeded)
        {
            throw new IdentityUnavailableException(
                "Identity service unavailable.", ex);
        }
    }
}