using Identity.Entities;

namespace Identity.Repositories;

public class UserRepository  //: IUserRepository - privremeno, posle ce nasledjivati
{
    private readonly List<ApplicationUser> _users = new();

    public List<ApplicationUser> GetAll()
    {
        return _users;
    }

    public ApplicationUser? GetByUsername(string username)
    {
        return _users.FirstOrDefault(
            u => u.UserName == username
        );
    }

    public void Add(ApplicationUser user)
    {
        _users.Add(user);
    }
}