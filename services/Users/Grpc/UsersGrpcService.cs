using Bleya.Contracts.Users;
using Grpc.Core;
using Users.Services;
using Users.GrpcServices;
using Users.DTOs;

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
    
    
    public override async Task<UserProfileResponse> GetUserProfile(
        GetUserProfileRequest request,
        ServerCallContext context)
    {
        try
        {
            var profile = await _service.GetByIdAsync(
                request.UserId,
                context.CancellationToken);

            if (profile == null)
            {
                throw new RpcException(
                    new Status(
                        StatusCode.NotFound,
                        "User profile not found."));
            }

            return ToResponse(profile);
        }
        catch (ProfileValidationException ex)
        {
            throw new RpcException(
                new Status(
                    StatusCode.InvalidArgument,
                    ex.Message));
        }
        catch (IdentityUnavailableException ex)
        {
            throw new RpcException(
                new Status(
                    StatusCode.Unavailable,
                    ex.Message));
        }
    }
    
    private static UserProfileResponse ToResponse(
        UserProfileDTO profile)
    {
        var response = new UserProfileResponse
        {
            UserId = profile.UserId,
            Username = profile.Username,
            Email = profile.Email,
            DisplayName = profile.DisplayName
        };

        if (profile.FirstName != null)
            response.FirstName = profile.FirstName;

        if (profile.LastName != null)
            response.LastName = profile.LastName;

        if (profile.AvatarUrl != null)
            response.AvatarUrl = profile.AvatarUrl;

        return response;
    }
    
    public override async Task<UserProfileResponse> UpdateUserProfile(
        UpdateUserProfileRequest request,
        ServerCallContext context)
    {
        try
        {
            var profile = await _service.UpdateAsync(
                request.UserId,
                request.HasFirstName ? request.FirstName : null,
                request.HasLastName ? request.LastName : null,
                context.CancellationToken);

            if (profile == null)
            {
                throw new RpcException(
                    new Status(
                        StatusCode.NotFound,
                        "User profile not found."));
            }

            return ToResponse(profile);
        }
        catch (ProfileValidationException ex)
        {
            throw new RpcException(
                new Status(
                    StatusCode.InvalidArgument,
                    ex.Message));
        }
        catch (IdentityUnavailableException ex)
        {
            throw new RpcException(
                new Status(
                    StatusCode.Unavailable,
                    ex.Message));
        }
    }
}