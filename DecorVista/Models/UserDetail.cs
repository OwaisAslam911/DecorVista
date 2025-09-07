using System;
using System.Collections.Generic;

namespace DecorVista.Models;

public partial class UserDetail
{
    public int UserDetailsId { get; set; }

    public int? UserId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? ContactNumber { get; set; }

    public string? Address { get; set; }

    public virtual User? User { get; set; }
}
