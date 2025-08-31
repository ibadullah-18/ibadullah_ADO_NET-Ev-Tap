using System;
using System.Collections.Generic;

namespace ADO_NET_03_EV_TAP;

public partial class User
{
    public int Id { get; set; }

    public string UserName { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public int? Age { get; set; }

    public bool? Gender { get; set; }
}
