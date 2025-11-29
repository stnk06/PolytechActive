using System;
using System.Collections.Generic;

namespace PolytechActive.Models;

public partial class StudentGroup
{
    public int GroupId { get; set; }

    public string GroupName { get; set; } = null!;

    public int SpecialtyId { get; set; }

    public virtual Specialty Specialty { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
