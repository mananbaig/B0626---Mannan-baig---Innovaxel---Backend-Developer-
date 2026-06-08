using System;
using System.Collections.Generic;

namespace B0626_Mannan_Baig_Innovaxel_Backend_Developer.Models;

public partial class Registration
{
    public int RegId { get; set; }

    public string UserName { get; set; } = null!;

    public DateTime RegisteredAt { get; set; }

    public bool IsCancelled { get; set; }

    public int EventId { get; set; }

    public virtual Event Event { get; set; } = null!;
}
