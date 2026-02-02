using TaskManagement.Domain.Common;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Domain.Entities;

/// <summary>
/// User Entity representing a system user
/// </summary>
public class User : EntityBase
{
    public string Name { get; private set; }
    public Email Email { get; private set; }
    public string Role { get; private set; }
    public bool IsActive { get; private set; }

    // Private constructor for EF Core
    private User() 
    {
        Name = string.Empty;
        Email = null!;
        Role = string.Empty;
    }

    private User(string name, Email email, string role)
    {
        Name = name;
        Email = email;
        Role = role;
        IsActive = true;
    }

    public static User Create(string name, string email, string role)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("User name cannot be empty", nameof(name));

        if (string.IsNullOrWhiteSpace(role))
            throw new ArgumentException("User role cannot be empty", nameof(role));

        var emailVO = Email.Create(email);
        return new User(name, emailVO, role);
    }

    public void UpdateProfile(string name, string role)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("User name cannot be empty", nameof(name));

        Name = name;
        Role = role;
        SetUpdatedAt();
    }

    public void Deactivate()
    {
        IsActive = false;
        SetUpdatedAt();
    }

    public void Activate()
    {
        IsActive = true;
        SetUpdatedAt();
    }
}
