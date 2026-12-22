using Bleya.Contracts.Users;

namespace Identity.GrpcServices;

public class UsersGrpcService : IUsersGrpcService
{
    private readonly UsersGrpc.UsersGrpcClient _client;

    public UsersGrpcService(UsersGrpc.UsersGrpcClient client)
    {
        _client = client;
    }

    public async Task CreateUserProfileAsync(
        string userId, string displayName)
    {
        var request = new CreateUserProfileRequest
        {
            UserId = userId,
            DisplayName = displayName
        };

        await _client.CreateUserProfileAsync(
            request,
            deadline: DateTime.UtcNow.AddSeconds(30)); //TODO trajanje zahteva?
    }
}