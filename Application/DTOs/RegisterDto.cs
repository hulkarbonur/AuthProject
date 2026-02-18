using System.ComponentModel.DataAnnotations;
using Domain.Enums;
namespace Application.DTOs;

public class RegisterDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    [Required]
    public string UserName { get; set; }
    public string? Name { get; set; }
    [Range(1, 120)]
    public int Age { get; set; }
    [Required]
    public Role Role { get; set; }
    [Required]
    public Gender Gender { get; set; }
    [Required]
    public string Password { get; set; }
}