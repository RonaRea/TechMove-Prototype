using System.ComponentModel.DataAnnotations;

namespace TechMove.Core.Dtos;

public record ClientDto(int Id, string Name, string ContactDetails, string Region);

public class CreateClientRequest
{
    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(250)]
    public string ContactDetails { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Region { get; set; } = string.Empty;
}
