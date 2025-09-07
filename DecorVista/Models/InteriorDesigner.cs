using System;
using System.Collections.Generic;

namespace DecorVista.Models;

public partial class InteriorDesigner
{
    public int DesignerId { get; set; }

    public int? UserId { get; set; }

    public int? YearsOfExperience { get; set; }

    public string? Specialization { get; set; }

    public string? Portfolio { get; set; }

    public virtual User? User { get; set; }
}
