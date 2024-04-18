using System;
using System.Collections.Generic;

namespace BIRL.Models;

public partial class ActivityLog
{
    public int Id { get; set; }

    public DateTime LogDate { get; set; }

    public string Entry { get; set; }

    public string Status { get; set; }

    public DateTime? Moddate { get; set; }
}
