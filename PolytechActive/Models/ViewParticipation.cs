using System;
using System.Collections.Generic;

namespace PolytechActive.Models;

public partial class ViewParticipation
{
    public int ParticipationId { get; set; }

    public string? Студент { get; set; }

    public string Группа { get; set; } = null!;

    public string Мероприятие { get; set; } = null!;

    public DateTime Дата { get; set; }

    public string РольРезультат { get; set; } = null!;
}
