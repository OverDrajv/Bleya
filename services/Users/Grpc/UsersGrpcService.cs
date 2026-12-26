using Bleya.Contracts.Users;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Users.Data;
using Users.Entities;

namespace Users.Grpc;

public class UsersGrpcService : UsersGrpc.UsersGrpcBase
{
    private readonly AppDbContext _context;

    public UsersGrpcService(AppDbContext context)
    {
        _context = context;
    }

    public override async Task<CreateUserProfileResponse> CreateUserProfile(
        CreateUserProfileRequest request,
        ServerCallContext context)
    {
        if (string.IsNullOrWhiteSpace(request.UserId) ||
            string.IsNullOrWhiteSpace(request.DisplayName) ||
            request.DisplayName.Length > 100 ||
            string.IsNullOrWhiteSpace(request.FirstName) ||
            request.FirstName.Length > 100 ||
            string.IsNullOrWhiteSpace(request.LastName) ||
            request.LastName.Length > 100)
        {
            throw new RpcException(
                new Status(StatusCode.InvalidArgument, "Invalid profile data"));
        }

        var existingUser = await _context.UserProfiles
            .FindAsync(new object[] { request.UserId },
                context.CancellationToken);

        if (existingUser != null)
        {
            return new CreateUserProfileResponse
            {
                UserId = existingUser.Id
            };
        }

        var userProfile = new UserProfile
        {
            Id = request.UserId,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            DisplayName = request.DisplayName,
            CreatedAt = DateTime.UtcNow
        };

        _context.UserProfiles.Add(userProfile);

        try
        {
            await _context.SaveChangesAsync(context.CancellationToken);
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is PostgresException pg &&
            pg.SqlState == PostgresErrorCodes.UniqueViolation &&
            pg.ConstraintName == "PK_UserProfiles")
        {
            // Another concurrent request already created the profile.
        }

        return new CreateUserProfileResponse
        {
            UserId = userProfile.Id
        };
    }
}