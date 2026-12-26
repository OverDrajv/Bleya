using Bleya.Contracts.Users;
using Grpc.Core;
using Users.Services;

namespace Users.Grpc;

public class UsersGrpcService : UsersGrpc.UsersGrpcBase
{
    private readonly IUserProfileService _service;

    public UsersGrpcService(IUserProfileService service)
    {
        _service = service;
    }

    public override async Task<CreateUserProfileResponse> CreateUserProfile(
        CreateUserProfileRequest request,
        ServerCallContext context)
    {
        try
        {
            var userId = await _service.CreateAsync(
                request.UserId,
                request.DisplayName,
                request.FirstName,
                request.LastName,
                context.CancellationToken);

            return new CreateUserProfileResponse
            {
                UserId = userId
            };
        }
        catch (ProfileValidationException ex)
        {
            throw new RpcException(
                new Status(StatusCode.InvalidArgument, ex.Message));
        }
    }
}