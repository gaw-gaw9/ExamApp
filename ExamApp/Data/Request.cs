using System;
using System.Collections.Generic;

namespace ExamApp.Data;

public partial class Request
{
    public int RequestId { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public string? Status { get; set; }

    public DateOnly? DateCreating { get; set; }

    public int? UserId { get; set; }

    public int? StatusId { get; set; }

    public virtual Status? StatusNavigation { get; set; }

    public virtual User? User { get; set; }
}
