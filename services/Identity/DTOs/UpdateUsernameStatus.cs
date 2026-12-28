namespace Identity.DTOs;

public enum UpdateUsernameStatus
{
    Updated,
    NotFound,
    Invalid,
    Conflict,
    ConcurrentUpdate
}