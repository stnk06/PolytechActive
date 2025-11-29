using System;
using System.Collections.Generic;

namespace PolytechActive.Models;

public partial class ViewStudent
{
    public int StudentId { get; set; }

    public string Фамилия { get; set; } = null!;

    public string Имя { get; set; } = null!;

    public string? Отчество { get; set; }

    public DateOnly ДатаРождения { get; set; }

    public string? Телефон { get; set; }

    public string? Email { get; set; }

    public string Группа { get; set; } = null!;

    public string Специальность { get; set; } = null!;
}
