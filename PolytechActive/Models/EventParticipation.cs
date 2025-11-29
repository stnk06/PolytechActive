using System;
using System.Collections.Generic;

namespace PolytechActive.Models;

public partial class EventParticipation
{
    public int ParticipationId { get; set; }

    public int StudentId { get; set; }

    public int EventId { get; set; }

    public int RoleId { get; set; }

    public virtual Event Event { get; set; } = null!;

    public virtual ParticipationRole Role { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}
