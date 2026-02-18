using System.ComponentModel.DataAnnotations;
using Domain.Enums;
namespace Application.DTOs;

public class UserDto
{
    public int  Id { get; set; }
    [Required] public string UserName { get; set; } = null!;
    [EmailAddress] public string Email { get; set; } = null!;
}