namespace Identity.DTOs;

public class AuthResponseDTO
{
    public string UserId { get; set; }
    public string Username { get; set; }
    public string? AccessToken { get; set; }
    public DateTime? ExpiresAt { get; set; }
}