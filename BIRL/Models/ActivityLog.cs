using System;
using System.Collections.Generic;

namespace BIRL.Models;

public partial class ActivityLog
{
    public int Id { get; set; }
    public string Type { get; set; }
    public DateTime? LogDate { get; set; }
    public string Entry { get; set; }
}
