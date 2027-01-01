namespace Users.Services;

public class ProfileValidationException : Exception
{
    public ProfileValidationException(string message)
        : base(message)
    {
    }
}