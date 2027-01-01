using Bleya.Contracts.Identity;
using Grpc.Core;
using Identity.Services;
using Identity.DTOs;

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
    
    public override async Task<GetAccountInfoResponse> UpdateUsername(
        UpdateUsernameRequest request,
        ServerCallContext context)
    {
        var result = await _service.UpdateUsernameAsync(
            request.UserId,
            request.NewUsername);

        if (result.Status == UpdateUsernameStatus.Updated &&
            result.Response != null)
        {
            return new GetAccountInfoResponse
            {
                UserId = result.Response.UserId,
                Username = result.Response.Username,
                Email = result.Response.Email
            };
        }

        var statusCode = result.Status switch
        {
            UpdateUsernameStatus.NotFound => StatusCode.NotFound,
            UpdateUsernameStatus.Invalid => StatusCode.InvalidArgument,
            UpdateUsernameStatus.Conflict => StatusCode.AlreadyExists,
            UpdateUsernameStatus.ConcurrentUpdate => StatusCode.Aborted,
            _ => StatusCode.Internal
        };

        var message = result.Errors == null
            ? "Username update failed."
            : string.Join("; ", result.Errors);

        throw new RpcException(
            new Status(statusCode, message));
    }
}