using System;
using System.Collections.Generic;
using System.Linq;

namespace Kursach.Models;

public partial class Film
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public byte[]? TrailerBlob { get; set; }

    public byte[]? PosterBlob { get; set; }

    public string? ReleaseDate { get; set; }

    public int CategoryId { get; set; }

    public int? DirectorId { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Director? Director { get; set; }
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    
    public double? AverageRating => Reviews != null && Reviews.Any() 
        ? Reviews.Average(r => r.Score) 
        : null;
}
