using Domain.Enums;
namespace Domain.Entities;

public class User
{
    public int Id { get; set; }

    public string Email { get; set; }
    public string UserName { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public Role Role { get; set; }
    public Gender Gender { get; set; }

    public string PasswordHash { get; set; }

}