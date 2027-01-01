namespace Users.Services;

public class UserProfileNotFoundException : Exception
{
    public UserProfileNotFoundException(string message)
        : base(message)
    {
    }
}