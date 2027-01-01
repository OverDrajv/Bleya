using Bleya.Contracts.Users;
using Grpc.Core;
using Users.Services;
using Users.GrpcServices;
using Users.DTOs;

namespace Users.Grpc;

public class UsersGrpcService : UsersGrpc.UsersGrpcBase
{
    private readonly IUserProfileService _service;
    private readonly IUserPreferencesService _preferencesService;

    public UsersGrpcService(IUserProfileService service, 
        IUserPreferencesService preferencesService)
    {
        _service = service;
        _preferencesService = preferencesService;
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
    
    private static UserPreferencesResponse ToPreferencesResponse(
        string userId,
        UserPreferencesDTO? preferences)
    {
        var response = new UserPreferencesResponse
        {
            UserId = userId
        };

        if (preferences == null)
            return response;

        var data = new UserPreferencesData();

        if (preferences.StartingAddress != null)
            data.StartingAddress = preferences.StartingAddress;

        if (preferences.StartingLatitude.HasValue)
            data.StartingLatitude = preferences.StartingLatitude.Value;

        if (preferences.StartingLongitude.HasValue)
            data.StartingLongitude = preferences.StartingLongitude.Value;

        if (preferences.MaxBudgetRsd.HasValue)
            data.MaxBudgetRsd = preferences.MaxBudgetRsd.Value;

        if (preferences.TransportationMethod.HasValue)
            data.TransportationMethod =
                (TransportationMode)(int)preferences.TransportationMethod.Value;

        response.Preferences = data;

        return response;
    }
    
    public override async Task<UserPreferencesResponse> GetUserPreferences(
        GetUserPreferencesRequest request,
        ServerCallContext context)
    {
        try
        {
            var preferences = await _preferencesService.GetAsync(
                request.UserId,
                context.CancellationToken);

            return ToPreferencesResponse(
                request.UserId, preferences);
        }
        catch (ProfileValidationException ex)
        {
            throw new RpcException(
                new Status(StatusCode.InvalidArgument, ex.Message));
        }
        catch (UserProfileNotFoundException ex)
        {
            throw new RpcException(
                new Status(StatusCode.NotFound, ex.Message));
        }
    }
    
    public override async Task<UserPreferencesResponse> UpdateUserPreferences(
        UpdateUserPreferencesRequest request,
        ServerCallContext context)
    {
        if (request.Preferences == null)
        {
            throw new RpcException(
                new Status(
                    StatusCode.InvalidArgument,
                    "Preferences must be provided."));
        }

        var data = request.Preferences;

        var dto = new UserPreferencesDTO(
            data.HasStartingAddress
                ? data.StartingAddress : null,

            data.HasStartingLatitude
                ? data.StartingLatitude : null,

            data.HasStartingLongitude
                ? data.StartingLongitude : null,

            data.HasMaxBudgetRsd
                ? data.MaxBudgetRsd : null,

            data.HasTransportationMethod
                ? (Users.Enums.TransportationMethod)(int)data.TransportationMethod
                : null
        );

        try
        {
            var preferences = await _preferencesService.UpdateAsync(
                request.UserId,
                dto,
                context.CancellationToken);

            return ToPreferencesResponse(
                request.UserId, preferences);
        }
        catch (ProfileValidationException ex)
        {
            throw new RpcException(
                new Status(StatusCode.InvalidArgument, ex.Message));
        }
        catch (UserProfileNotFoundException ex)
        {
            throw new RpcException(
                new Status(StatusCode.NotFound, ex.Message));
        }
        catch (PreferencesConflictException ex)
        {
            throw new RpcException(
                new Status(StatusCode.Aborted, ex.Message));
        }
    }
}