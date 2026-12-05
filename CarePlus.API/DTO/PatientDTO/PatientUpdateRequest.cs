using System.ComponentModel.DataAnnotations;

namespace CarePlus.API.DTO.PatientDTO;

public class PatientUpdateRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(254)]
    public string Email { get; init; } = string.Empty;

    [StringLength(30)]
    public string? Phone { get; init; }

    [StringLength(200)]
    public string? Address { get; init; }
}
