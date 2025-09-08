using System;
using System.Collections.Generic;

namespace DecorVista.Models;

public partial class Gallery
{
    public int GalleryId { get; set; }

    public int? ProductId { get; set; }

    public string? Image { get; set; }

    public string? Caption { get; set; }

    public string? Category { get; set; }

    public string? Theme { get; set; }

    public string? ColorScheme { get; set; }

    public DateTime? CreatedAt { get; set; }

    public bool? IsActive { get; set; }

    public virtual Product? Product { get; set; }
}
