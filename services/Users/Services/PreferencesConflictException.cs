namespace Users.Services;

public class PreferencesConflictException : Exception
{
    public PreferencesConflictException(string message)
        : base(message)
    {
    }
}