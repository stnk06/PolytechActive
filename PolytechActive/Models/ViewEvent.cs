using System;
using System.Collections.Generic;

namespace PolytechActive.Models;

public partial class ViewEvent
{
    public int EventId { get; set; }

    public string НазваниеМероприятия { get; set; } = null!;

    public DateTime ДатаПроведения { get; set; }

    public string? МестоПроведения { get; set; }

    public string ТипМероприятия { get; set; } = null!;

    public string? Описание { get; set; }
}
