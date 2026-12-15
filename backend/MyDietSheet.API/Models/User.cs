using System.ComponentModel.DataAnnotations;

namespace MyDietSheet.API.Models;

public class User
{
    public int Id { get; set; }
    public required string Username { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public Guid Uuid { get; set; } = Guid.NewGuid();
    public DateTime Created_at { get; set; }
    public DateTime? Updated_at { get; set; }

    public ICollection<Meal> Meals { get; set; } = [];
}
