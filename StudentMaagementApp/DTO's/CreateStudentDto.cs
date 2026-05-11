using System.ComponentModel.DataAnnotations;

namespace StudentMaagementApp.DTO_s;

public class CreateStudentDto
{
    [Required, MaxLength(100)]
    public string FirstName { get; set; }
    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; }
}
