using System.ComponentModel.DataAnnotations;
using Domain.Enums;
namespace Application.DTOs;

public class ChangeRoleDto
{
    [Required]
    public int UserId { get; set; }

    [Required]
    public Role NewRole { get; set; }
}