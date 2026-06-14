using System.ComponentModel.DataAnnotations;

namespace AttendanceMgmt.Application.DTO.RequestDto;

public class LoginRequestDto
{
    [EmailAddress,MaxLength(40)]
    [Required]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$",ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;
    [MaxLength(20),MinLength(8),Required]
    public string Password { get; set; } = string.Empty;
}
