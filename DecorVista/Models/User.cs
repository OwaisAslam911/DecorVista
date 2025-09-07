using System;
using System.Collections.Generic;

namespace DecorVista.Models;

public partial class User
{
    public int UserId { get; set; }

    public string? Username { get; set; }

    public string? Email { get; set; }

    public string? PasswordHash { get; set; }

    public string? Role { get; set; }

    public string? ApprovalStatus { get; set; }

    public DateTime? CreatedAt { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<InteriorDesigner> InteriorDesigners { get; set; } = new List<InteriorDesigner>();

    public virtual ICollection<UserDetail> UserDetails { get; set; } = new List<UserDetail>();
}
public class RegisterViewModel
{
    public string Username { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Password { get; set; }
    public string ConfirmPassword { get; set; }
    public string Role { get; set; }
    public string Address { get; set; } // homeowner
    public int? Experience { get; set; } // designer
    public string? Portfolio { get; set; }
    public string? Specialization { get; set; }
}
public class LoginViewModel
{
    public string Email { get; set; }
    public string Password { get; set; }
}
