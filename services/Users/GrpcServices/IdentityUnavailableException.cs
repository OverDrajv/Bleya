namespace Users.GrpcServices;

public class IdentityUnavailableException : Exception
{
    public IdentityUnavailableException(
        string message, Exception innerException)
        : base(message, innerException)
    {
    }
}