using System.ComponentModel.DataAnnotations;

namespace AttendanceMgmt.Application.DTO.RequestDto;

public class UserRequestDto
{
    [Required, MaxLength(20)]
    public string Name { get; set; } = string.Empty;
    [Required, MaxLength(20), MinLength(8)]
    public string Password { get; set; } = string.Empty;
    [Required , MaxLength(40) , EmailAddress]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;
    [Required, MaxLength(10)]
    [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Invalid mobile number")]
    public string PhoneNumber { get; set; } = string.Empty;
}
