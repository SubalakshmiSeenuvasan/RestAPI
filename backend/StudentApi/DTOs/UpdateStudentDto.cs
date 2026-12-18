using System.ComponentModel.DataAnnotations;

namespace StudentApi.DTOs;

public class UpdateStudentDto
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Email format is invalid.")]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Course is required.")]
    [StringLength(100)]
    public string Course { get; set; } = string.Empty;

    [Range(16, 100, ErrorMessage = "Age must be between 16 and 100.")]
    public int Age { get; set; }
}
