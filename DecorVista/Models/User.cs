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

    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();

    public virtual ICollection<InteriorDesigner> InteriorDesigners { get; set; } = new List<InteriorDesigner>();

    public virtual ICollection<UserDetail> UserDetails { get; set; } = new List<UserDetail>();
}
