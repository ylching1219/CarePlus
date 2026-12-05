using System.ComponentModel.DataAnnotations;

namespace CarePlus.API.DTO.StaffDTO
{
    public record StaffUpdateRequest
    {
        [Required(ErrorMessage = "Staff Id is required.")]
        public string StaffId { get; init; } = string.Empty;

        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters.")]
        public string? Name { get; init; }

        public string? Phone { get; init; }

        public string? Status { get; init; }

        public string? Role { get; init; }

        [StringLength(50)]
        public string? LicenseNumber { get; init; }

        [StringLength(100)]
        public string? Specialization { get; init; }

        [StringLength(150)]
        public string? Qualification { get; init; }

        [StringLength(150)]
        public string? Certification { get; init; }

        [Range(0, 80, ErrorMessage = "Years of experience must be between 0 and 80.")]
        public int? YearsOfExperience { get; init; }
    }
}
