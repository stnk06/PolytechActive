using System;
using System.Collections.Generic;

namespace PolytechActive.Models;

public partial class Event
{
    public int EventId { get; set; }

    public string EventName { get; set; } = null!;

    public DateTime EventDate { get; set; }

    public string? Location { get; set; }

    public int EventTypeId { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<EventParticipation> EventParticipations { get; set; } = new List<EventParticipation>();

    public virtual EventType EventType { get; set; } = null!;
}
