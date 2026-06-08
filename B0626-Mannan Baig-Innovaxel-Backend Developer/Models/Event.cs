using System;
using System.Collections.Generic;

namespace B0626_Mannan_Baig_Innovaxel_Backend_Developer.Models;

public partial class Event
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int TotalSeats { get; set; }

    public DateTime EventDate { get; set; }

    public virtual ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}
