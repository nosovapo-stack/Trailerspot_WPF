using System;
using System.Collections.Generic;

namespace Kursach.Models;

public partial class User
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int RoleId { get; set; }

    public string? CreatedAt { get; set; }

    public virtual Role Role { get; set; } = null!;
}
