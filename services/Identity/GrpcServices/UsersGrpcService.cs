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
        string userId, string displayName,  string firstName, string lastName)
    {
        var request = new CreateUserProfileRequest
        {
            UserId = userId,
            DisplayName = displayName,
            FirstName = firstName,
            LastName = lastName
        };

        await _client.CreateUserProfileAsync(
            request,
            deadline: DateTime.UtcNow.AddSeconds(30)); //TODO trajanje zahteva?
    }
}