namespace Identity.GrpcServices;

public interface IUsersGrpcService
{
    Task CreateUserProfileAsync(string userId, string displayName, string firstName, string lastName);
}