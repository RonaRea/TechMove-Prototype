using System.ComponentModel.DataAnnotations;

namespace TechMove.Core.Dtos;

public class TokenRequest
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public record TokenResponse(string AccessToken, DateTime ExpiresAtUtc);