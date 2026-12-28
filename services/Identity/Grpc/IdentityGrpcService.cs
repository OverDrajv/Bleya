using Bleya.Contracts.Identity;
using Grpc.Core;
using Identity.Services;

namespace Identity.Grpc;

public class IdentityGrpcService : IdentityGrpc.IdentityGrpcBase
{
    private readonly IAccountService _service;

    public IdentityGrpcService(IAccountService service)
    {
        _service = service;
    }

    public override async Task<GetAccountInfoResponse> GetAccountInfo(
        GetAccountInfoRequest request,
        ServerCallContext context)
    {
        if (string.IsNullOrWhiteSpace(request.UserId))
        {
            throw new RpcException(
                new Status(
                    StatusCode.InvalidArgument,
                    "User ID is required."));
        }

        var account = await _service.GetAccountInfoAsync(
            request.UserId);

        if (account == null)
        {
            throw new RpcException(
                new Status(
                    StatusCode.NotFound,
                    "User not found."));
        }

        return new GetAccountInfoResponse
        {
            UserId = account.UserId,
            Username = account.Username,
            Email = account.Email
        };
    }
}