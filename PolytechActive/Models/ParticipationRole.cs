using System;
using System.Collections.Generic;

namespace PolytechActive.Models;

public partial class ParticipationRole
{
    public int RoleId { get; set; }

    public string RoleName { get; set; } = null!;

    public virtual ICollection<EventParticipation> EventParticipations { get; set; } = new List<EventParticipation>();
}
