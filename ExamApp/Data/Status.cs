using System;
using System.Collections.Generic;

namespace ExamApp.Data;

public partial class Status
{
    public int StatusId { get; set; }

    public string? StatusName { get; set; }

    public virtual ICollection<Request> Requests { get; set; } = new List<Request>();
}
